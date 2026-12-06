namespace ZYC.Framework.WebView2;

public partial class WebViewHostBase
{
    /// <summary>
    ///     Gets a value indicating whether this host installs the private browser extensions embedded in
    ///     ZYC.Framework.WebView2 (its <c>BrowserExtensions</c> folder) into its WebView2 profile.
    /// </summary>
    /// <remarks>
    ///     Browser extensions belong to a WebView2 profile, not to a single WebView: once any host installs them, they
    ///     run in every WebView that uses the same User Data Folder and profile. A host that must not run them needs
    ///     its own <see cref="WebView2UserDataFolder" /> as well as returning <c>false</c> here.
    /// </remarks>
    protected virtual bool IsPrivateBrowserExtensionsEnabled => true;

    /// <summary>
    ///     Installs the private browser extensions; must run before the first navigation so that content scripts
    ///     apply to it.
    /// </summary>
    private async Task EnsurePrivateBrowserExtensionsAsync()
    {
        if (!IsPrivateBrowserExtensionsEnabled)
        {
            return;
        }

        try
        {
            await PrivateBrowserExtensionInstaller.EnsureInstalledAsync(CoreWebView2);
        }
        catch (Exception e)
        {
            Logger.Error(e);
        }
    }
}
