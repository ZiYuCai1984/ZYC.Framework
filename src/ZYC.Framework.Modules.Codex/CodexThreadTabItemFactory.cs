using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
[TabItemRoute(Host = CodexModuleConstants.Host, Path = "/new")]
[TabItemRoute(Host = CodexModuleConstants.Host, Path = "/thread/", PathMatch = PathMatchMode.Prefix)]
internal class CodexThreadTabItemFactory : TabItemFactoryBase
{
    public override bool IsSingle => false;

    public override Task<bool> CheckUriMatchedAsync(Uri uri)
    {
        return Task.FromResult(uri.Scheme == ProductInfo.Scheme && AttributeMightMatch(uri) && Parse(uri) != null);
    }

    public override bool CanReuse(ITabItemInstance instance, Uri uri)
    {
        return instance is CodexThreadTabItem { ThreadId: { } threadId } && threadId == GetThreadId(uri);
    }

    public override Task<ITabItemInstance> CreateTabItemInstanceAsync(TabItemCreationContext context)
    {
        var target = Parse(context.Uri) ?? throw new ArgumentException(nameof(context.Uri));
        return Task.FromResult<ITabItemInstance>(context.Resolve<CodexThreadTabItem>(
            new TypedParameter(typeof(TabReference), new TabReference(context.Uri)),
            new TypedParameter(typeof(CodexThreadTarget), target)));
    }

    private static CodexThreadTarget? Parse(Uri uri)
    {
        if (UriTools.NormalizeUriPath(uri.AbsolutePath).Equals("/new", StringComparison.OrdinalIgnoreCase))
        {
            return UriBinder.TryBind<CodexThreadTarget>(uri, out var target) &&
                   !string.IsNullOrWhiteSpace(target?.WorkingDirectory) ? target : null;
        }

        return GetThreadId(uri) is { } id ? new CodexThreadTarget { ThreadId = id } : null;
    }

    private static string? GetThreadId(Uri uri)
    {
        const string prefix = "/thread/";
        var path = UriTools.NormalizeUriPath(uri.AbsolutePath);
        if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var id = Uri.UnescapeDataString(path[prefix.Length..]);
        return string.IsNullOrWhiteSpace(id) || id.Contains('/') || id.Contains('\\') ? null : id;
    }
}

internal record CodexThreadTarget([UriQueryName("cwd")] string? WorkingDirectory = null)
{
    public string? ThreadId { get; init; }
}
