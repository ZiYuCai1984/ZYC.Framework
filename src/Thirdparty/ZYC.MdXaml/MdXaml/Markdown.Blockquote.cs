using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;

#pragma warning disable IDE0056
#pragma warning disable IDE0057

namespace ZYC.MdXaml;

public partial class Markdown
{
    private static readonly Regex _blockquoteFirst = new(@"
            ^
            ([>].*)
            (\n[>].*)*
            [\n]*
            ", RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    private Section BlockquotesEvaluator(Match match)
    {
        // trim '>'
        var trimmedTxt = string.Join(
                "\n",
                match.Value.Trim().Split('\n')
                    .Select(txt =>
                    {
                        if (txt.Length <= 1) return string.Empty;
                        var trimmed = txt.Substring(1);
                        if (trimmed.FirstOrDefault() == ' ') trimmed = trimmed.Substring(1);
                        return trimmed;
                    })
                    .ToArray()
        );

        var blocks = PrivateRunBlockGamut(TextUtil.Normalize(trimmedTxt), ParseParam.SupportTextAlignment);
        var result = Create<Section, Block>(blocks);
        if (BlockquoteStyle is not null)
        {
            result.Style = BlockquoteStyle;
        }
        if (!DisabledTag)
        {
            result.Tag = TagBlockquote;
        }

        return result;
    }
}
