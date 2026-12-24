using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
[TabItemRoute(Host = CodexModuleConstants.Host, Path = CodexModuleConstants.RpcLogPath)]
internal class CodexRpcLogTabItemFactory : TabItemFactoryBase
{
    public override Task<bool> CheckUriMatchedAsync(Uri uri)
    {
        return Task.FromResult(uri.Scheme == ProductInfo.Scheme && AttributeMightMatch(uri));
    }

    public override async Task<ITabItemInstance> CreateTabItemInstanceAsync(TabItemCreationContext context)
    {
        // The thread in the query is not part of the tab's URI, see CodexRpcLogTabItem.TryNavigateAsync.
        var tabItem = context.Resolve<CodexRpcLogTabItem>(
            new TypedParameter(typeof(TabReference), new TabReference(CodexModuleConstants.RpcLogUri)));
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
