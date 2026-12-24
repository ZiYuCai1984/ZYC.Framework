using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core.Menu;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads;

[RegisterSingleInstanceAs(typeof(ICodexRecentThreadsMainMenuItemsProvider))]
internal class CodexRecentThreadsMainMenuItemsProvider : MainMenuItemsProvider, ICodexRecentThreadsMainMenuItemsProvider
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