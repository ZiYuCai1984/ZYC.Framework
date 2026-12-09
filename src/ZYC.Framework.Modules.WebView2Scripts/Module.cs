using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.WebView2Scripts.Abstractions;

namespace ZYC.Framework.Modules.WebView2Scripts;

internal class Module : ModuleBase
{
    public override string Icon => WebView2ScriptsModuleConstants.Icon;

    public override Task LoadAsync(ILifetimeScope lifetimeScope)
    {
        lifetimeScope.RegisterTabItemFactory<WebView2ScriptsTabItemFactory>();
        lifetimeScope.RegisterExtensionsMainMenuItem<WebView2ScriptsMainMenuItem>();

        return Task.CompletedTask;
    }
}
