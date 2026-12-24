using System.IO;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using Autofac;
using Microsoft.Extensions.Logging;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Commands;

namespace ZYC.Framework.Modules.Codex.Accounts.Commands;

internal abstract class CodexAccountCommandBase : AsyncCommandBase, IDisposable
{
    private ILogger<CodexAccountCommandBase>? _logger;
    private IToastManager? _toastManager;


    protected CodexAccountCommandBase(ILifetimeScope lifetimeScope)
    {
        LifetimeScope = lifetimeScope;

        CodexAccountManager = LifetimeScope.Resolve<CodexAccountManager>();
        CodexAccountManager.ObservePropertyChanged()
            .Subscribe(_ => RaiseCanExecuteChanged())
            .DisposeWith(CompositeDisposable);
    }

    protected CodexAccountManager CodexAccountManager { get; }

    protected CompositeDisposable CompositeDisposable { get; } = new();

    protected IToastManager ToastManager => _toastManager ??= LifetimeScope.Resolve<IToastManager>();

    protected ILifetimeScope LifetimeScope { get; }

    private ILogger<CodexAccountCommandBase> Logger =>
        _logger ??= LifetimeScope.Resolve<ILogger<CodexAccountCommandBase>>();

    public void Dispose()
    {
        CompositeDisposable.Dispose();
    }

    protected abstract Task ExecuteCoreAsync();

    protected override async Task InternalExecuteAsync(object? parameter)
    {
        try
        {
            await ExecuteCoreAsync();
        }
        catch (OperationCanceledException)
        {
        }
        catch (FileNotFoundException ex) when (ex.FileName == "codex.exe")
        {
            ToastManager.PromptMessage(ToastMessage.Warn(ex.Message, false));
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }
}