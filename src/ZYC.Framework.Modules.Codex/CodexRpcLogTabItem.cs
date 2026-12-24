using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.UI;

namespace ZYC.Framework.Modules.Codex;

[Register]
[ConstantsSource(typeof(CodexModuleConstants))]
internal class CodexRpcLogTabItem : TabItemInstanceBase<CodexRpcLogView>, INavigableTabItemInstance
{
    public CodexRpcLogTabItem(ILifetimeScope lifetimeScope, TabReference tabReference)
        : base(lifetimeScope, tabReference)
    {
    }

    public override string Title => "Codex RPC Log";

    public override bool Localization => false;

    /// <summary>
    ///     Filters the log to the thread that the query of <paramref name="uri" /> names, if any.
    ///     The tab keeps its own URI, so that every later request for the log reaches it again.
    /// </summary>
    public Task<bool> TryNavigateAsync(Uri uri)
    {
        if (!string.Equals(uri.Scheme, TabReference.Uri.Scheme, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(uri.Host, CodexModuleConstants.Host, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(UriTools.NormalizeUriPath(uri.AbsolutePath), CodexModuleConstants.RpcLogPath,
                StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(false);
        }

        if (UriBinder.TryBind<CodexRpcLogUriOptions>(uri, out var options)
            && options?.ThreadId is { Length: > 0 } threadId)
        {
            ((CodexRpcLogView)View).ShowThread(threadId);
        }

        return Task.FromResult(true);
    }
}
