using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;
using Emoji.Wpf;

namespace ZYC.MdXaml;

/// <summary>
///     Splits plain text into runs and color emoji elements.
/// </summary>
internal static class EmojiInlines
{
    public static IEnumerable<Inline> Create(string text)
    {
        // Avoid touching EmojiData (which loads the emoji font on first use) for text that cannot contain an emoji.
        if (!MayContainEmoji(text))
        {
            yield return new Run(text);
            yield break;
        }

        var index = 0;
        foreach (Match match in EmojiData.MatchOne.Matches(text))
        {
            if (!IsEmojiPresentation(match.Value))
            {
                continue;
            }

            if (match.Index > index)
            {
                yield return new Run(text.Substring(index, match.Index - index));
            }

            yield return CreateEmoji(match.Value);
            index = match.Index + match.Length;
        }

        if (index == 0)
        {
            yield return new Run(text);
        }
        else if (index < text.Length)
        {
            yield return new Run(text.Substring(index));
        }
    }

    private static Inline CreateEmoji(string emoji)
    {
        var textBlock = new Emoji.Wpf.TextBlock
        {
            Text = emoji,
            VerticalAlignment = VerticalAlignment.Center
        };

        return new InlineUIContainer(textBlock) { BaselineAlignment = BaselineAlignment.TextBottom };
    }

    private static bool MayContainEmoji(string text)
    {
        foreach (var c in text)
        {
            if (char.IsSurrogate(c) || c == '\uFE0F' || c == '\u20E3' || (c >= '\u231A' && c <= '\u2B55'))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     Matches the default presentation rules: symbols such as ©, ™, ✔, ▶ or ⚠ stay text unless followed by VS16.
    /// </summary>
    private static bool IsEmojiPresentation(string emoji)
    {
        foreach (var c in emoji)
        {
            if (char.IsSurrogate(c) || c == '\uFE0F' || c == '\u20E3')
            {
                return true;
            }
        }

        return emoji.Length == 1 && IsBmpEmojiPresentation(emoji[0]);
    }

    /// <summary>
    ///     BMP code points with Emoji_Presentation=Yes (Unicode emoji-data.txt).
    /// </summary>
    private static bool IsBmpEmojiPresentation(char c)
    {
        return c switch
        {
            >= '\u231A' and <= '\u231B' => true,
            >= '\u23E9' and <= '\u23EC' => true,
            '\u23F0' or '\u23F3' => true,
            >= '\u25FD' and <= '\u25FE' => true,
            >= '\u2614' and <= '\u2615' => true,
            >= '\u2648' and <= '\u2653' => true,
            '\u267F' or '\u2693' or '\u26A1' => true,
            >= '\u26AA' and <= '\u26AB' => true,
            >= '\u26BD' and <= '\u26BE' => true,
            >= '\u26C4' and <= '\u26C5' => true,
            '\u26CE' or '\u26D4' or '\u26EA' => true,
            >= '\u26F2' and <= '\u26F3' => true,
            '\u26F5' or '\u26FA' or '\u26FD' or '\u2705' => true,
            >= '\u270A' and <= '\u270B' => true,
            '\u2728' or '\u274C' or '\u274E' => true,
            >= '\u2753' and <= '\u2755' => true,
            '\u2757' => true,
            >= '\u2795' and <= '\u2797' => true,
            '\u27B0' or '\u27BF' => true,
            >= '\u2B1B' and <= '\u2B1C' => true,
            '\u2B50' or '\u2B55' => true,
            _ => false
        };
    }
}
