using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.StatusBar;
using ZYC.Framework.Modules.Codex.Threads.UI;

namespace ZYC.Framework.Modules.Codex.Threads;

[RegisterSingleInstance]
internal class CodexApprovalStatusBarItem : IStatusBarItem
{
    public CodexApprovalStatusBarItem(ILifetimeScope lifetimeScope)
    {
        LifetimeScope = lifetimeScope;
    }

    private ILifetimeScope LifetimeScope { get; }

    public object View => LifetimeScope.Resolve<CodexApprovalStatusBarItemView>();

    public StatusBarSection Section => StatusBarSection.Left;

    // After the Codex usage, whichever module loads first.
    public int Order => 1;
}
