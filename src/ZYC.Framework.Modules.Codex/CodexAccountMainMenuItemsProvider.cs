using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core.Menu;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstanceAs(typeof(CodexAccountMainMenuItemsProvider), typeof(ICodexAccountMainMenuItemsProvider))]
internal class CodexAccountMainMenuItemsProvider : MainMenuItemsProvider, ICodexAccountMainMenuItemsProvider
{
    public CodexAccountMainMenuItemsProvider(ILifetimeScope lifetimeScope) : base(lifetimeScope)
    {
        Info = new MenuItemInfo
        {
            Title = "Account",
            Localization = false
        };

        RegisterSubItem<CodexLoginMainMenuItem>();

        //TODO-zyc It doesn't make sense to place these two menus here.
        //RegisterSubItem<CodexOpenBrowserMainMenuItem>();
        //RegisterSubItem<CodexCancelLoginMainMenuItem>();

        RegisterSubItem<CodexRefreshAccountMainMenuItem>();
        RegisterSubItem<CodexLogoutMainMenuItem>();
    }

    public override MenuItemInfo Info { get; }
}