using System.IO;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Commands;

namespace ZYC.Framework.Modules.FileExplorer.Features.Commands;

[RegisterSingleInstance]
internal class OpenInFileExplorerCommand : CommandBase<ITabItemInstance>
{
    public OpenInFileExplorerCommand(
        IToastManager toastManager,
        ILogger<OpenInFileExplorerCommand> logger)
    {
        ToastManager = toastManager;
        Logger = logger;
    }

    private IToastManager ToastManager { get; }

    private ILogger<OpenInFileExplorerCommand> Logger { get; }

    protected override bool InternalCanExecute(ITabItemInstance parameter)
    {
        var uri = GetTargetUri(parameter);
        return uri.IsAbsoluteUri && uri.IsFile && Path.IsPathFullyQualified(uri.LocalPath);
    }

    protected override void InternalExecute(ITabItemInstance parameter)
    {
        try
        {
            var path = GetTargetUri(parameter).LocalPath;
            if (File.GetAttributes(path).HasFlag(FileAttributes.Directory))
            {
                ExplorerTools.OpenFolder(path);
            }
            else
            {
                ExplorerTools.SelectFile(path);
            }
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private static Uri GetTargetUri(ITabItemInstance tabItemInstance)
    {
        return tabItemInstance is IFileBackedTabItemInstance fileTab
            ? fileTab.DocumentUri
            : tabItemInstance.Uri;
    }
}
