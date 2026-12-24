using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac;
using ZYC.Framework.Abstractions.WindowTitle;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.Accounts;

internal class Module : ModuleBase
{
    public override string Icon => CodexModuleConstants.Icon;

    private CompositeDisposable CompositeDisposable { get; } = new();

    public override Task LoadAsync(ILifetimeScope lifetimeScope)
    {
        lifetimeScope.Resolve<CodexAccountManager>().DisposeWith(CompositeDisposable);
        lifetimeScope.Resolve<CodexRateLimitManager>().DisposeWith(CompositeDisposable);

        var windowTitleExtendManager = lifetimeScope.Resolve<IWindowTitleExtendManager>();
        windowTitleExtendManager.RegisterItem<CodexAccountWindowTitleItem>();
        lifetimeScope.RegisterDefaultStatusBarItem<CodexUsageStatusBarItem>();

        return Task.CompletedTask;
    }

    public override Task UnloadAsync(ILifetimeScope lifetimeScope)
    {
        CompositeDisposable.Dispose();
        return Task.CompletedTask;
    }
}