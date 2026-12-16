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

    public override Task<ITabItemInstance> CreateTabItemInstanceAsync(TabItemCreationContext context)
    {
        var tabReference = new TabReference(CodexModuleConstants.Uri);
        return Task.FromResult<ITabItemInstance>(context.Resolve<CodexHomeTabItem>(
            new TypedParameter(typeof(TabReference), tabReference)));
    }
}
