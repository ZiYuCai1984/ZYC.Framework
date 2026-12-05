using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;

namespace ZYC.Framework.Tab.BuildIn;

[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class UnlockTabItemHeaderContextMenuItem
{
    public UnlockTabItemHeaderContextMenuItem(ITabItemInstance tabItemInstance)
        : base(tabItemInstance)
    {
        InitializeComponent();
    }

    public override int Order => TabItemHeaderContextMenuItemOrder.Unlock;
}