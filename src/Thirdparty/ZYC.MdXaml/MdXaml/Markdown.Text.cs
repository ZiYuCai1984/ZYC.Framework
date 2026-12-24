using System.Text.RegularExpressions;
using System.Windows.Documents;

namespace ZYC.MdXaml;

public partial class Markdown
{
    private static readonly Regex _eoln = new("\\s+");
    private static readonly Regex _lbrk = new(@"\ {2,}\n");

    public static IEnumerable<Inline> DoText(string text)
    {
        var lines = _lbrk.Split(text);
        bool first = true;
        foreach (var line in lines)
        {
            if (first)
                first = false;
            else
                yield return new LineBreak();
            var t = _eoln.Replace(line, " ");
            foreach (var inline in EmojiInlines.Create(t))
                yield return inline;
        }
    }
}
