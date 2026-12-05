using System.Windows.Input;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Abstractions.TaskbarMenu;
using ZYC.Framework.Core.Commands;

namespace ZYC.Framework.TaskbarMenu.BuildIn;

[RegisterSingleInstance]
internal class ExitProcessTaskbarMenuItem : ITaskbarMenuItem
{
    public ExitProcessTaskbarMenuItem(ExitProcessCommand exitProcessCommand)
    {
        ExitProcessCommand = exitProcessCommand;

        Info = new MenuItemInfo
        {
            Title = "Exit",
            Priority = TaskbarMenuPriority.ExitProcess
        };
    }

    private ExitProcessCommand ExitProcessCommand { get; }

    public MenuItemInfo Info { get; }

    public ICommand Command => ExitProcessCommand;

    public ITaskbarMenuItem[] SubItems { get; } = [];
}
