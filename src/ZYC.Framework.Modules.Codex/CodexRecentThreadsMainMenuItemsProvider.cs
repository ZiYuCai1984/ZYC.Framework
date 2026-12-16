using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core.Menu;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
internal class CodexRecentThreadsMainMenuItemsProvider : MainMenuItemsProvider
{
    public CodexRecentThreadsMainMenuItemsProvider(ILifetimeScope lifetimeScope) : base(lifetimeScope)
    {
        Info = new MenuItemInfo
        {
            Title = "Recent Threads",
            Localization = false
        };
    }

    public override MenuItemInfo Info { get; }
}