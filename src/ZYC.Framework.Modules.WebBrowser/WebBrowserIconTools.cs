using ZYC.Framework.Abstractions;
using ZYC.Framework.Modules.WebBrowser.Abstractions;

namespace ZYC.Framework.Modules.WebBrowser;

internal static class WebBrowserIconTools
{
    /// <summary>
    ///     Resets <see cref="WebBrowserState.Icon" /> to the default icon when it belongs to another home page
    ///     than <see cref="WebBrowserConfig.StartupUri" />.
    /// </summary>
    public static void InvalidateIcon(WebBrowserConfig webBrowserConfig, WebBrowserState webBrowserState)
    {
        var startupUri = webBrowserConfig.StartupUri;
        if (string.Equals(webBrowserState.StartupUri, startupUri, StringComparison.Ordinal))
        {
            return;
        }

        webBrowserState.Icon = WebBrowserModuleConstants.MenuIcon;
        webBrowserState.StartupUri = startupUri;
    }

    /// <summary>
    ///     Caches the favicon of a navigation that was started for <paramref name="startupUri" />,
    ///     unless the home page has changed since then.
    /// </summary>
    public static void UpdateIcon(
        WebBrowserConfig webBrowserConfig,
        WebBrowserState webBrowserState,
        string startupUri,
        string icon)
    {
        if (!string.Equals(webBrowserConfig.StartupUri, startupUri, StringComparison.Ordinal))
        {
            return;
        }

        webBrowserState.Icon = icon;
        webBrowserState.StartupUri = startupUri;
    }

    /// <summary>
    ///     Determines whether a navigation target is the home page; both are compared as absolute URIs,
    ///     so "https://google.com" matches the "https://google.com/" that WebView2 reports.
    /// </summary>
    public static bool IsHomePage(string uri, string startupUri)
    {
        return Uri.TryCreate(uri, UriKind.Absolute, out var target)
               && Uri.TryCreate(startupUri, UriKind.Absolute, out var homePage)
               && UriTools.Equals(target, homePage);
    }
}
