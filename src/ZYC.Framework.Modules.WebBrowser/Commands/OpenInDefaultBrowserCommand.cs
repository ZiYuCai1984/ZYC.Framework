using System.Diagnostics;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Commands;

namespace ZYC.Framework.Modules.WebBrowser.Commands;

[RegisterSingleInstance]
internal class OpenInDefaultBrowserCommand : CommandBase<ITabItemInstance>
{
    public OpenInDefaultBrowserCommand(
        IToastManager toastManager,
        ILogger<OpenInDefaultBrowserCommand> logger)
    {
        ToastManager = toastManager;
        Logger = logger;
    }

    private IToastManager ToastManager { get; }

    private ILogger<OpenInDefaultBrowserCommand> Logger { get; }

    protected override bool InternalCanExecute(ITabItemInstance parameter)
    {
        //!WARNING Only http/https: the shell hands any other scheme (file, custom protocols) to whatever
        //application is registered for it, which is not necessarily the browser.
        var uri = parameter.Uri;
        return uri.IsAbsoluteUri && uri.Scheme is "http" or "https";
    }

    protected override void InternalExecute(ITabItemInstance parameter)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo(parameter.Uri.AbsoluteUri)
            {
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }
}
