using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.Logging;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Abstractions.Event;
using ZYC.Framework.Modules.Codex.Accounts.Abstractions.Event;

namespace ZYC.Framework.Modules.Codex.Accounts;

[RegisterSingleInstance]
internal class CodexRateLimitManager : INotifyPropertyChanged, IDisposable
{
    private const string LimitId = "codex";
    private const int FiveHoursInMinutes = 5 * 60;
    private const int WeekInMinutes = 7 * 24 * 60;

    private ChatgptAccount? _account;
    private CancellationTokenSource? _refresh;
    private DateTimeOffset _lastRefreshAttempt;

    public CodexRateLimitManager(
        ICodexSession codexSession,
        IEventAggregator eventAggregator,
        IToastManager toastManager,
        ILogger<CodexRateLimitManager> logger)
    {
        CodexSession = codexSession;
        ToastManager = toastManager;
        Logger = logger;

        eventAggregator.Subscribe<CodexAccountUpdatedEvent>(OnAccountUpdated, true)
            .DisposeWith(CompositeDisposable);
        eventAggregator.Subscribe<CodexRateLimitsUpdatedEvent>(OnRateLimitsUpdated, true)
            .DisposeWith(CompositeDisposable);
        ResetTimer.Tick += OnReset;
        if (App != null)
        {
            App.Activated += OnActivated;
        }
    }

    private CompositeDisposable CompositeDisposable { get; } = new();

    private ICodexSession CodexSession { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexRateLimitManager> Logger { get; }

    private Application? App { get; } = Application.Current;

    private DispatcherTimer ResetTimer { get; } = new();

    public RateLimitSnapshot? RateLimits { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public bool IsRefreshing => _refresh != null;

    public bool IsStale { get; private set; }

    public int? FiveHourRemainingPercent { get; private set; }

    public int? WeeklyRemainingPercent { get; private set; }

    public bool HasUsage => FiveHourRemainingPercent != null || WeeklyRemainingPercent != null;

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Dispose()
    {
        if (App != null)
        {
            App.Activated -= OnActivated;
        }

        ResetTimer.Stop();
        ResetTimer.Tick -= OnReset;
        CompositeDisposable.Dispose();
        _account = null;
        CancelRefresh();
    }

    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_account == null || IsRefreshing)
        {
            return;
        }

        using var refresh = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _refresh = refresh;
        _lastRefreshAttempt = DateTimeOffset.UtcNow;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsRefreshing)));
        var applied = false;
        try
        {
            var response = await CodexSession.ReadRateLimitsAsync(refresh.Token);
            refresh.Token.ThrowIfCancellationRequested();

            var snapshots = response.RateLimitsByLimitId;
            var limits = snapshots.IsSpecified ? snapshots.Value?.GetValueOrDefault(LimitId) : null;
            ApplySnapshot(limits ?? (IsCodex(response.RateLimits) ? response.RateLimits : null));
            applied = true;
        }
        finally
        {
            if (_refresh == refresh)
            {
                _refresh = null;
                if (!applied && !refresh.IsCancellationRequested && RateLimits != null)
                {
                    IsStale = true;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsStale)));
                }

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsRefreshing)));
            }
        }
    }

    private async void OnAccountUpdated(CodexAccountUpdatedEvent accountUpdatedEvent)
    {
        var account = accountUpdatedEvent.Account as ChatgptAccount;
        if (account == null || _account == null || account.Email != _account.Email ||
            account.WorkspaceName != _account.WorkspaceName)
        {
            CancelRefresh();
            ApplySnapshot(null);
        }

        _account = account;
        if (account != null)
        {
            await RefreshAndNotifyAsync();
        }
    }

    private void OnRateLimitsUpdated(CodexRateLimitsUpdatedEvent rateLimitsUpdatedEvent)
    {
        if (_account == null || !IsCodex(rateLimitsUpdatedEvent.RateLimits))
        {
            return;
        }

        // A push supersedes any earlier read, even if its response is already queued on the dispatcher.
        CancelRefresh();
        ApplySnapshot(rateLimitsUpdatedEvent.RateLimits);
    }

    private async void OnActivated(object? sender, EventArgs e)
    {
        // Throttle failed attempts too, so switching windows does not repeatedly report the same failure.
        var threshold = DateTimeOffset.UtcNow.AddMinutes(-5);
        if (_lastRefreshAttempt <= threshold && (UpdatedAt == null || UpdatedAt <= threshold))
        {
            await RefreshAndNotifyAsync();
        }
    }

    private async void OnReset(object? sender, EventArgs e)
    {
        ResetTimer.Stop();
        await RefreshAndNotifyAsync();
    }

    private async Task RefreshAndNotifyAsync()
    {
        try
        {
            await RefreshAsync();
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void CancelRefresh()
    {
        var refresh = _refresh;
        _refresh = null;
        refresh?.Cancel();
    }

    private static bool IsCodex(RateLimitSnapshot limits)
    {
        return !limits.LimitId.IsSpecified || limits.LimitId.Value is null or LimitId;
    }

    private void ApplySnapshot(RateLimitSnapshot? limits)
    {
        ResetTimer.Stop();
        var now = DateTimeOffset.UtcNow;
        RateLimits = limits;
        UpdatedAt = limits == null ? null : now;
        IsStale = false;
        FiveHourRemainingPercent = null;
        WeeklyRemainingPercent = null;

        if (limits != null)
        {
            ApplyWindow(limits.Primary, now.ToUnixTimeSeconds());
            ApplyWindow(limits.Secondary, now.ToUnixTimeSeconds());
        }

        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    private void ApplyWindow(Optional<RateLimitWindow?> optional, long now)
    {
        if (!optional.IsSpecified || optional.Value is not { } window || !window.WindowDurationMins.IsSpecified)
        {
            return;
        }

        var remaining = 100 - Math.Clamp(window.UsedPercent, 0, 100);
        switch (window.WindowDurationMins.Value)
        {
            case FiveHoursInMinutes:
                FiveHourRemainingPercent = remaining;
                break;
            case WeekInMinutes:
                WeeklyRemainingPercent = remaining;
                break;
            default:
                return;
        }

        // Schedule only the next reset. DispatcherTimer accepts at most Int32.MaxValue milliseconds.
        if (!window.ResetsAt.IsSpecified || window.ResetsAt.Value is not { } reset ||
            reset <= now || reset > now + int.MaxValue / 1000)
        {
            return;
        }

        var delay = TimeSpan.FromSeconds(reset - now);
        if (!ResetTimer.IsEnabled || delay < ResetTimer.Interval)
        {
            ResetTimer.Interval = delay;
            ResetTimer.Start();
        }
    }
}
