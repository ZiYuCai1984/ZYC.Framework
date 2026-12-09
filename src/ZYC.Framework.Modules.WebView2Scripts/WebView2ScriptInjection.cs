using System.Text.Json;
using ZYC.Framework.Abstractions.WebView2;
using ZYC.Framework.Modules.WebView2Scripts.Abstractions;

namespace ZYC.Framework.Modules.WebView2Scripts;

/// <summary>
///     A script wrapped for injection: the wrapper checks the document URL against the script's patterns and
///     runs the script at its <c>@run-at</c> time, in the page's main world, isolating its exceptions.
/// </summary>
internal class WebView2ScriptInjection : IWebView2Script
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new(JsonSerializerDefaults.Web);

    public WebView2ScriptInjection(string id, string name, WebView2ScriptDefinition definition, string scriptSource)
    {
        Id = id;
        Name = name;
        Definition = definition;
        Source = Build(id, name, definition, scriptSource);
    }

    private WebView2ScriptDefinition Definition { get; }

    public string Id { get; }

    public string Name { get; }

    public Uri NavigateUri => WebView2ScriptsModuleConstants.CreateScriptUri(Id);

    public string Source { get; }

    public bool IsMatch(string uri)
    {
        return Definition.IsMatch(uri);
    }

    private static string Build(string id, string name, WebView2ScriptDefinition definition, string scriptSource)
    {
        var metadata = JsonSerializer.Serialize(new
        {
            id,
            name,
            includes = definition.Includes.Select(ToJson),
            excludes = definition.Excludes.Select(ToJson),
            runAt = ToRunAtValue(definition.RunAt),
            noFrames = definition.IsNoFrames
        }, JsonSerializerOptions);

        // The script body is placed on lines of its own so that a trailing line comment cannot swallow the wrapper.
        return $$"""
                 (() => {
                 const __zycWebView2Script = {{metadata}};
                 if (__zycWebView2Script.noFrames && window.top !== window.self) {
                     return;
                 }
                 const __zycTest = (pattern) => {
                     try {
                         return new RegExp(pattern.source, pattern.flags).test(location.href);
                     } catch (e) {
                         console.warn(`[WebView2Script] ${__zycWebView2Script.name}: invalid pattern /${pattern.source}/${pattern.flags}`, e);
                         return false;
                     }
                 };
                 if (!__zycWebView2Script.includes.some(__zycTest) || __zycWebView2Script.excludes.some(__zycTest)) {
                     return;
                 }
                 const __zycRun = () => {
                     try {
                         (function () {
                 {{scriptSource}}
                         }).call(window);
                     } catch (e) {
                         console.error(`[WebView2Script] ${__zycWebView2Script.name} failed.`, e);
                     }
                 };
                 if (__zycWebView2Script.runAt === "document-end" && document.readyState === "loading") {
                     document.addEventListener("DOMContentLoaded", __zycRun, { once: true });
                 } else if (__zycWebView2Script.runAt === "document-idle" && document.readyState !== "complete") {
                     window.addEventListener("load", __zycRun, { once: true });
                 } else {
                     __zycRun();
                 }
                 })();
                 //# sourceURL=webview2script:///{{Uri.EscapeDataString(id)}}
                 """;
    }

    private static object ToJson(WebView2ScriptPattern pattern)
    {
        return new { source = pattern.RegexSource, flags = pattern.RegexFlags };
    }

    private static string ToRunAtValue(WebView2ScriptRunAt runAt)
    {
        return runAt switch
        {
            WebView2ScriptRunAt.DocumentStart => "document-start",
            WebView2ScriptRunAt.DocumentEnd => "document-end",
            _ => "document-idle"
        };
    }
}