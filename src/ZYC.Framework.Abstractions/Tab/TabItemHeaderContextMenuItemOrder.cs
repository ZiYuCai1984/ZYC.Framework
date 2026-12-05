namespace ZYC.Framework.Abstractions.Tab;

/// <summary>
///     Provides the <see cref="ITabItemHeaderContextMenuItemView.Order" /> values of the built-in
///     tab header context menu items, so that extensions can position their items relative to them.
/// </summary>
public static class TabItemHeaderContextMenuItemOrder
{
    /// <summary> Order of the "Reload" item. </summary>
    public static int Reload => 010;

    /// <summary> Order of the "Close" item. </summary>
    public static int Close => 020;

    /// <summary> Order of the "Close Other Tabs" item. </summary>
    public static int CloseOther => 030;

    /// <summary> Order of the "Lock" item. </summary>
    public static int Lock => 040;

    /// <summary> Order of the "Unlock" item. </summary>
    public static int Unlock => 050;

    /// <summary> Order of the "Move To" (workspace) item. </summary>
    public static int MoveWorkspace => 100;
}
