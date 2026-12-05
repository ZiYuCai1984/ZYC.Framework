namespace ZYC.Framework.Abstractions.Tab;

/// <summary>
///     Represents a menu item view shown in the context menu of a tab header.
///     Implementations are resolved every time a tab header context menu opens; a constructor parameter of type
///     <see cref="ITabItemInstance" /> receives the tab whose header was clicked.
/// </summary>
public interface ITabItemHeaderContextMenuItemView
{
    /// <summary>
    ///     Gets the sort order of the item within the menu; lower values appear first.
    ///     See <see cref="TabItemHeaderContextMenuItemOrder" /> for the built-in items.
    /// </summary>
    int Order => 0;
}
