using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.AvalonEdit;
using ZYC.MdXaml.Menus;

#pragma warning disable IDE0056
#pragma warning disable IDE0057

namespace ZYC.MdXaml;

public partial class Markdown
{
    private static readonly Regex _codeBlockFirst = new(@"
                    ^          # Character before opening
                    [ ]{0,3}
                    (`{3,})          # $1 = Opening run of `
                    ([^\n`]*)        # $2 = The code lang
                    \n
                    ((.|\n)+?)       # $3 = The code block
                    \n[ ]*
                    \1
                    (?!`)[\n]+", RegexOptions.IgnorePatternWhitespace | RegexOptions.Multiline | RegexOptions.Compiled);

    private static readonly Regex _indentCodeBlock = new(@"
                    (?:\A|^[ ]*\n)
                    (
                    [ ]{4}.+
                    (\n([ ]{4}.+|[ ]*))*
                    \n?
                    )
                    ", RegexOptions.IgnorePatternWhitespace | RegexOptions.Multiline | RegexOptions.Compiled);

    private Block CodeBlocksWithLangEvaluator(Match match)
        => CodeBlocksEvaluator(ParseCodeLanguage(match.Groups[2].Value), match.Groups[3].Value);

    // The info string may carry attributes after the language, e.g. "cs title=x".
    private static string ParseCodeLanguage(string info)
    {
        var trimmed = info.Trim();
        var end = trimmed.IndexOfAny(new[] { ' ', '\t' });
        return end < 0 ? trimmed : trimmed.Substring(0, end);
    }

    private Block CodeBlocksWithoutLangEvaluator(Match match)
    {
        var detentTxt = String.Join("\n", match.Groups[1].Value.Split('\n').Select(line => TextUtil.DetentLineBestEffort(line, 4)));
        return CodeBlocksEvaluator(null, _newlinesLeadingTrailing.Replace(detentTxt, ""));
    }

    internal Block CodeBlocksEvaluator(string? lang, string code)
    {
        var txtEdit = new TextEditor();
        string? languageName = null;

        if (!String.IsNullOrEmpty(lang))
        {
            var highlight = ParseParam.HighlightManager.Get(lang);
            txtEdit.SetCurrentValue(TextEditor.SyntaxHighlightingProperty, highlight);
            txtEdit.Tag = lang;
            languageName = highlight?.Name ?? lang;
        }

        txtEdit.Text = code;
        txtEdit.HorizontalAlignment = HorizontalAlignment.Stretch;
        txtEdit.IsReadOnly = true;
        txtEdit.FocusVisualStyle = null;
        txtEdit.PreviewMouseWheel += (s, e) =>
        {
            if (e.Handled) return;

            e.Handled = true;

            var isShiftDown = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
            if (isShiftDown)
            {
                // horizontal scroll
                var offset = txtEdit.HorizontalOffset;
                offset -= e.Delta;
                txtEdit.ScrollToHorizontalOffset(offset);
            }
            else
            {
                // event bubbles
                var eventArg = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
                {
                    RoutedEvent = UIElement.MouseWheelEvent,
                    Source = s,
                };

                var parentObj = ((Control)s).Parent;
                if (parentObj is UIElement uielm)
                {
                    uielm.RaiseEvent(eventArg);
                }
                else if (parentObj is ContentElement celem)
                {
                    celem.RaiseEvent(eventArg);
                }
            }
        };


        var result = new BlockUIContainer(new CodeBlockView(languageName, code, txtEdit));
        if (!DisabledContextMenu)
        {
            CommandsForTextEditor.Setup(txtEdit);
        }
        if (CodeBlockStyle is not null)
        {
            result.Style = CodeBlockStyle;
        }
        if (!DisabledTag)
        {
            result.Tag = TagCodeBlock;
        }

        return result;
    }
}
