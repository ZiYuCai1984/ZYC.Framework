using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;

namespace ZYC.MdXaml;

public partial class Markdown
{
    private static readonly Regex _headerSetext = new(@"
                ^(.+?)
                [ ]*
                \n
                (=+|-+)     # $1 = string of ='s or -'s
                [ ]*
                \n+",
            RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    private static readonly Regex _headerAtx = new(@"
                ^(\#{1,6})  # $1 = string of #'s
                [ ]*
                (.+?)       # $2 = Header text
                [ ]*
                \#*         # optional closing #'s (not counted)
                \n+",
            RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    /// <summary>
    /// Turn Markdown headers into HTML header tags
    /// </summary>
    /// <remarks>
    /// Header 1  
    /// ========  
    /// 
    /// Header 2  
    /// --------  
    /// 
    /// # Header 1  
    /// ## Header 2  
    /// ## Header 2 with closing hashes ##  
    /// ...  
    /// ###### Header 6  
    /// </remarks>
    private Block SetextHeaderEvaluator(Match match)
    {
        string header = match.Groups[1].Value;
        int level = match.Groups[2].Value.StartsWith("=") ? 1 : 2;

        //TODO: Style the paragraph based on the header level
        return CreateHeader(level, PrivateRunSpanGamut(header.Trim()));
    }

    private Block AtxHeaderEvaluator(Match match)
    {
        string header = match.Groups[2].Value;
        int level = match.Groups[1].Value.Length;
        return CreateHeader(level, PrivateRunSpanGamut(header));
    }

    public Block CreateHeader(int level, IEnumerable<Inline> content)
    {
        var block = Create<Paragraph, Inline>(content);

        switch (level)
        {
            case 1:
                if (Heading1Style is not null)
                {
                    block.Style = Heading1Style;
                }
                if (!DisabledTag)
                {
                    block.Tag = TagHeading1;
                }
                break;

            case 2:
                if (Heading2Style is not null)
                {
                    block.Style = Heading2Style;
                }
                if (!DisabledTag)
                {
                    block.Tag = TagHeading2;
                }
                break;

            case 3:
                if (Heading3Style is not null)
                {
                    block.Style = Heading3Style;
                }
                if (!DisabledTag)
                {
                    block.Tag = TagHeading3;
                }
                break;

            case 4:
                if (Heading4Style is not null)
                {
                    block.Style = Heading4Style;
                }
                if (!DisabledTag)
                {
                    block.Tag = TagHeading4;
                }
                break;

            case 5:
                if (Heading5Style is not null)
                {
                    block.Style = Heading5Style;
                }
                if (!DisabledTag)
                {
                    block.Tag = TagHeading5;
                }
                break;

            case 6:
                if (Heading6Style is not null)
                {
                    block.Style = Heading6Style;
                }
                if (!DisabledTag)
                {
                    block.Tag = TagHeading6;
                }
                break;
        }

        return block;
    }
}
