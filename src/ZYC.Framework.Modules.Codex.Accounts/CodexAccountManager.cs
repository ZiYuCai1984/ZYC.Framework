using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Event;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Abstractions.Event;
using ZYC.Framework.Modules.Codex.Accounts.Abstractions.Event;

namespace ZYC.Framework.Modules.Codex.Accounts;


[RegisterSingleInstance]
internal class CodexAccountManager : INotifyPropertyChanged, IDisposable
{
    private int _accountVersion;

    public CodexAccountManager(
        ICodexSession codexSession,
        IEventAggregator eventAggregator,
        IToastManager toastManager,
        ILogger<CodexAccountManager> logger)
    {
        CodexSession = codexSession;
        EventAggregator = eventAggregator;
        ToastManager = toastManager;
        Logger = logger;

        EventAggregator.Subscribe<MainWindowLoadedEvent>(OnMainWindowLoaded, true)
            .DisposeWith(CompositeDisposable);
        EventAggregator.Subscribe<CodexAccountChangedEvent>(OnAccountChanged, true)
            .DisposeWith(CompositeDisposable);
        EventAggregator.Subscribe<CodexSessionDisconnectedEvent>(OnSessionDisconnected, true)
            .DisposeWith(CompositeDisposable);
    }

    private CompositeDisposable CompositeDisposable { get; } = new();

    private ICodexSession CodexSession { get; }

    private IEventAggregator EventAggregator { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexAccountManager> Logger { get; }

    private SemaphoreSlim AccountLock { get; } = new(1, 1);

    public Account? Account { get; private set; }

    public Chatgptv2LoginAccountResponse? Login { get; private set; }

    public bool HasReadAccount { get; private set; }

    public bool IsBusy { get; private set; }

    public bool CanLogin => HasReadAccount && Account == null && Login == null;

    public event PropertyChangedEventHandler? PropertyChanged;

    public Task ReadAccountAsync()
    {
        return RunExclusiveAsync(ReadAccountCoreAsync);
    }

    public Task StartLoginAsync()
    {
        return RunExclusiveAsync(async () =>
        {
            Login = await CodexSession.StartLoginAsync();
            OpenBrowser();
        });
    }

    public void OpenBrowser()
    {
        if (Login == null)
        {
            return;
        }

        var uri = new Uri(Login.AuthUrl, UriKind.Absolute);
        if (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
        {
            throw new InvalidOperationException(uri.Scheme);
        }

        Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true })?.Dispose();
    }

    public Task CancelLoginAsync()
    {
        return RunExclusiveAsync(async () =>
        {
            if (Login != null)
            {
                await CodexSession.CancelLoginAsync(Login.LoginId);
                Login = null;
                await ReadAccountCoreAsync();
            }
        });
    }

    public Task LogoutAsync()
    {
        return RunExclusiveAsync(async () =>
        {
            await CodexSession.LogoutAsync();
            ClearAccount();
            await ReadAccountCoreAsync();
        });
    }

    public void Dispose()
    {
        CompositeDisposable.Dispose();
    }

    private async void OnMainWindowLoaded(MainWindowLoadedEvent mainWindowLoadedEvent)
    {
        if (HasReadAccount || IsBusy)
        {
            return;
        }

        try
        {
            await ReadAccountAsync();
        }
        catch (OperationCanceledException)
        {
        }
        catch (FileNotFoundException ex) when (ex.FileName == "codex.exe")
        {
            // Codex is optional: stay quiet until the user picks an account action.
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private async void OnAccountChanged(CodexAccountChangedEvent accountChangedEvent)
    {
        try
        {
            ClearAccount();
            await RunExclusiveAsync(async () =>
            {
                var notification = accountChangedEvent.LoginCompleted;
                if (notification != null && Login != null &&
                    (!notification.LoginId.IsSpecified || notification.LoginId.Value == null ||
                     notification.LoginId.Value == Login.LoginId))
                {
                    Login = null;
                    if (!notification.Success)
                    {
                        var error = notification.Error.IsSpecified ? notification.Error.Value : null;
                        ToastManager.PromptMessage(ToastMessage.Warn(error ?? "Sign-in failed.", false));
                    }
                }

                await ReadAccountCoreAsync();
            });
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void OnSessionDisconnected(CodexSessionDisconnectedEvent disconnectedEvent)
    {
        Login = null;
        ClearAccount();
        OnPropertyChanged(null);
        if (disconnectedEvent.Exception != null)
        {
            ToastManager.PromptException(disconnectedEvent.Exception, Logger);
        }
    }

    private void ClearAccount()
    {
        ++_accountVersion;
        Account = null;
        HasReadAccount = false;
        EventAggregator.Publish(new CodexAccountUpdatedEvent(Account));
    }

    private async Task ReadAccountCoreAsync()
    {
        var version = _accountVersion;
        var account = await CodexSession.ReadAccountAsync();
        if (version != _accountVersion)
        {
            return;
        }

        Account = account;
        HasReadAccount = true;
        if (Account != null)
        {
            Login = null;
        }

        EventAggregator.Publish(new CodexAccountUpdatedEvent(Account));
    }

    private async Task RunExclusiveAsync(Func<Task> action)
    {
        await AccountLock.WaitAsync();
        IsBusy = true;
        OnPropertyChanged(nameof(IsBusy));
        try
        {
            await action();
        }
        finally
        {
            IsBusy = false;
            AccountLock.Release();
            OnPropertyChanged(null);
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
