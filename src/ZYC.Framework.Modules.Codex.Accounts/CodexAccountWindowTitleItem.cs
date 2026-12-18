using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.WindowTitle;
using ZYC.Framework.Modules.Codex.Accounts.UI;

namespace ZYC.Framework.Modules.Codex.Accounts;

[RegisterSingleInstance]
internal class CodexAccountWindowTitleItem : IWindowTitleExtendItem
{
    public CodexAccountWindowTitleItem(ILifetimeScope lifetimeScope)
    {
        LifetimeScope = lifetimeScope;
    }

    private ILifetimeScope LifetimeScope { get; }

    public object View => LifetimeScope.Resolve<CodexAccountWindowTitleItemView>();
}
