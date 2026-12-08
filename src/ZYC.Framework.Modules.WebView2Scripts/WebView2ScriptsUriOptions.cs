using ZYC.Framework.Abstractions;
using ZYC.Framework.Modules.WebView2Scripts.Abstractions;

namespace ZYC.Framework.Modules.WebView2Scripts;

/// <summary>
///     The query of a scripts page URI, see <see cref="WebView2ScriptsModuleConstants.CreateScriptUri" />.
/// </summary>
internal record WebView2ScriptsUriOptions(
    [UriQueryName(WebView2ScriptsModuleConstants.ScriptIdQueryName)] string? ScriptId = null);
