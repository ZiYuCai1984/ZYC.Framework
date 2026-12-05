using System.Windows.Controls;
using ZYC.Framework.Abstractions.Tab;

namespace ZYC.Framework.Core.MenuItems;

/// <summary>
///     Base class for tab header context menu items.
///     A new instance is resolved every time a tab header context menu opens, and receives that tab through the
///     constructor.
/// </summary>
public abstract class TabItemHeaderContextMenuItemBase : MenuItem, ITabItemHeaderContextMenuItemView
{
    /// <summary>
    ///     Initializes the menu item for <paramref name="tabItemInstance" />, which also becomes the default
    ///     <see cref="MenuItem.CommandParameter" />.
    /// </summary>
    protected TabItemHeaderContextMenuItemBase(ITabItemInstance tabItemInstance)
    {
        TabItemInstance = tabItemInstance;

        SetResourceReference(StyleProperty, "MahApps.Styles.MenuItem");

        //!WARNING Assigned here instead of binding to TabItemInstance in XAML: a binding to a plain CLR property
        //of a non INotifyPropertyChanged source leaks through PropertyDescriptor, and these items are recreated
        //every time the menu opens.
        CommandParameter = tabItemInstance;
    }

    /// <summary>
    ///     Gets the tab whose header context menu hosts this item.
    /// </summary>
    public ITabItemInstance TabItemInstance { get; }

    /// <inheritdoc />
    public abstract int Order { get; }
}
