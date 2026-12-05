using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;

namespace ZYC.Framework.Tab.BuildIn;

[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class CloseOtherTabItemHeaderContextMenuItem
{
    public CloseOtherTabItemHeaderContextMenuItem(ITabItemInstance tabItemInstance)
        : base(tabItemInstance)
    {
        InitializeComponent();
    }

    public override int Order => TabItemHeaderContextMenuItemOrder.CloseOther;
}