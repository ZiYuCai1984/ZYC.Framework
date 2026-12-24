using System.Windows;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Core;

namespace ZYC.Framework.Modules.Codex.Threads.UI;

/// <summary>
///     The status bar entry for threads that wait for an approval, with a popup that leads to their pages.
/// </summary>
[RegisterSingleInstance]
internal partial class CodexApprovalStatusBarItemView
{
    public CodexApprovalStatusBarItemView(CodexApprovalManager codexApprovalManager)
    {
        CodexApprovalManager = codexApprovalManager;

        InitializeComponent();
        DataContext = CodexApprovalManager;

        this.OnFirstLoaded(OnCodexApprovalStatusBarItemViewFirstLoaded);
    }

    private CodexApprovalManager CodexApprovalManager { get; }

    private void OnCodexApprovalStatusBarItemViewFirstLoaded()
    {
        if (Window.GetWindow(this) is { } window)
        {
            window.LocationChanged += OnWindowLayoutChanged;
            window.SizeChanged += OnWindowLayoutChanged;
        }
    }

    private void OnWindowLayoutChanged(object? sender, EventArgs e)
    {
        if (!ApprovalPopup.IsOpen)
        {
            return;
        }

        // A popup does not follow its target when the window moves; changing the offset makes it re-anchor.
        var offset = ApprovalPopup.HorizontalOffset;
        ApprovalPopup.HorizontalOffset = offset + 1;
        ApprovalPopup.HorizontalOffset = offset;
    }

    private void OnToggleButtonClick(object sender, RoutedEventArgs e)
    {
        CodexApprovalManager.IsPopupOpen = !CodexApprovalManager.IsPopupOpen;
    }

    private void OnCloseButtonClick(object sender, RoutedEventArgs e)
    {
        CodexApprovalManager.IsPopupOpen = false;
    }
}
