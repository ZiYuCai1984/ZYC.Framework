using ZYC.Framework.Abstractions.Tab;

namespace ZYC.Framework.Modules.WebBrowser.Abstractions;

/// <summary>
///     Provides the <see cref="ITabItemHeaderContextMenuItemView.Order" /> values of the tab header context menu
///     items contributed by the web browser module.
/// </summary>
public static class WebBrowserTabItemHeaderContextMenuItemOrder
{
    /// <summary> Order of the "Open In Default Browser" item. </summary>
    public static int OpenInDefaultBrowser => TabItemHeaderContextMenuItemOrder.MoveWorkspace + 20;
}
