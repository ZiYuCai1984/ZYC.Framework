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
internal class CodexHomeTabItem : TabItemInstanceBase<CodexHomeView>, INavigableTabItemInstance
{
    public CodexHomeTabItem(ILifetimeScope lifetimeScope, TabReference tabReference)
        : base(lifetimeScope, tabReference)
    {
    }

    public override bool Localization => false;

    /// <summary>
    ///     Prepares a new thread in the working directory that the query of <paramref name="uri" /> names, if any.
    ///     The tab keeps its own URI, so that every later request for a new thread reaches it again.
    /// </summary>
    public Task<bool> TryNavigateAsync(Uri uri)
    {
        if (!string.Equals(uri.Scheme, TabReference.Uri.Scheme, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(uri.Host, CodexModuleConstants.Host, StringComparison.OrdinalIgnoreCase)
            || UriTools.NormalizeUriPath(uri.AbsolutePath) != "/")
        {
            return Task.FromResult(false);
        }

        if (UriBinder.TryBind<CodexHomeUriOptions>(uri, out var options)
            && options?.WorkingDirectory is { Length: > 0 } workingDirectory)
        {
            ((CodexHomeView)View).PrepareNewThread(workingDirectory);
        }

        return Task.FromResult(true);
    }
}
