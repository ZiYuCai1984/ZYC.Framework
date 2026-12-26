using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core.Menu;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Accounts.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
internal class CodexMainMenuItemsProvider : MainMenuItemsProvider
{
    public CodexMainMenuItemsProvider(ILifetimeScope lifetimeScope) : base(lifetimeScope)
    {
        Info = new MenuItemInfo
        {
            Title = CodexModuleConstants.Title,
            Priority = MainMenuPriority.Extensions + 5,
            Localization = false
        };

        RegisterSubItem<CodexHomeMainMenuItem>();
        RegisterSubItem<ICodexRecentThreadsMainMenuItemsProvider>();
        RegisterSubItem<ICodexAccountMainMenuItemsProvider>();
        RegisterSubItem<CodexRpcLogMainMenuItem>();
        RegisterSubItem<CodexAboutMainMenuItem>();

    }

    public override MenuItemInfo Info { get; }
}