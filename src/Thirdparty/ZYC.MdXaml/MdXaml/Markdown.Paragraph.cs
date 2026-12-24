using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;

#pragma warning disable IDE0056
#pragma warning disable IDE0057

namespace ZYC.MdXaml;

public partial class Markdown
{
    private static readonly Regex _align = new(@"^p([<=>])\.", RegexOptions.Compiled);
    private static readonly Regex _newlinesLeadingTrailing = new(@"^\n+|\n+\z", RegexOptions.Compiled);
    private static readonly Regex _newlinesMultiple = new(@"\n{2,}", RegexOptions.Compiled);

    /// <summary>
    /// splits on two or more newlines, to form "paragraphs";    
    /// </summary>
    private IEnumerable<Block> FormParagraphs(string text, bool supportTextAlignment)
    {
        var trimemdText = _newlinesLeadingTrailing.Replace(text, "");

        string[] grafs = trimemdText == "" ?
            EnumerableExt.Empty<string>() :
            _newlinesMultiple.Split(trimemdText);

        foreach (var g in grafs)
        {
            var chip = g;

            TextAlignment? indiAlignment = null;

            if (supportTextAlignment)
            {
                var alignMatch = _align.Match(chip);
                if (alignMatch.Success)
                {
                    chip = chip.Substring(alignMatch.Length);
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

            var block = Create<Paragraph, Inline>(PrivateRunSpanGamut(chip));
            if (NormalParagraphStyle is not null)
            {
                block.Style = NormalParagraphStyle;
            }
            if (indiAlignment.HasValue)
            {
                block.TextAlignment = indiAlignment.Value;
            }

            yield return block;
        }
    }
}
