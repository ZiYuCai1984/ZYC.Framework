using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Abstractions.QuickBar;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Settings.Abstractions;

namespace ZYC.Framework.Modules.Settings;

internal class Module : ModuleBase
{
    public override string Icon => SettingsModuleConstants.Icon;

    public override Task LoadAsync(ILifetimeScope lifetimeScope)
    {
        lifetimeScope.RegisterTabItemFactory<SettingsTabItemFactory>();
        lifetimeScope.RegisterTabItemFactory<SettingsPreviewTabItemFactory>();
        lifetimeScope.RegisterRootMainMenuItem<ISettingsMainMenuItemsProvider>();

        var uri = SettingsPreviewTabItem.BaseUri;
        var command = lifetimeScope.CreateNavigateCommand(uri);
        lifetimeScope.Resolve<IExtensionsMainMenuItemsProvider>().RegisterSubItem(
            new MainMenuItem(SettingsPreviewTabItem.DisplayTitle, Icon, command, "Simple", localization: false));
        lifetimeScope.Resolve<ISimpleQuickBarItemsProvider>().AttachItem(
            new SimpleQuickBarItem(uri, Icon, command, SettingsPreviewTabItem.DisplayTitle));

        return Task.CompletedTask;
    }
}