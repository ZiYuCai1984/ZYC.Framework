using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex;

internal class Module : ModuleBase
{
    public override string Icon => CodexModuleConstants.Icon;

    public override Task LoadAsync(ILifetimeScope lifetimeScope)
    {
        lifetimeScope.RegisterRootMainMenuItem<CodexMainMenuItemsProvider>();
        lifetimeScope.RegisterDefaultStatusBarItem<CodexStatusBarItem>();

        lifetimeScope.RegisterTabItemFactory<CodexHomeTabItemFactory>();
        lifetimeScope.RegisterTabItemFactory<CodexThreadTabItemFactory>();

        return Task.CompletedTask;
    }

    public override Task UnloadAsync(ILifetimeScope lifetimeScope)
    {
        return IsEnabled ? lifetimeScope.Resolve<CodexClient>().StopAsync() : Task.CompletedTask;
    }
}
