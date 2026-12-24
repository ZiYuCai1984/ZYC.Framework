using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using Autofac;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Abstractions.Event;

namespace ZYC.Framework.Modules.Codex;

internal class Module : ModuleBase
{
    public override string Icon => CodexModuleConstants.Icon;

    private CompositeDisposable CompositeDisposable { get; } = new();

    public override Task LoadAsync(ILifetimeScope lifetimeScope)
    {
        lifetimeScope.RegisterRootMainMenuItem<CodexMainMenuItemsProvider>();

        lifetimeScope.RegisterTabItemFactory<CodexHomeTabItemFactory>();
        lifetimeScope.RegisterTabItemFactory<CodexRpcLogTabItemFactory>();

        lifetimeScope.SubscribeEvent<CodexNewThreadRequestedEvent>(
                newThreadRequestedEvent => OnNewThreadRequested(lifetimeScope, newThreadRequestedEvent), true)
            .DisposeWith(CompositeDisposable);

        return Task.CompletedTask;
    }

    public override Task UnloadAsync(ILifetimeScope lifetimeScope)
    {
        CompositeDisposable.Dispose();
        return IsEnabled ? lifetimeScope.Resolve<CodexSession>().StopAsync() : Task.CompletedTask;
    }

    private static async void OnNewThreadRequested(
        ILifetimeScope lifetimeScope,
        CodexNewThreadRequestedEvent newThreadRequestedEvent)
    {
        try
        {
            await lifetimeScope.Resolve<ITabManager>()
                .NavigateAsync(CodexModuleConstants.CreateNewThreadUri(newThreadRequestedEvent.WorkingDirectory));
        }
        catch (Exception ex)
        {
            lifetimeScope.Resolve<IToastManager>().PromptException(ex, lifetimeScope.Resolve<ILogger<Module>>());
        }
    }
}
