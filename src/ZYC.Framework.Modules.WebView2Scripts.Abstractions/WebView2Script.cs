namespace ZYC.Framework.Modules.WebView2Scripts.Abstractions;

/// <summary>
///     A script file and the metadata read from its <c>==UserScript==</c> header.
/// </summary>
public class WebView2Script
{
    /// <summary>
    ///     Gets the identifier of the script: its file name in the scripts folder.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    ///     Gets the full path of the script file.
    /// </summary>
    public required string FilePath { get; init; }

    /// <summary>
    ///     Gets the <c>@name</c> of the script, or its file name when the header has none.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets the <c>@version</c> of the script.
    /// </summary>
    public string Version { get; init; } = "";

    /// <summary>
    ///     Gets the <c>@description</c> of the script.
    /// </summary>
    public string Description { get; init; } = "";

    /// <summary>
    ///     Gets the <c>@match</c> and <c>@include</c> patterns: the URLs the script runs on.
    /// </summary>
    /// <remarks>
    ///     A pattern is a glob where <c>*</c> matches any text, <c>*</c> or <c>&lt;all_urls&gt;</c> for every URL,
    ///     or a regular expression written as <c>/source/flags</c>.
    /// </remarks>
    public string[] Includes { get; init; } = [];

    /// <summary>
    ///     Gets the <c>@exclude</c> patterns: the URLs the script never runs on, even when they match
    ///     <see cref="Includes" />.
    /// </summary>
    public string[] Excludes { get; init; } = [];

    /// <summary>
    ///     Gets when the script runs in a document.
    /// </summary>
    public WebView2ScriptRunAt RunAt { get; init; } = WebView2ScriptRunAt.DocumentIdle;

    /// <summary>
    ///     Gets a value indicating whether the script runs only in top-level documents (<c>@noframes</c>).
    /// </summary>
    public bool IsNoFrames { get; init; }

    /// <summary>
    ///     Gets a value indicating whether the script is enabled.
    /// </summary>
    public bool IsEnabled { get; init; }

    /// <summary>
    ///     Gets the problems found in the header, such as an unknown <c>@run-at</c> value or a missing
    ///     <c>@match</c>.
    /// </summary>
    public string[] Problems { get; init; } = [];

    /// <summary>
    ///     Gets the time the script file was last written.
    /// </summary>
    public DateTimeOffset LastWriteTime { get; init; }
}
