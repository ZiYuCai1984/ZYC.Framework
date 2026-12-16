using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.Logging;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;

namespace ZYC.Framework.Modules.Codex;


//TODO-zyc Move it into ZYC.Framework.Modules.Codex.Account

[RegisterSingleInstance]
internal class CodexAccountManager : INotifyPropertyChanged
{
    public CodexAccountManager(
        CodexClient codexClient,
        IToastManager toastManager,
        ILogger<CodexAccountManager> logger)
    {
        CodexClient = codexClient;
        ToastManager = toastManager;
        Logger = logger;

        CodexClient.AccountChanged += notification => Dispatcher.InvokeAsync(() => OnAccountChanged(notification));
        CodexClient.Disconnected += exception => Dispatcher.InvokeAsync(() => OnDisconnected(exception));
    }

    private CodexClient CodexClient { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexAccountManager> Logger { get; }

    private Dispatcher Dispatcher { get; } = Application.Current.Dispatcher;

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
            Login = await CodexClient.StartLoginAsync();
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
                await CodexClient.CancelLoginAsync(Login.LoginId);
                Login = null;
                await ReadAccountCoreAsync();
            }
        });
    }

    public Task LogoutAsync()
    {
        return RunExclusiveAsync(async () =>
        {
            await CodexClient.LogoutAsync();
            await ReadAccountCoreAsync();
        });
    }

    private async void OnAccountChanged(AccountLoginCompletedNotification? notification)
    {
        try
        {
            await RunExclusiveAsync(async () =>
            {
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

    private void OnDisconnected(Exception? exception)
    {
        Account = null;
        Login = null;
        HasReadAccount = false;
        OnPropertyChanged(null);
        if (exception != null)
        {
            ToastManager.PromptException(exception, Logger);
        }
    }

    private async Task ReadAccountCoreAsync()
    {
        Account = await CodexClient.ReadAccountAsync();
        HasReadAccount = true;
        if (Account != null)
        {
            Login = null;
        }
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
