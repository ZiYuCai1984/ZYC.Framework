using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.WebView2Scripts.Abstractions;

namespace ZYC.Framework.Modules.WebView2Scripts;

[RegisterSingleInstance]
[TabItemRoute(Host = WebView2ScriptsModuleConstants.Host)]
internal class WebView2ScriptsTabItemFactory : TabItemFactoryBase
{
    public override async Task<ITabItemInstance> CreateTabItemInstanceAsync(TabItemCreationContext context)
    {
        // The selection in the query is not part of the tab's URI, see WebView2ScriptsTabItem.TryNavigateAsync.
        var tabItem = context.Resolve<WebView2ScriptsTabItem>(
            new TypedParameter(typeof(TabReference), new TabReference(WebView2ScriptsModuleConstants.Uri)));
        try
        {
            await tabItem.TryNavigateAsync(context.Uri);
        }
        catch
        {
            tabItem.Dispose();
            throw;
        }

        return tabItem;
    }
}
