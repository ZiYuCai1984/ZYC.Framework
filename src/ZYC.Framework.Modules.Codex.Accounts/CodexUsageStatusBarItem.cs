using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.StatusBar;
using ZYC.Framework.Modules.Codex.Accounts.UI;

namespace ZYC.Framework.Modules.Codex.Accounts;

[RegisterSingleInstance]
internal class CodexUsageStatusBarItem : IStatusBarItem
{
    public CodexUsageStatusBarItem(ILifetimeScope lifetimeScope)
    {
        LifetimeScope = lifetimeScope;
    }

    private ILifetimeScope LifetimeScope { get; }

    public object View => LifetimeScope.Resolve<CodexUsageStatusBarItemView>();

    public StatusBarSection Section => StatusBarSection.Left;
}
