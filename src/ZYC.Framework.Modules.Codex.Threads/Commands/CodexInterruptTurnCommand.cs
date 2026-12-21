using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Codex.Threads.Conversation;

namespace ZYC.Framework.Modules.Codex.Threads.Commands;

/// <summary>
///     Interrupts the turn in progress of one thread page. Each page creates its own instance with its
///     <see cref="CodexThreadConversation" />, like <see cref="CodexSendTurnCommand" />.
/// </summary>
[Register]
internal class CodexInterruptTurnCommand : AsyncCommandBase, IDisposable
{
    public CodexInterruptTurnCommand(
        CodexThreadConversation codexThreadConversation,
        IToastManager toastManager,
        ILogger<CodexInterruptTurnCommand> logger)
    {
        CodexThreadConversation = codexThreadConversation;
        ToastManager = toastManager;
        Logger = logger;

        Subscription = CodexThreadConversation.ObserveProperty(nameof(CodexThreadConversation.IsTurnRunning))
            .Subscribe(_ => RaiseCanExecuteChanged());
    }

    private CodexThreadConversation CodexThreadConversation { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexInterruptTurnCommand> Logger { get; }

    private IDisposable Subscription { get; }

    public void Dispose()
    {
        Subscription.Dispose();
    }

    public override bool CanExecute(object? parameter)
    {
        return !IsExecuting && CodexThreadConversation.IsTurnRunning;
    }

    protected override async Task InternalExecuteAsync(object? parameter)
    {
        try
        {
            await CodexThreadConversation.InterruptAsync();
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }
}
