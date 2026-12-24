using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads.Commands;

/// <summary>
///     Opens the Codex RPC log filtered to the thread whose id is the parameter.
/// </summary>
[RegisterSingleInstance]
internal class CodexOpenRpcLogCommand : AsyncCommandBase<string>
{
    public CodexOpenRpcLogCommand(
        ITabManager tabManager,
        IToastManager toastManager,
        ILogger<CodexOpenRpcLogCommand> logger)
    {
        TabManager = tabManager;
        ToastManager = toastManager;
        Logger = logger;
    }

    private ITabManager TabManager { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexOpenRpcLogCommand> Logger { get; }

    protected override async Task InternalExecuteAsync(string parameter)
    {
        try
        {
            await TabManager.NavigateAsync(CodexModuleConstants.CreateRpcLogUri(parameter));
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }
}
