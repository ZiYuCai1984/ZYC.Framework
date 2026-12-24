using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;

#pragma warning disable IDE0056
#pragma warning disable IDE0057

namespace ZYC.MdXaml;

public partial class Markdown
{
    private static readonly Regex _note = new(@"
                ^(\<)       # $1 = starting marker <
                [ ]*
                (.+?)       # $2 = Header text
                [ ]*
                \>*         # optional closing >'s (not counted)
                \n+
            ", RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    /// <summary>
    /// Turn Markdown into HTML paragraphs.
    /// </summary>
    /// <remarks>
    /// < Note
    /// </remarks>
    private Block NoteEvaluator(Match match, bool supportTextAlignment)
    {
        string text = match.Groups[2].Value;

        TextAlignment? indiAlignment = null;

        if (supportTextAlignment)
        {
            var alignMatch = _align.Match(text);
            if (alignMatch.Success)
            {
                text = text.Substring(alignMatch.Length);
                switch (alignMatch.Groups[1].Value)
                {
                    case "<":
                        indiAlignment = TextAlignment.Left;
                        break;
                    case ">":
                        indiAlignment = TextAlignment.Right;
                        break;
                    case "=":
                        indiAlignment = TextAlignment.Center;
                        break;
                }
            }
        }

        return NoteComment(PrivateRunSpanGamut(text), indiAlignment);
    }

    public Block NoteComment(IEnumerable<Inline> content, TextAlignment? indiAlignment)
    {
        var block = Create<Paragraph, Inline>(content);
        if (NoteStyle is not null)
        {
            block.Style = NoteStyle;
        }
        if (!DisabledTag)
        {
            block.Tag = TagNote;
        }
        if (indiAlignment.HasValue)
        {
            block.TextAlignment = indiAlignment.Value;
        }

        return block;
    }
}
