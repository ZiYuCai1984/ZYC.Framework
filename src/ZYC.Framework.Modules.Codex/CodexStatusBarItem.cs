using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.StatusBar;
using ZYC.Framework.Modules.Codex.UI;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
internal class CodexStatusBarItem : IStatusBarItem
{
    public CodexStatusBarItem(ILifetimeScope lifetimeScope)
    {
        LifetimeScope = lifetimeScope;
    }

    private ILifetimeScope LifetimeScope { get; }

    public object View => LifetimeScope.Resolve<CodexAccountStatusBarItemView>();

    public StatusBarSection Section => StatusBarSection.Right;
}
