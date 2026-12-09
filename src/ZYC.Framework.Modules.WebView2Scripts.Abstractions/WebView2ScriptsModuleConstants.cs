using ZYC.Framework.Abstractions;

#pragma warning disable CS1591

namespace ZYC.Framework.Modules.WebView2Scripts.Abstractions;

public static class WebView2ScriptsModuleConstants
{
    public const string Host = "webview2scripts";

    public const string Title = "WebView2 Scripts";

    public const string Icon = "ScriptTextOutline";

    public const string DefaultScriptsFolderName = "WebView2Scripts";

    public const string ScriptFileSearchPattern = "*.js";

    public const string ScriptIdQueryName = "id";

    public static Uri Uri => UriTools.CreateAppUri(Host);

    /// <summary>
    ///     Creates the URI of the scripts page with the script that has the specified identifier selected.
    /// </summary>
    /// <param name="scriptId">The identifier of the script, see <see cref="WebView2Script.Id" />.</param>
    public static Uri CreateScriptUri(string scriptId)
    {
        return UriTools.CreateAppUri(Host, "", $"{ScriptIdQueryName}={System.Uri.EscapeDataString(scriptId)}");
    }
}
