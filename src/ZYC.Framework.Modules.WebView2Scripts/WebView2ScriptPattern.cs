using System.Text;
using System.Text.RegularExpressions;

namespace ZYC.Framework.Modules.WebView2Scripts;

/// <summary>
///     A <c>@match</c>, <c>@include</c> or <c>@exclude</c> pattern, turned into a regular expression that both the
///     injected JavaScript and .NET can test.
/// </summary>
internal class WebView2ScriptPattern
{
    private const string RegexMetaCharacters = @"\^$.|?*+()[]{}";

    private const string AllowedRegexFlags = "dgimsuvy";

    private static readonly TimeSpan MatchTimeout = TimeSpan.FromMilliseconds(200);

    private WebView2ScriptPattern(string text, string regexSource, string regexFlags)
    {
        Text = text;
        RegexSource = regexSource;
        RegexFlags = regexFlags;
        DotNetRegex = TryCreateDotNetRegex(regexSource, regexFlags);
    }

    public string Text { get; }

    /// <summary>
    ///     Gets the source of the JavaScript <c>RegExp</c>.
    /// </summary>
    public string RegexSource { get; }

    /// <summary>
    ///     Gets the flags of the JavaScript <c>RegExp</c>.
    /// </summary>
    public string RegexFlags { get; }

    /// <summary>
    ///     Gets the .NET equivalent of the pattern, or <c>null</c> when .NET cannot parse the JavaScript source.
    /// </summary>
    private Regex? DotNetRegex { get; }

    /// <summary>
    ///     Parses a pattern: <c>/source/flags</c> is a regular expression, <c>*</c> and <c>&lt;all_urls&gt;</c> match
    ///     every URL, and anything else is a glob where <c>*</c> matches any text.
    /// </summary>
    public static bool TryParse(string text, out WebView2ScriptPattern? pattern, out string? problem)
    {
        pattern = null;
        problem = null;

        text = text.Trim();
        if (text.Length == 0)
        {
            problem = "Empty pattern.";
            return false;
        }

        if (text is "*" or "<all_urls>")
        {
            pattern = new WebView2ScriptPattern(text, "^.*$", "");
            return true;
        }

        if (text.StartsWith('/'))
        {
            var lastSlash = text.LastIndexOf('/');
            if (lastSlash <= 1)
            {
                problem = $"Invalid pattern '{text}': a regular expression is written as /source/flags.";
                return false;
            }

            var flags = text[(lastSlash + 1)..];
            if (flags.Any(flag => !AllowedRegexFlags.Contains(flag)))
            {
                problem = $"Invalid pattern '{text}': unknown regular expression flags '{flags}'.";
                return false;
            }

            pattern = new WebView2ScriptPattern(text, text[1..lastSlash], flags);
            return true;
        }

        pattern = new WebView2ScriptPattern(text, GlobToRegexSource(text), "");
        return true;
    }

    /// <summary>
    ///     Tests the pattern against a URI with .NET.
    /// </summary>
    /// <returns>Whether the URI matches, or <c>null</c> when .NET cannot tell.</returns>
    public bool? TryMatch(string uri)
    {
        if (DotNetRegex == null)
        {
            return null;
        }

        try
        {
            return DotNetRegex.IsMatch(uri);
        }
        catch (RegexMatchTimeoutException)
        {
            return null;
        }
    }

    private static string GlobToRegexSource(string glob)
    {
        var builder = new StringBuilder("^");
        for (var index = 0; index < glob.Length; index++)
        {
            // "*://*.example.com/*" also matches "example.com" itself, like a Chrome match pattern.
            const string anySubdomain = "://*.";
            if (string.CompareOrdinal(glob, index, anySubdomain, 0, anySubdomain.Length) == 0)
            {
                builder.Append(@"://(?:[^/]*\.)?");
                index += anySubdomain.Length - 1;
                continue;
            }

            var character = glob[index];
            if (character == '*')
            {
                builder.Append(".*");
                continue;
            }

            if (RegexMetaCharacters.Contains(character))
            {
                builder.Append('\\');
            }

            builder.Append(character);
        }

        builder.Append('$');
        return builder.ToString();
    }

    private static Regex? TryCreateDotNetRegex(string source, string flags)
    {
        var options = RegexOptions.CultureInvariant;
        if (flags.Contains('i'))
        {
            options |= RegexOptions.IgnoreCase;
        }

        if (flags.Contains('m'))
        {
            options |= RegexOptions.Multiline;
        }

        if (flags.Contains('s'))
        {
            options |= RegexOptions.Singleline;
        }

        try
        {
            return new Regex(source, options, MatchTimeout);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
