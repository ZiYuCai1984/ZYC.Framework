using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using ICSharpCode.AvalonEdit;

namespace ZYC.MdXaml;

/// <summary>
///     Hosts a fenced code block under a header with its language and a copy button.
/// </summary>
public partial class CodeBlockView
{
    private static readonly TimeSpan CopiedDuration = TimeSpan.FromSeconds(2);

    public CodeBlockView(string? language, string code, TextEditor editor)
    {
        InitializeComponent();

        Code = code;
        LanguageTextBlock.Text = language;

        // The frame owns borders and spacing; local values override the document style's editor setters.
        editor.BorderThickness = new Thickness(0);
        editor.Margin = new Thickness(0);
        editor.Padding = new Thickness(12, 0, 12, 10);
        editor.FontFamily = new FontFamily("Consolas");
        EditorHost.Child = editor;

        // AvalonEdit calls Focus() for every mouse button. Keep the document stationary
        // while the text area takes focus so the text stays under the pointer.
        var textArea = editor.TextArea;
        var isHandlingMouseDown = false;
        textArea.PreviewMouseDown += (_, _) => isHandlingMouseDown = true;
        textArea.AddHandler(Mouse.MouseDownEvent, new MouseButtonEventHandler((_, e) =>
        {
            isHandlingMouseDown = false;

            // The surrounding FlowDocument also takes focus on any unhandled mouse down.
            e.Handled = true;
        }), handledEventsToo: true);
        textArea.RequestBringIntoView += (_, e) =>
        {
            if (isHandlingMouseDown && textArea.IsKeyboardFocused &&
                e.TargetObject == textArea && e.TargetRect.IsEmpty)
            {
                e.Handled = true;
            }
        };

        // The header shares the editor's surface so the block reads as one piece.
        HeaderGrid.SetBinding(Panel.BackgroundProperty, new Binding(nameof(Control.Background)) { Source = editor });

        CopiedTimer = new DispatcherTimer { Interval = CopiedDuration };
        CopiedTimer.Tick += (_, _) => SetCopied(false);
    }

    private string Code { get; }

    private DispatcherTimer CopiedTimer { get; }

    private void OnContentGridSizeChanged(object sender, SizeChangedEventArgs e)
    {
        // Border does not clip its child; keep the editor's square background inside the rounded frame.
        var radius = Math.Max(0, FrameBorder.CornerRadius.TopLeft - FrameBorder.BorderThickness.Left);
        ContentGrid.Clip = new RectangleGeometry(new Rect(e.NewSize), radius, radius);
    }

    private void OnCopyClick(object sender, RoutedEventArgs e)
    {
        Clipboard.SetText(Code);
        SetCopied(true);
    }

    private void SetCopied(bool isCopied)
    {
        CopiedTimer.Stop();
        if (isCopied)
        {
            CopiedTimer.Start();
        }

        CopyIcon.Visibility = isCopied ? Visibility.Collapsed : Visibility.Visible;
        CopiedIcon.Visibility = isCopied ? Visibility.Visible : Visibility.Collapsed;
    }
}
