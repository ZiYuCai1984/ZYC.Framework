using System.Windows.Controls;
using System.Windows.Input;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Abstractions.Workspace;

namespace ZYC.Framework.Workspace.BuildIn;

[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class MoveWorkspaceTabItemHeaderContextMenuItem
{
    public MoveWorkspaceTabItemHeaderContextMenuItem(
        ITabItemInstance tabItemInstance,
        IParallelWorkspaceManager parallelWorkspaceManager,
        IMoveWorkspaceTabItemHeaderContextMenuItemManager moveWorkspaceTabItemHeaderContextMenuItemManager)
        : base(tabItemInstance)
    {
        ParallelWorkspaceManager = parallelWorkspaceManager;

        InitializeComponent();

        //!WARNING Assigned here instead of bound in XAML, see TabItemHeaderContextMenuItemBase.
        var subItems = moveWorkspaceTabItemHeaderContextMenuItemManager.GetSubItems(tabItemInstance);
        ItemsSource = subItems;
        IsEnabled = subItems.Length > 0;
    }

    private IParallelWorkspaceManager ParallelWorkspaceManager { get; }

    public override int Order => TabItemHeaderContextMenuItemOrder.MoveWorkspace;

    private void OnMenuItemMouseEnter(object sender, MouseEventArgs e)
    {
        var menuItem = (MenuItem)sender;

        var node = (MoveWorkspaceTabItemHeaderContextMenuSubItem)menuItem.DataContext;
        ParallelWorkspaceManager.SetHighlight(node.Workspace, true);
    }

    private void OnMenuItemMouseLeave(object sender, MouseEventArgs e)
    {
        var menuItem = (MenuItem)sender;

        var node = (MoveWorkspaceTabItemHeaderContextMenuSubItem)menuItem.DataContext;
        ParallelWorkspaceManager.SetHighlight(node.Workspace, false);
    }
}
