using System.IO;
using System.Reactive.Linq;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Abstractions.Event;

namespace ZYC.Framework.Modules.Codex.Commands;

/// <summary>
///     Starts a thread from the draft in <see cref="CodexHomePageState" />, sends its prompt and opens the thread.
/// </summary>
[RegisterSingleInstance]
internal class CodexStartThreadCommand : AsyncCommandBase
{
    public CodexStartThreadCommand(
        CodexSession codexSession,
        CodexHomePageState codexHomePageState,
        ITabManager tabManager,
        IEventAggregator eventAggregator,
        IToastManager toastManager,
        ILogger<CodexStartThreadCommand> logger)
    {
        CodexSession = codexSession;
        CodexHomePageState = codexHomePageState;
        TabManager = tabManager;
        EventAggregator = eventAggregator;
        ToastManager = toastManager;
        Logger = logger;

        CodexHomePageState.ObserveProperty(nameof(CodexHomePageState.WorkingDirectory))
            .Merge(CodexHomePageState.ObserveProperty(nameof(CodexHomePageState.Prompt)))
            .Subscribe(_ => RaiseCanExecuteChanged());
    }

    private CodexSession CodexSession { get; }

    private CodexHomePageState CodexHomePageState { get; }

    private ITabManager TabManager { get; }

    private IEventAggregator EventAggregator { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexStartThreadCommand> Logger { get; }

    public override bool CanExecute(object? parameter)
    {
        return !IsExecuting
               && CodexHomePageState.WorkingDirectory != null
               && !string.IsNullOrWhiteSpace(CodexHomePageState.Prompt);
    }

    protected override async Task InternalExecuteAsync(object? parameter)
    {
        try
        {
            var response = await CodexSession.StartThreadAsync(CodexHomePageState.WorkingDirectory!);
            var threadId = response.Thread.Id;
            await CodexSession.SendAsync(threadId, CodexHomePageState.Prompt.Trim(),
                CodexHomePageState.Model, CodexHomePageState.ReasoningEffort);

            CodexHomePageState.Prompt = "";
            EventAggregator.Publish(new CodexThreadStartedEvent(threadId));
            await TabManager.NavigateAsync(CodexThreadsModuleConstants.CreateThreadUri(threadId));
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
