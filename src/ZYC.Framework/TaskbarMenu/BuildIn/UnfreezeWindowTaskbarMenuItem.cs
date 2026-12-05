using System.Windows.Input;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Abstractions.TaskbarMenu;
using ZYC.Framework.Commands;

namespace ZYC.Framework.TaskbarMenu.BuildIn;

[RegisterSingleInstance]
internal class UnfreezeWindowTaskbarMenuItem : ITaskbarMenuItem
{
    public UnfreezeWindowTaskbarMenuItem(UnfreezeWindowCommand unFreezeWindowCommand)
    {
        UnfreezeWindowCommand = unFreezeWindowCommand;

        Info = new MenuItemInfo
        {
            Title = "Unfreeze",
            Priority = TaskbarMenuPriority.UnfreezeWindow
        };
    }

    private UnfreezeWindowCommand UnfreezeWindowCommand { get; }

    public MenuItemInfo Info { get; }

    public ICommand Command => UnfreezeWindowCommand;

    public ITaskbarMenuItem[] SubItems { get; } = [];
}
