namespace ZYC.Framework.Abstractions.TaskbarMenu;

/// <summary>
///     Provides the <see cref="MainMenu.MenuItemInfo.Priority" /> values of the built-in taskbar menu items,
///     so that extensions can position their items relative to them.
/// </summary>
public static class TaskbarMenuPriority
{
    /// <summary> Priority of the "Freeze" item. </summary>
    public static int FreezeWindow => 010;

    /// <summary> Priority of the "Unfreeze" item. </summary>
    public static int UnfreezeWindow => 020;

    /// <summary> Priority of the "Show Window" item. </summary>
    public static int ShowWindow => 030;

    /// <summary> Priority of the "Hide Window" item. </summary>
    public static int HideWindow => 040;

    /// <summary> Priority of the "Exit" item. </summary>
    public static int ExitProcess => 090;
}