using System.Text;
using System.Windows.Documents;

namespace ZYC.MdXaml;

/// <summary>
///     Inlines produced by parsers (code spans, links, HTML, ...) are replaced by placeholders before text
///     decorations run, so that **bold**, *italic*, ~~strikethrough~~ and the like can span them.
/// </summary>
public partial class Markdown
{
    // U+FDD0 is a noncharacter reserved for internal use; the private-use char after it carries the index.
    private const char InlinePlaceholderMarker = '\uFDD0';
    private const char InlinePlaceholderFirstIndex = '\uE000';
    private const int MaxInlinePlaceholders = '\uF8FF' - '\uE000' + 1;

    private List<Inline[]> InlinePlaceholders { get; } = new();

    private void RunSpanWithDecorations(string text, List<Inline> outto)
    {
        var mark = InlinePlaceholders.Count;
        var template = new StringBuilder();

        void Flush()
        {
            if (template.Length > 0)
            {
                outto.AddRange(DoTextDecorations(template.ToString(), ResolveInlinePlaceholders));
                template.Clear();
            }

            InlinePlaceholders.RemoveRange(mark, InlinePlaceholders.Count - mark);
        }

        try
        {
            RunSpanRest(text, 0, text.Length, ParseParam.Inlines, 0,
                parsed =>
                {
                    if (InlinePlaceholders.Count == MaxInlinePlaceholders)
                    {
                        Flush();
                    }

                    if (InlinePlaceholders.Count == MaxInlinePlaceholders)
                    {
                        // Enclosing calls hold every slot; decorations cannot span this inline.
                        outto.AddRange(parsed);
                        return;
                    }

                    template
                        .Append(InlinePlaceholderMarker)
                        .Append((char)(InlinePlaceholderFirstIndex + InlinePlaceholders.Count));
                    InlinePlaceholders.Add(parsed.ToArray());
                },
                rest => template.Append(rest));

            Flush();
        }
        finally
        {
            InlinePlaceholders.RemoveRange(mark, InlinePlaceholders.Count - mark);
        }
    }

    private IEnumerable<Inline> ResolveInlinePlaceholders(string text)
    {
        var rtn = new List<Inline>();
        var start = 0;

        for (var i = text.IndexOf(InlinePlaceholderMarker); i >= 0; i = text.IndexOf(InlinePlaceholderMarker, i + 1))
        {
            var index = i + 1 < text.Length ? text[i + 1] - InlinePlaceholderFirstIndex : -1;
            if (index < 0 || index >= InlinePlaceholders.Count)
            {
                continue;
            }

            if (i > start)
            {
                rtn.AddRange(DoText(text.Substring(start, i - start)));
            }

            // An inline can have only one parent; a second resolution must not reuse it.
            rtn.AddRange(InlinePlaceholders[index]);
            InlinePlaceholders[index] = Array.Empty<Inline>();

            start = i + 2;
        }

        if (start < text.Length)
        {
            rtn.AddRange(DoText(text.Substring(start)));
        }

        return rtn;
    }

    private bool ContainsInlinePlaceholder(string text)
    {
        return InlinePlaceholders.Count > 0 && text.IndexOf(InlinePlaceholderMarker) >= 0;
    }

    // Placeholders stand where a separate text fragment used to start or end, so '_' treats them as a word boundary.
    private static bool IsAfterInlinePlaceholder(string text, int index)
    {
        return index >= 2 && text[index - 2] == InlinePlaceholderMarker;
    }

    private static bool IsInlinePlaceholderAt(string text, int index)
    {
        return index < text.Length && text[index] == InlinePlaceholderMarker;
    }
}
