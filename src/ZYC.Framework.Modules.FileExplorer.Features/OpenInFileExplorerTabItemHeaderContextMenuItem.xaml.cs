using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Modules.FileExplorer.Features.Abstractions;

namespace ZYC.Framework.Modules.FileExplorer.Features;

//[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class OpenInFileExplorerTabItemHeaderContextMenuItem
{
    public OpenInFileExplorerTabItemHeaderContextMenuItem(ITabItemInstance tabItemInstance) : base(tabItemInstance)
    {
        InitializeComponent();
    }

    //TODO-zyc OpenInExplorerTabItemHeaderContextMenuItem

    public override int Order { get; } = FileExplorerTabItemHeaderContextMenuItemOrder.OpenInFileExplorer;
}