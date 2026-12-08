using ZYC.Framework.Abstractions.Tab;

namespace ZYC.Framework.Modules.FileExplorer.Features.Abstractions;

#pragma warning disable CS1591

public static class FileExplorerTabItemHeaderContextMenuItemOrder

{
    public static int OpenInFileExplorer => TabItemHeaderContextMenuItemOrder.MoveWorkspace + 10;
}