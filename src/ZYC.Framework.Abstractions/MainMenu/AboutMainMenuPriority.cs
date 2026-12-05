namespace ZYC.Framework.Abstractions.MainMenu;

/// <summary>
///     Provides the <see cref="MenuItemInfo.Priority" /> values of the built-in items of the "About" main menu,
///     so that extensions can position their items relative to them.
///     Items are grouped by <see cref="AboutMainMenuAnchors" /> first; the priority orders items within a group.
/// </summary>
public static class AboutMainMenuPriority
{
    /// <summary> Priority of the "Switch Version" item in the <see cref="AboutMainMenuAnchors.Update" /> group. </summary>
    public static int SwitchVersion => 010;

    /// <summary> Priority of the "Update" item in the <see cref="AboutMainMenuAnchors.Update" /> group. </summary>
    public static int Update => 020;

    /// <summary> Priority of the "Online Documentation" item in the <see cref="AboutMainMenuAnchors.About" /> group. </summary>
    public static int OnlineDocumentation => 030;

    /// <summary> Priority of the "API Reference" item in the <see cref="AboutMainMenuAnchors.About" /> group. </summary>
    public static int ApiReference => 040;

    /// <summary> Priority of the "About" item in the <see cref="AboutMainMenuAnchors.About" /> group. </summary>
    public static int About => 050;
}