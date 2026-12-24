using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads;

internal class Module : ModuleBase
{
    public override string Icon => CodexModuleConstants.Icon;

    private CodexApprovalManager? CodexApprovalManager { get; set; }

    public override Task LoadAsync(ILifetimeScope lifetimeScope)
    {
        lifetimeScope.RegisterTabItemFactory<CodexThreadTabItemFactory>();

        CodexApprovalManager = lifetimeScope.Resolve<CodexApprovalManager>();
        lifetimeScope.RegisterDefaultStatusBarItem<CodexApprovalStatusBarItem>();

        return Task.CompletedTask;
    }

    public override Task UnloadAsync(ILifetimeScope lifetimeScope)
    {
        CodexApprovalManager?.Dispose();
        return Task.CompletedTask;
    }
}
