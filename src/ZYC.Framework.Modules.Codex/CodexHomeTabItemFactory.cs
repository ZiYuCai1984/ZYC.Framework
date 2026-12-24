using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
[TabItemRoute(Host = CodexModuleConstants.Host, Path = "/")]
internal class CodexHomeTabItemFactory : TabItemFactoryBase
{
    public override Task<bool> CheckUriMatchedAsync(Uri uri)
    {
        return Task.FromResult(uri.Scheme == ProductInfo.Scheme && AttributeMightMatch(uri));
    }

    public override async Task<ITabItemInstance> CreateTabItemInstanceAsync(TabItemCreationContext context)
    {
        // The working directory in the query is not part of the tab's URI, see CodexHomeTabItem.TryNavigateAsync.
        var tabItem = context.Resolve<CodexHomeTabItem>(
            new TypedParameter(typeof(TabReference), new TabReference(CodexModuleConstants.Uri)));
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
