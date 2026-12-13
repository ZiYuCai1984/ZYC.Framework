using System.Windows;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Modules.FileExplorer.Features.Abstractions;
using ZYC.Framework.Modules.FileExplorer.Features.Commands;

namespace ZYC.Framework.Modules.FileExplorer.Features;

[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class OpenInFileExplorerTabItemHeaderContextMenuItem
{
    public OpenInFileExplorerTabItemHeaderContextMenuItem(
        ITabItemInstance tabItemInstance,
        OpenInFileExplorerCommand command) : base(tabItemInstance)
    {
        InitializeComponent();

        Command = command;
        Visibility = command.CanExecute(tabItemInstance) ? Visibility.Visible : Visibility.Collapsed;
    }

    public override int Order { get; } = FileExplorerTabItemHeaderContextMenuItemOrder.OpenInFileExplorer;
}
