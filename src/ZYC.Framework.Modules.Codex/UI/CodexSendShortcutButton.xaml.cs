using System.Windows;
using System.Windows.Controls;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.UI;

/// <summary>Chooses the send shortcut. Shared by the home and thread views.</summary>
[RegisterAs(typeof(ICodexSendShortcutButton), typeof(CodexSendShortcutButton))]
internal partial class CodexSendShortcutButton : ICodexSendShortcutButton
{
    public CodexSendShortcutButton(CodexHomePageState codexHomePageState)
    {
        CodexHomePageState = codexHomePageState;

        InitializeComponent();
    }

    private CodexHomePageState CodexHomePageState { get; }

    private void OnClick(object sender, RoutedEventArgs e)
    {
        SendMenu.PlacementTarget = (Button)sender;
        SendMenu.IsOpen = true;
    }

    private void OnSendShortcutClick(object sender, RoutedEventArgs e)
    {
        if (sender is MenuItem { Tag: CodexSendShortcut shortcut })
        {
            CodexHomePageState.SendShortcut = shortcut;
        }
    }
}
