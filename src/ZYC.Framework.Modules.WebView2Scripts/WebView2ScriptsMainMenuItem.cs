using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.WebView2Scripts.Abstractions;

namespace ZYC.Framework.Modules.WebView2Scripts;

[RegisterSingleInstance]
internal class WebView2ScriptsMainMenuItem : MainMenuItem
{
    public WebView2ScriptsMainMenuItem(ILifetimeScope lifetimeScope)
    {
        Info = new MenuItemInfo
        {
            Title = WebView2ScriptsModuleConstants.Title,
            Icon = WebView2ScriptsModuleConstants.Icon
        };

        Command = lifetimeScope.CreateNavigateCommand(WebView2ScriptsModuleConstants.Uri);
    }
}
