namespace ZYC.Framework.Abstractions.WebView2;

/// <summary>
///     Provides data for <see cref="IWebView2ScriptsProvider.ScriptsChanged" />.
/// </summary>
public class WebView2ScriptsChangedEventArgs : EventArgs
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="WebView2ScriptsChangedEventArgs" /> class.
    /// </summary>
    /// <param name="changedScripts">
    ///     The scripts that were added, removed or changed: the previous version of each removed or changed script and
    ///     the current version of each added or changed script.
    /// </param>
    /// <param name="isReloadRequested">
    ///     <c>true</c> to ask hosts to reload a document that any of <paramref name="changedScripts" /> acts on.
    /// </param>
    public WebView2ScriptsChangedEventArgs(IWebView2Script[] changedScripts, bool isReloadRequested)
    {
        ChangedScripts = changedScripts;
        IsReloadRequested = isReloadRequested;
    }

    /// <summary>
    ///     Gets the scripts that were added, removed or changed, in their previous and current versions.
    /// </summary>
    public IWebView2Script[] ChangedScripts { get; }

    /// <summary>
    ///     Gets a value indicating whether hosts should reload a document that any of <see cref="ChangedScripts" />
    ///     acts on, so that the change takes effect there.
    /// </summary>
    public bool IsReloadRequested { get; }
}
