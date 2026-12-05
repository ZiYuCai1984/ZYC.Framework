using Autofac;
using ZYC.Framework.Abstractions.Tab;

namespace ZYC.Framework.Tab;

internal static class TabItemHeaderContextMenuItemsResolver
{
    public static ITabItemHeaderContextMenuItemView[] Resolve(
        ILifetimeScope lifetimeScope,
        ITabItemInstance tabItemInstance)
    {
        //!WARNING Autofac passes the parameter to every element of the collection.
        var items = lifetimeScope.Resolve<ITabItemHeaderContextMenuItemView[]>(
            TypedParameter.From(tabItemInstance));

        return items.OrderBy(t => t.Order).ToArray();
    }
}
