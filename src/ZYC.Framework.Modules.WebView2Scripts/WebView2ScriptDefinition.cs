using ZYC.Framework.Modules.WebView2Scripts.Abstractions;

namespace ZYC.Framework.Modules.WebView2Scripts;

/// <summary>
///     The metadata of a script as read from its <c>==UserScript==</c> header.
/// </summary>
internal class WebView2ScriptDefinition
{
    private const string HeaderStart = "==UserScript==";

    private const string HeaderEnd = "==/UserScript==";

    public string? Name { get; private set; }

    public string Version { get; private set; } = "";

    public string Description { get; private set; } = "";

    public List<string> IncludeTexts { get; } = new();

    public List<string> ExcludeTexts { get; } = new();

    public List<WebView2ScriptPattern> Includes { get; } = new();

    public List<WebView2ScriptPattern> Excludes { get; } = new();

    public WebView2ScriptRunAt RunAt { get; private set; } = WebView2ScriptRunAt.DocumentIdle;

    public bool IsNoFrames { get; private set; }

    public List<string> Problems { get; } = new();

    /// <summary>
    ///     Determines with .NET whether the script runs on a URI; a pattern .NET cannot test counts as matching for
    ///     <see cref="Includes" /> and as not matching for <see cref="Excludes" />.
    /// </summary>
    public bool IsMatch(string uri)
    {
        return Includes.Any(pattern => pattern.TryMatch(uri) ?? true)
               && !Excludes.Any(pattern => pattern.TryMatch(uri) ?? false);
    }

    public static WebView2ScriptDefinition Parse(string source)
    {
        var definition = new WebView2ScriptDefinition();

        var isHeaderFound = false;
        var isHeaderClosed = false;
        foreach (var rawLine in source.Split('\n'))
        {
            var line = rawLine.Trim();
            if (!isHeaderFound)
            {
                isHeaderFound = IsHeaderMarker(line, HeaderStart);
                continue;
            }

            if (IsHeaderMarker(line, HeaderEnd))
            {
                isHeaderClosed = true;
                break;
            }

            if (TryReadMetadata(line, out var key, out var value))
            {
                definition.Apply(key, value);
            }
        }

        if (!isHeaderFound)
        {
            definition.Problems.Add($"No {HeaderStart} header.");
        }
        else if (!isHeaderClosed)
        {
            definition.Problems.Add($"The {HeaderStart} header is not closed with {HeaderEnd}.");
        }

        if (definition.IncludeTexts.Count == 0)
        {
            definition.Problems.Add("No @match or @include: the script runs nowhere.");
        }

        return definition;
    }

    private static bool IsHeaderMarker(string line, string marker)
    {
        return line.StartsWith("//", StringComparison.Ordinal)
               && line[2..].Trim().Equals(marker, StringComparison.Ordinal);
    }

    private static bool TryReadMetadata(string line, out string key, out string value)
    {
        key = "";
        value = "";

        if (!line.StartsWith("//", StringComparison.Ordinal))
        {
            return false;
        }

        var content = line[2..].Trim();
        if (!content.StartsWith('@') || content.Length == 1)
        {
            return false;
        }

        var separator = content.IndexOfAny([' ', '\t']);
        key = separator < 0 ? content[1..] : content[1..separator];
        value = separator < 0 ? "" : content[separator..].Trim();
        return true;
    }

    private void Apply(string key, string value)
    {
        switch (key)
        {
            case "name":
                Name ??= value;
                break;
            case "version":
                Version = value;
                break;
            case "description":
                Description = value;
                break;
            case "match":
            case "include":
                AddPattern(value, IncludeTexts, Includes);
                break;
            case "exclude":
            case "exclude-match":
                AddPattern(value, ExcludeTexts, Excludes);
                break;
            case "run-at":
                RunAt = ParseRunAt(value);
                break;
            case "noframes":
                IsNoFrames = true;
                break;
            case "grant" when value != "none":
                Problems.Add($"@grant {value} is not supported: scripts run in the page, like @grant none.");
                break;
            case "require":
            case "resource":
                Problems.Add($"@{key} is not supported and is ignored.");
                break;
        }
    }

    private void AddPattern(string text, List<string> texts, List<WebView2ScriptPattern> patterns)
    {
        texts.Add(text);
        if (WebView2ScriptPattern.TryParse(text, out var pattern, out var problem))
        {
            patterns.Add(pattern!);
        }
        else
        {
            Problems.Add(problem!);
        }
    }

    private WebView2ScriptRunAt ParseRunAt(string value)
    {
        switch (value)
        {
            case "document-start":
                return WebView2ScriptRunAt.DocumentStart;
            case "document-end":
            case "document-body":
                return WebView2ScriptRunAt.DocumentEnd;
            case "document-idle":
                return WebView2ScriptRunAt.DocumentIdle;
            default:
                Problems.Add($"Unknown @run-at '{value}': document-idle is used.");
                return WebView2ScriptRunAt.DocumentIdle;
        }
    }
}