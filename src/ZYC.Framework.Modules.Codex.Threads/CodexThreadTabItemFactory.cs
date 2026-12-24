using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads;

[RegisterSingleInstance]
[TabItemRoute(Host = CodexModuleConstants.Host, Path = CodexModuleConstants.ThreadPathPrefix,
    PathMatch = PathMatchMode.Prefix)]
internal class CodexThreadTabItemFactory : TabItemFactoryBase
{
    public override bool IsSingle => false;

    public override Task<bool> CheckUriMatchedAsync(Uri uri)
    {
        return Task.FromResult(uri.Scheme == ProductInfo.Scheme && AttributeMightMatch(uri) &&
                               GetThreadId(uri) != null);
    }

    public override bool CanReuse(ITabItemInstance instance, Uri uri)
    {
        return instance is CodexThreadTabItem item && item.ThreadId == GetThreadId(uri);
    }

    public override Task<ITabItemInstance> CreateTabItemInstanceAsync(TabItemCreationContext context)
    {
        var threadId = GetThreadId(context.Uri) ?? throw new ArgumentException(nameof(context.Uri));
        return Task.FromResult<ITabItemInstance>(context.Resolve<CodexThreadTabItem>(
            new TypedParameter(typeof(TabReference), new TabReference(context.Uri)),
            new TypedParameter(typeof(CodexThreadTarget), new CodexThreadTarget(threadId))));
    }

    private static string? GetThreadId(Uri uri)
    {
        const string prefix = CodexModuleConstants.ThreadPathPrefix;
        var path = UriTools.NormalizeUriPath(uri.AbsolutePath);
        if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var id = Uri.UnescapeDataString(path[prefix.Length..]);
        return string.IsNullOrWhiteSpace(id) || id.Contains('/') || id.Contains('\\') ? null : id;
    }
}

internal record CodexThreadTarget(string ThreadId);
