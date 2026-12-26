using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads;

internal class Module : ModuleBase
{
    public override string Icon => CodexModuleConstants.Icon;

    private CompositeDisposable CompositeDisposable { get; } = new();

    public override Task LoadAsync(ILifetimeScope lifetimeScope)
    {
        lifetimeScope.RegisterTabItemFactory<CodexThreadTabItemFactory>();

        lifetimeScope.Resolve<CodexRecentThreadsMainMenuItemsProvider>()
            .DisposeWith(CompositeDisposable);
        lifetimeScope.Resolve<CodexApprovalManager>()
            .DisposeWith(CompositeDisposable);
        lifetimeScope.RegisterDefaultStatusBarItem<CodexApprovalStatusBarItem>();

        return Task.CompletedTask;
    }

    public override Task UnloadAsync(ILifetimeScope lifetimeScope)
    {
        CompositeDisposable.Dispose();
        return Task.CompletedTask;
    }
}
