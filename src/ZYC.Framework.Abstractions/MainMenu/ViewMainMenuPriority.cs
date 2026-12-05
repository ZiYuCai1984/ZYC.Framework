namespace ZYC.Framework.Abstractions.MainMenu;

/// <summary>
///     Provides the <see cref="MenuItemInfo.Priority" /> values of the built-in items of the "View" main menu,
///     so that extensions can position their items relative to them.
/// </summary>
public static class ViewMainMenuPriority
{
    /// <summary> Priority of the "Left-Right Layout" item. </summary>
    public static int LeftRightLayout => 010;

    /// <summary> Priority of the "Top-Bottom Layout" item. </summary>
    public static int TopBottomLayout => 020;

    /// <summary> Priority of the "Matrix Layout" item. </summary>
    public static int MatrixLayout => 030;

    /// <summary> Priority of the "Save To Custom Layout" item. </summary>
    public static int SaveCustomLayout => 040;

    /// <summary> Priority of the "Manage Custom Layouts" item. </summary>
    public static int ManageCustomLayouts => 050;

    /// <summary> Priority of the "Apply Layout" item. </summary>
    public static int ApplyCustomLayout => 060;

    /// <summary> Priority of the "Reset Layout" item. </summary>
    public static int ResetLayout => 070;
}