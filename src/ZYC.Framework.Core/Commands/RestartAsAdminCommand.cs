using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.State;

namespace ZYC.Framework.Core.Commands;

[RegisterSingleInstance]
public class RestartAsAdminCommand : RestartCommand
{
    public RestartAsAdminCommand(
        IAppContext appContext,
        IEventAggregator eventAggregator,
        IAppLogger<RestartCommand> logger,
        DesktopWindowState desktopWindowState,
        IDataFileManager dataFileManager,
        IToastManager toastManager) : base(
        appContext,
        eventAggregator,
        logger,
        desktopWindowState,
        dataFileManager,
        toastManager)
    {
    }

    protected override bool IsAdministrator => true;
}