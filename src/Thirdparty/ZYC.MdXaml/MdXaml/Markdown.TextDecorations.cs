using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

#pragma warning disable IDE0056
#pragma warning disable IDE0057

namespace ZYC.MdXaml;

public partial class Markdown
{
    private static readonly Regex _strictBold = new(@"([\W_]|^) (\*\*|__) (?=\S) ([^\r]*?\S[\*_]*) \2 ([\W_]|$)",
        RegexOptions.IgnorePatternWhitespace | RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex _strictItalic = new(@"([\W_]|^) (\*|_) (?=\S) ([^\r\*_]*?\S) \2 ([\W_]|$)",
        RegexOptions.IgnorePatternWhitespace | RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex _strikethrough = new(@"(~~) (?=\S) (.+?) (?<=\S) \1",
        RegexOptions.IgnorePatternWhitespace | RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex _underline = new(@"(__) (?=\S) (.+?) (?<=\S) \1",
        RegexOptions.IgnorePatternWhitespace | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex _color = new(@"%\{[ \t]*color[ \t]*:([^\}]+)\}", RegexOptions.Compiled);

    /// <summary>
    /// Turn Markdown *italics* and **bold** into HTML strong and em tags
    /// </summary>
    private IEnumerable<Inline> DoTextDecorations(string text, Func<string, IEnumerable<Inline>> defaultHandler)
    {
        var rtn = new List<Inline>();

        var buff = new StringBuilder();

        void HandleBefore()
        {
            if (buff.Length > 0)
            {
                rtn.AddRange(defaultHandler(buff.ToString()));
                buff.Clear();
            }
        }

        for (var i = 0; i < text.Length; ++i)
        {
            var ch = text[i];
            switch (ch)
            {
                default:
                    buff.Append(ch);
                    break;

                case '\\': // escape
                    if (++i < text.Length)
                    {
                        switch (text[i])
                        {
                            default:
                                buff.Append('\\').Append(text[i]);
                                break;

                            case '\\': // escape
                            case ':': // bold? or italic
                            case '*': // bold? or italic
                            case '~': // strikethrough?
                            case '_': // underline?
                            case '%': // color?
                                buff.Append(text[i]);
                                break;
                        }
                    }
                    else
                        buff.Append('\\');

                    break;

                case ':': // emoji?
                    {
                        var nxtI = text.IndexOf(':', i + 1);
                        if (nxtI != -1 && EmojiTable.TryGet(text.Substring(i + 1, nxtI - i - 1), out var emoji))
                        {
                            buff.Append(emoji);
                            i = nxtI;
                        }
                        else buff.Append(':');
                        break;
                    }

                case '*': // bold? or italic
                    {
                        var inline = ParseAsBoldOrItalic(text, ch, i, out int parseStart, out int parseEnd);

                        if (i < parseStart)
                        {
                            buff.Append(text, i, parseStart - i);
                        }

                        if (inline is not null)
                        {
                            HandleBefore();
                            rtn.Add(inline);
                        }

                        i = parseEnd - 1;
                        break;
                    }

                case '~': // strikethrough?
                    if (ParseParam.SupportStrikethrough)
                    {
                        var oldI = i;
                        var inline = ParseAsStrikethrough(text, ref i);
                        if (inline is null)
                        {
                            buff.Append(text, oldI, i - oldI + 1);
                        }
                        else
                        {
                            HandleBefore();
                            rtn.Add(inline);
                        }
                        break;
                    }
                    else goto default;

                case '_': // underline?
                    if (ParseParam.SupportTextileInline)
                    {
                        var oldI = i;
                        var inline = ParseAsUnderline(text, ref i);
                        if (inline is null)
                        {
                            buff.Append(text, oldI, i - oldI + 1);
                        }
                        else
                        {
                            HandleBefore();
                            rtn.Add(inline);
                        }
                        break;
                    }
                    else goto case '*';

                case '%': // color?
                    if (ParseParam.SupportTextileInline)
                    {
                        var oldI = i;
                        var inline = ParseAsColor(text, ref i);
                        if (inline is null)
                        {
                            buff.Append(text, oldI, i - oldI + 1);
                        }
                        else
                        {
                            HandleBefore();
                            rtn.Add(inline);
                        }
                        break;
                    }
                    else goto default;
            }
        }

        if (buff.Length > 0)
        {
            rtn.AddRange(defaultHandler(buff.ToString()));
        }

        return rtn;
    }

    private Inline? ParseAsUnderline(string text, ref int start)
    {
        var bgnCnt = CountRepeat(text, start, '_');

        int last = EscapedIndexOf(text, start + bgnCnt, '_');

        int endCnt = last >= 0 ? CountRepeat(text, last, '_') : -1;

        if (endCnt >= 2 && bgnCnt >= 2)
        {
            int cnt = 2;
            int bgn = start + cnt;
            int end = last;

            start = end + cnt - 1;
            var span = Create<Underline, Inline>(PrivateRunSpanGamut(text.Substring(bgn, end - bgn)));
            if (!DisabledTag)
            {
                span.Tag = TagUnderlineSpan;
            }
            return span;
        }
        else
        {
            start += bgnCnt - 1;
            return null;
        }
    }

    private Inline? ParseAsStrikethrough(string text, ref int start)
    {
        var bgnCnt = CountRepeat(text, start, '~');

        int last = EscapedIndexOf(text, start + bgnCnt, '~');

        int endCnt = last >= 0 ? CountRepeat(text, last, '~') : -1;

        if (endCnt >= 2 && bgnCnt >= 2)
        {
            int cnt = 2;
            int bgn = start + cnt;
            int end = last;

            start = end + cnt - 1;
            var span = Create<Span, Inline>(PrivateRunSpanGamut(text.Substring(bgn, end - bgn)));
            span.TextDecorations = TextDecorations.Strikethrough;

            if (!DisabledTag)
            {
                span.Tag = TagStrikethroughSpan;
            }
            return span;
        }
        else
        {
            start += bgnCnt - 1;
            return null;
        }
    }

    // measureOnly: only compute parseEnd; no inlines are built.
    private Inline? ParseAsBoldOrItalic(string text, char symbol, int start, out int parseStart, out int parseEnd, bool measureOnly = false)
    {
        bool isUnder = symbol == '_';
        int bgnCnt = CountRepeat(text, start, symbol);
        int bgnLft = bgnCnt;

        if (start > 0 && isUnder && !Char.IsWhiteSpace(text[start - 1]) && !IsAfterInlinePlaceholder(text, start))
        {
            parseStart = start + bgnCnt;
            parseEnd = parseStart;
            return null;
        }

        int bgn = start + bgnCnt;
        parseStart = start;

        if (bgn < text.Length && Char.IsWhiteSpace(text[bgn]))
        {
            parseStart += bgnLft;
            parseEnd = bgn;
            return null;
        }

        var content = new List<Inline>();
        for (int i = bgn; i < text.Length;)
        {
            char c = text[i];

            if (c == '\\')
            {
                i += 2;
                continue;

            }
            else if (c == symbol)
            {
                int endCnt = CountRepeat(text, i, symbol);

                if (Char.IsWhiteSpace(text[i - 1]))
                {
                    // Only the end of the nested span is needed; building it here would consume its placeholders.
                    ParseAsBoldOrItalic(text, symbol, i, out int _, out int subEnd, measureOnly: true);
                    i = subEnd;
                    continue;
                }

                if (isUnder)
                {
                    int check = i + endCnt;
                    if (check < text.Length && !Char.IsWhiteSpace(text[check]) && !IsInlinePlaceholderAt(text, check))
                    {
                        ++i;
                        continue;
                    }
                }

                if (!measureOnly)
                {
                    content.AddRange(PrivateRunSpanGamut(text.Substring(bgn, i - bgn)));

                    var inline = Create(Math.Min(bgnLft, endCnt), content);
                    content.Clear();
                    content.Add(inline);
                }

                if (bgnLft > endCnt)
                {
                    bgnLft -= endCnt;
                    i += endCnt;
                    bgn = i;
                    continue;
                }
                else if (bgnLft == endCnt)
                {
                    parseEnd = i + endCnt;
                    return content.FirstOrDefault();
                }
                else
                {
                    parseEnd = i + bgnLft;
                    return content.FirstOrDefault();
                }
            }
            else ++i;
        }

        parseStart += bgnLft;
        parseEnd = bgn;
        return content.FirstOrDefault();


        Inline Create(int symbolCnt, IEnumerable<Inline> inlines)
        {
            if (symbolCnt == 1)
            {
                var italic = Create<Italic, Inline>(inlines);
                if (!DisabledTag)
                {
                    italic.Tag = TagItalicSpan;
                }
                return italic;
            }
            else if (symbolCnt == 2)
            {
                var bold = Create<Bold, Inline>(inlines);
                if (!DisabledTag)
                {
                    bold.Tag = TagBoldSpan;
                }
                return bold;
            }
            else
            {
                var span = Create<Italic, Inline>(inlines);
                var bold = new Bold(span);
                if (!DisabledTag)
                {
                    span.Tag = TagItalicSpan;
                    bold.Tag = TagBoldSpan;
                }
                return bold;
            }
        }
    }

    private Inline? ParseAsColor(string text, ref int start)
    {
        var mch = _color.Match(text, start);

        if (mch.Success && start == mch.Index)
        {
            int bgnIdx = start + mch.Value.Length;
            int endIdx = EscapedIndexOf(text, bgnIdx, '%');

            Span span;
            if (endIdx == -1)
            {
                endIdx = text.Length - 1;
                span = Create<Span, Inline>(
                    PrivateRunSpanGamut(text.Substring(bgnIdx)));
            }
            else
            {
                span = Create<Span, Inline>(
                    PrivateRunSpanGamut(text.Substring(bgnIdx, endIdx - bgnIdx)));
            }

            var colorLbl = mch.Groups[1].Value.Trim();

            try
            {
                var color = colorLbl.StartsWith("#") ?
                    (SolidColorBrush)new BrushConverter().ConvertFrom(colorLbl) :
                    (SolidColorBrush)new BrushConverter().ConvertFromString(colorLbl);

                span.Foreground = color;
            }
            catch { }

            start = endIdx;
            return span;
        }
        else return null;
    }


    private static int EscapedIndexOf(string text, int start, char target)
    {
        for (var i = start; i < text.Length; ++i)
        {
            var ch = text[i];
            if (ch == '\\') ++i;
            else if (ch == target) return i;
        }
        return -1;
    }
    private static int CountRepeat(string text, int start, char target)
    {
        var count = 0;

        for (var i = start; i < text.Length; ++i)
        {
            if (text[i] == target) ++count;
            else break;
        }

        return count;
    }


    private Inline ItalicEvaluator(Match match)
    {
        var content = match.Groups[3].Value;
        var span = Create<Italic, Inline>(PrivateRunSpanGamut(content));
        if (!DisabledTag)
        {
            span.Tag = TagItalicSpan;
        }
        return span;
    }

    private Inline BoldEvaluator(Match match)
    {
        var content = match.Groups[3].Value;
        var span = Create<Bold, Inline>(PrivateRunSpanGamut(content));
        if (!DisabledTag)
        {
            span.Tag = TagBoldSpan;
        }
        return span;
    }

    private Inline StrikethroughEvaluator(Match match)
    {
        var content = match.Groups[2].Value;

        var span = Create<Span, Inline>(PrivateRunSpanGamut(content));
        span.TextDecorations = TextDecorations.Strikethrough;
        if (!DisabledTag)
        {
            span.Tag = TagStrikethroughSpan;
        }
        return span;
    }

    private Inline UnderlineEvaluator(Match match)
    {
        var content = match.Groups[2].Value;
        var span = Create<Underline, Inline>(PrivateRunSpanGamut(content));
        if (!DisabledTag)
        {
            span.Tag = TagUnderlineSpan;
        }
        return span;
    }
}
