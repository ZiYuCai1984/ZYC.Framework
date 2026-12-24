using System.IO;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Codex.Threads.Conversation;

namespace ZYC.Framework.Modules.Codex.Threads.Commands;

/// <summary>
///     Sends the prompt of one thread page as a new turn. Each page creates its own instance with its
///     <see cref="CodexThreadConversation" />, so execution and CanExecute belong to that thread.
/// </summary>
[Register]
internal class CodexSendTurnCommand : AsyncCommandBase, IDisposable
{
    public CodexSendTurnCommand(
        CodexThreadConversation codexThreadConversation,
        IToastManager toastManager,
        ILogger<CodexSendTurnCommand> logger)
    {
        CodexThreadConversation = codexThreadConversation;
        ToastManager = toastManager;
        Logger = logger;

        Subscription = CodexThreadConversation.ObserveProperties(
                nameof(CodexThreadConversation.Prompt),
                nameof(CodexThreadConversation.IsTurnRunning))
            .Subscribe(_ => RaiseCanExecuteChanged());
    }

    private CodexThreadConversation CodexThreadConversation { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexSendTurnCommand> Logger { get; }

    private IDisposable Subscription { get; }

    public void Dispose()
    {
        Subscription.Dispose();
    }

    public override bool CanExecute(object? parameter)
    {
        return !IsExecuting
               && !CodexThreadConversation.IsTurnRunning
               && !string.IsNullOrWhiteSpace(CodexThreadConversation.Prompt);
    }

    protected override async Task InternalExecuteAsync(object? parameter)
    {
        try
        {
            await CodexThreadConversation.SendAsync();
        }
        catch (OperationCanceledException)
        {
        }
        catch (FileNotFoundException ex) when (ex.FileName == "codex.exe")
        {
            ToastManager.PromptMessage(ToastMessage.Warn(ex.Message, false));
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }
}
