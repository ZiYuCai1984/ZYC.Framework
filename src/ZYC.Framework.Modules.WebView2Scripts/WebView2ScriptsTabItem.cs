using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.WebView2Scripts.Abstractions;
using ZYC.Framework.Modules.WebView2Scripts.UI;

namespace ZYC.Framework.Modules.WebView2Scripts;

[Register]
[ConstantsSource(typeof(WebView2ScriptsModuleConstants))]
internal class WebView2ScriptsTabItem : TabItemInstanceBase<WebView2ScriptsView>, INavigableTabItemInstance
{
    public WebView2ScriptsTabItem(
        ILifetimeScope lifetimeScope,
        TabReference tabReference) : base(lifetimeScope, tabReference)
    {
    }

    /// <summary>
    ///     Selects the script that the query of <paramref name="uri" /> names, if any. The tab keeps its own URI,
    ///     so that every later request for a script reaches it again.
    /// </summary>
    public Task<bool> TryNavigateAsync(Uri uri)
    {
        if (!string.Equals(uri.Scheme, TabReference.Uri.Scheme, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(uri.Host, WebView2ScriptsModuleConstants.Host, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(false);
        }

        if (UriBinder.TryBind<WebView2ScriptsUriOptions>(uri, out var options)
            && options?.ScriptId is { Length: > 0 } scriptId)
        {
            ((WebView2ScriptsView)View).SelectScript(scriptId);
        }

        return Task.FromResult(true);
    }
}
