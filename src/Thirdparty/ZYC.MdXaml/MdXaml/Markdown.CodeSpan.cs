using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;

namespace ZYC.MdXaml;

public partial class Markdown
{
    //    * You can use multiple backticks as the delimiters if you want to
    //        include literal backticks in the code span. So, this input:
    //
    //        Just type ``foo `bar` baz`` at the prompt.
    //
    //        Will translate to:
    //
    //          <p>Just type <code>foo `bar` baz</code> at the prompt.</p>
    //
    //        There's no arbitrary limit to the number of backticks you
    //        can use as delimters. If you need three consecutive backticks
    //        in your code, use four for delimiters, etc.
    //
    //    * You can use spaces to get literal backticks at the edges:
    //
    //          ... type `` `bar` `` ...
    //
    //        Turns to:
    //
    //          ... type <code>`bar`</code> ...         
    //
    private static readonly Regex _codeSpan = new(@"
                    (?<!\\)   # Character before opening ` can't be a backslash
                    (`+)      # $1 = Opening run of `
                    (.+?)     # $2 = The code block
                    (?<!`)
                    \1
                    (?!`)", RegexOptions.IgnorePatternWhitespace | RegexOptions.Singleline | RegexOptions.Compiled);

    /// <summary>
    /// Turn Markdown `code spans` into HTML code tags
    /// </summary>
    private Inline CodeSpanEvaluator(Match match)
    {
        string span = match.Groups[2].Value;
        span = Regex.Replace(span, @"^[ ]*", ""); // leading whitespace
        span = Regex.Replace(span, @"[ ]*$", ""); // trailing whitespace

        var result = new Run(span);
        if (CodeStyle is not null)
        {
            result.Style = CodeStyle;
        }
        if (!DisabledTag)
        {
            result.Tag = TagCode;
        }

        return result;
    }
}
