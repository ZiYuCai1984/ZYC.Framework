namespace ZYC.Framework.Abstractions.WebView2;

/// <summary>
///     A script that WebView hosts inject into every document they create.
/// </summary>
public interface IWebView2Script
{
    /// <summary>
    ///     Gets the identifier of the script, unique within its <see cref="IWebView2ScriptsProvider" />.
    /// </summary>
    string Id { get; }

    /// <summary>
    ///     Gets the display name of the script.
    /// </summary>
    string Name { get; }

    /// <summary>
    ///     Gets the URI that WebView hosts navigate to when the user opens the script, such as the page that shows
    ///     its details, or <c>null</c> if the script cannot be opened.
    /// </summary>
    Uri? NavigateUri { get; }

    /// <summary>
    ///     Gets the JavaScript source injected when a document is created, before the page's own scripts run.
    /// </summary>
    /// <remarks>
    ///     The source runs in the main world of every frame, for every URL. It must check the URL itself and do
    ///     nothing in documents it does not target.
    /// </remarks>
    string Source { get; }

    /// <summary>
    ///     Determines whether the script acts on the specified document URI.
    /// </summary>
    /// <param name="uri">The URI of a document.</param>
    /// <returns>
    ///     <c>true</c> if the script acts on the document, or when that cannot be determined; otherwise, <c>false</c>.
    /// </returns>
    /// <remarks>
    ///     Hosts use this only to decide whether a change to the script needs a reload of the document they show.
    /// </remarks>
    bool IsMatch(string uri);
}
