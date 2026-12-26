using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.QuickBar;

namespace ZYC.Framework.Commands;

[RegisterSingleInstance]
internal class ManageStarredItemsCommand : CommandBase
{
    public ManageStarredItemsCommand(
        ILogger<ManageStarredItemsCommand> logger,
        IDialogManager dialogManager,
        IToastManager toastManager)
    {
        Logger = logger;
        DialogManager = dialogManager;
        ToastManager = toastManager;
    }

    private ILogger<ManageStarredItemsCommand> Logger { get; }

    private IDialogManager DialogManager { get; }

    private IToastManager ToastManager { get; }

    protected override void InternalExecute(object? parameter)
    {
        try
        {
            DialogManager.Show<ManageStarredItemsDialog>();
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }
}
