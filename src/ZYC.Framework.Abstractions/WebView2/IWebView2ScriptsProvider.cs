namespace ZYC.Framework.Abstractions.WebView2;

/// <summary>
///     Supplies scripts that WebView hosts inject into the documents they load.
/// </summary>
/// <remarks>
///     Hosts resolve every registered provider when their WebView is created, inject its scripts before the first
///     navigation, and inject them again whenever the provider raises <see cref="ScriptsChanged" />.
/// </remarks>
public interface IWebView2ScriptsProvider
{
    /// <summary>
    ///     Gets the scripts to inject.
    /// </summary>
    /// <returns>The scripts to inject.</returns>
    IWebView2Script[] GetScripts();

    /// <summary>
    ///     Occurs after the scripts returned by <see cref="GetScripts" /> have changed. It may be raised on any thread.
    /// </summary>
    event EventHandler<WebView2ScriptsChangedEventArgs>? ScriptsChanged;
}
