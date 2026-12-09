namespace ZYC.Framework.Modules.WebView2Scripts.Abstractions;

/// <summary>
///     When a script runs in a document, set with its <c>@run-at</c> metadata key.
/// </summary>
public enum WebView2ScriptRunAt
{
    /// <summary>
    ///     <c>document-start</c>: as soon as the document is created, before the page's own scripts.
    /// </summary>
    DocumentStart,

    /// <summary>
    ///     <c>document-end</c>: when the DOM has been parsed (<c>DOMContentLoaded</c>).
    /// </summary>
    DocumentEnd,

    /// <summary>
    ///     <c>document-idle</c>: when the page and its resources have loaded (<c>load</c>). The default.
    /// </summary>
    DocumentIdle
}
