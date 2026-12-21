using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Path = System.IO.Path;

namespace ZYC.MdXaml;

public partial class Markdown
{
    /// <summary>
    /// Reusable pattern to match balanced [brackets]. See Friedl's 
    /// "Mastering Regular Expressions", 2nd Ed., pp. 328-331.
    /// </summary>
    private static readonly string _nestedBracketsPattern =
                TextUtil.RepeatString(@"
                    (?>              # Atomic matching
                       [^\[\]]+      # Anything other than brackets
                     |
                       \[
                           ", _nestDepth)
                + TextUtil.RepeatString(
                @" \]
                    )*"
                , _nestDepth);

    /// <summary>
    /// Reusable pattern to match balanced (parens). See Friedl's 
    /// "Mastering Regular Expressions", 2nd Ed., pp. 328-331.
    /// </summary>
    private static readonly string _nestedParensPattern =
                TextUtil.RepeatString(@"
                    (?>            # Atomic matching
                       [^()\n\t]+? # Anything other than parens or whitespace
                     |
                       \(
                           ", _nestDepth)
                + TextUtil.RepeatString(
                @" \)
                    )*?"
                , _nestDepth);

    private static readonly Regex _imageOrHrefInline = new(string.Format(@"
                (                           # wrap whole match in $1
                    (!)?                    # image maker = $2
                    \[
                        ({0})               # link text = $3
                    \]
                    \(                      # literal paren
                        [ ]*
                        ({1})               # href = $4
                        [ ]*
                        (                   # $5
                        (['""])             # quote char = $6
                        (.*?)               # title = $7
                        \6                  # matching quote
                        [ ]*                # ignore any spaces between closing quote and )
                        )?                  # title is optional
                    \)
                )", _nestedBracketsPattern, _nestedParensPattern),
              RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    private static readonly Regex _resizeImage = new(string.Format(@"
                (                           # wrap whole match in $1
                    (!)                     # image maker = $2
                    \[
                        ({0})               # link text = $3
                    \]
                    \(                      # literal paren
                        [ ]*
                        ({1})               # href = $4
                        [ ]*
                        (                   # $5
                        (['""])             # quote char = $6
                        (.*?)               # title = $7
                        \6                  # matching quote
                        [ ]*                # ignore any spaces between closing quote and )
                        )?                  # title is optional
                    \)
                    \{{
                        ([^\}}]+)             # size = $8
                    \}}
                )", _nestedBracketsPattern, _nestedParensPattern),
              RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    private static readonly Regex _stylePattern = new Regex(@"
                [ ]+
                (?<name>width|height)
                [ ]*
                =
                [ ]*
                (?<value>[0-9]*(\.[0-9]+)?) 
                (?<unit>(%|em|ex|mm|Q|cm|in|pt|pc|px|))
                ",
            RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    private Inline ImageOrHrefInlineEvaluator(Match match)
    {
        if (String.IsNullOrEmpty(match.Groups[2].Value))
        {
            return TreatsAsHref(match);
        }
        else
        {
            return TreatsAsImage(match);
        }
    }

    private Inline TreatsAsHref(Match match)
    {
        string linkText = match.Groups[3].Value;
        string url = match.Groups[4].Value;
        string title = match.Groups[7].Value;

        var result = Create<Hyperlink, Inline>(PrivateRunSpanGamut(linkText));
        result.CommandParameter = url;
        result.Command = HyperlinkCommand;
        if (OnHyperLinkClicked is not null)
        {
            var holder = new CallbackHolder(OnHyperLinkClicked);
            result.Click += holder.Clicked;
        }

        if (!DisabledTootip)
        {
            result.ToolTip = string.IsNullOrWhiteSpace(title) ?
                url :
                String.Format("\"{0}\"\r\n{1}", title, url);
        }

        if (LinkStyle is not null)
        {
            result.Style = LinkStyle;
        }

        return result;
    }

    private Inline TreatsAsImage(Match match)
    {
        string linkText = match.Groups[3].Value;
        string urlTxt = match.Groups[4].Value;
        string title = match.Groups[7].Value;

        try
        {
            return LoadImage(linkText, urlTxt, title);
        }
        catch (Exception ex)
        {
            var errorRun = new Run($"Error: Can not load image from {urlTxt}, {ex.Message}");
            errorRun.Foreground = Brushes.Red;
            return errorRun;
        }
    }

    private Inline ImageWithSizeEvaluator(Match match)
    {
        string linkText = match.Groups[3].Value;
        string urlTxt = match.Groups[4].Value;
        string title = match.Groups[7].Value;
        string style = " " + match.Groups[8].Value;

        List<Action<FrameworkElement>> effects = new();
        foreach (var mch in _stylePattern.Matches(style).Cast<Match>())
        {
            if (!ImageIndicate.TryCreate(mch.Groups["value"].Value, mch.Groups["unit"].Value, out var indicate))
                continue;

            effects.Add(mch.Groups["name"].Value == "width" ?
                indicate.ApplyToWidth : indicate.ApplyToHeight);
        }

        InlineUIContainer image = LoadImage(linkText, urlTxt, title, (container, image, source) =>
        {
            if (container.Child is FrameworkElement element)
                foreach (var effect in effects)
                    effect(element);
        });

        return image;
    }

    public InlineUIContainer LoadImage(
        string? tag, string urlTxt, string? tooltipTxt,
        Action<InlineUIContainer, Image?, ImageSource?>? onSuccess = null)
    {
        var urls = new List<Uri>();

        if (Uri.IsWellFormedUriString(urlTxt, UriKind.Absolute) || Path.IsPathRooted(urlTxt))
        {
            urls.Add(new Uri(urlTxt));
        }
        else
        {
            if (BaseUri is not null)
            {
                urls.Add(new Uri(BaseUri, urlTxt));
            }
            if (AssetPathRoot is not null)
            {
                if (Uri.IsWellFormedUriString(AssetPathRoot, UriKind.Absolute))
                {
                    urls.Add(new Uri(new Uri(AssetPathRoot), urlTxt));
                }
                else if (Path.IsPathRooted(AssetPathRoot))
                {
                    urls.Add(new Uri(Path.Combine(AssetPathRoot, urlTxt)));
                }
            }
        }

        var container = new InlineUIContainer();
        var loading = new ImageLoading(this, tag, urlTxt, tooltipTxt, container, onSuccess);

        if (DisabledLazyLoad)
        {
            loading.Treats(LoaderManager.LoadImage(urls));
        }
        else
        {
            container.Child = new Label() { Content = $"Load {urlTxt}" };
            loading.Treats(LoaderManager.LoadImageAsync(urls));
        }

        return container;
    }
}
