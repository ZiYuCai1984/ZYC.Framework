using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive.Disposables;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Abstractions.Event;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads.Conversation;

/// <summary>
///     The conversation of one thread page: its saved turns, then its live notifications. History and notifications
///     share <see cref="Show" />, which updates entries by id, so a thread looks the same whether it was read back or
///     watched live. Use on the UI thread only.
/// </summary>
[Register]
internal class CodexThreadConversation : IDisposable, INotifyPropertyChanged
{
    private string? _title;

    public CodexThreadConversation(
        ICodexSession codexSession,
        IEventAggregator eventAggregator)
    {
        CodexSession = codexSession;
        EventAggregator = eventAggregator;
    }

    /// <summary>The entries in display order; the view binds to it directly.</summary>
    public ObservableCollection<CodexThreadItem> Items { get; } = [];

    /// <summary>The thread's title from the read and later renames; null until the thread has been read or renamed.</summary>
    public string? Title
    {
        get => _title;
        private set
        {
            if (_title == value)
            {
                return;
            }

            _title = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
        }
    }

    private ICodexSession CodexSession { get; }

    private IEventAggregator EventAggregator { get; }

    private CompositeDisposable Subscriptions { get; } = new();

    private Dictionary<string, CodexThreadItem> ItemsById { get; } = new();

    // Notifications received while the history is being read; null once they apply directly.
    private List<CodexNotification>? PendingNotifications { get; set; }

    // The title falls back to the preview when a rename clears the name.
    private string? Preview { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Dispose()
    {
        Subscriptions.Dispose();
    }

    /// <summary>
    ///     Shows the thread's saved turns, then follows it live. Subscribes before reading, so nothing sent between
    ///     the read and the subscription is lost. Reading does not load the thread into the connection. Call once.
    /// </summary>
    public async Task LoadAsync(string threadId, CancellationToken cancellationToken)
    {
        var pending = new List<CodexNotification>();
        PendingNotifications = pending;
        Subscriptions.Add(CodexSession.ObserveThread(threadId).ObserveOnUI().Subscribe(OnNotification));
        Subscriptions.Add(EventAggregator.Subscribe<CodexSessionDisconnectedEvent>(OnSessionDisconnected, true));

        try
        {
            var response = await CodexSession.ReadThreadAsync(threadId, cancellationToken);
            // Set before the pending notifications apply, so a rename received during the read wins.
            Preview = response.Thread.Preview;
            Title = CodexThreadSummary.FromThread(response.Thread).Title;
            foreach (var turn in response.Thread.Turns)
            {
                foreach (var item in turn.Items)
                {
                    Show(item);
                }

                ShowTurnResult(turn);
            }
        }
        finally
        {
            // Applied even when the read failed, so the live part of the thread still shows.
            PendingNotifications = null;
            foreach (var notification in pending)
            {
                Apply(notification);
            }
        }
    }

    private void OnNotification(CodexNotification notification)
    {
        if (PendingNotifications != null)
        {
            PendingNotifications.Add(notification);
            return;
        }

        Apply(notification);
    }

    private void OnSessionDisconnected(CodexSessionDisconnectedEvent e)
    {
        // The turn in progress ends with the connection; its items will not complete.
        EndStreaming();
    }

    private void Apply(CodexNotification notification)
    {
        switch (notification.Message)
        {
            case ItemStartedNotification2 started:
                // An item already shown from history restarts empty here; the deltas that follow rebuild it.
                if (Show(started.Params.Item) is { } startedItem)
                {
                    startedItem.IsStreaming = true;
                }

                break;

            case ItemCompletedNotification2 completed:
                // The completed item carries the full content and replaces whatever the deltas built.
                if (Show(completed.Params.Item) is { } completedItem)
                {
                    completedItem.IsStreaming = false;
                }

                break;

            case ItemAgentMessageDeltaNotification delta:
                if (FindStreaming(delta.Params.ItemId) is CodexAgentMessageItem message)
                {
                    message.Append(delta.Params.Delta);
                }

                break;

            case ItemCommandExecutionOutputDeltaNotification outputDelta:
                if (FindStreaming(outputDelta.Params.ItemId) is CodexCommandItem command)
                {
                    command.AppendOutput(outputDelta.Params.Delta);
                }

                break;

            case TurnCompletedNotification2 turnCompleted:
                EndStreaming();
                ShowTurnResult(turnCompleted.Params.Turn);
                break;

            case ThreadNameUpdatedNotification2 renamed:
            {
                var name = renamed.Params.ThreadName;
                Title = CodexThreadSummary.GetTitle(renamed.Params.ThreadId, name.IsSpecified ? name.Value : null,
                    Preview);
                break;
            }

            //TODO-zyc Reasoning, plan and diff deltas and token usage are not shown yet.
        }
    }

    private CodexThreadItem? Show(ThreadItem item)
    {
        switch (item)
        {
            case UserMessageThreadItem user:
            {
                var entry = GetOrAdd(user.Id, id => new CodexUserMessageItem(id));
                entry.Update(user);
                return entry;
            }

            case AgentMessageThreadItem agent:
            {
                var entry = GetOrAdd(agent.Id, id => new CodexAgentMessageItem(id));
                entry.Update(agent);
                return entry;
            }

            case CommandExecutionThreadItem command:
            {
                var entry = GetOrAdd(command.Id, id => new CodexCommandItem(id));
                entry.Update(command);
                return entry;
            }

            case FileChangeThreadItem fileChange:
            {
                var entry = GetOrAdd(fileChange.Id, id => new CodexFileChangeItem(id));
                entry.Update(fileChange);
                return entry;
            }

            //TODO-zyc Reasoning, plans, web searches, MCP and other tool calls are not shown yet.
            default:
                return null;
        }
    }

    private void ShowTurnResult(Turn turn)
    {
        if (turn.Status is TurnStatus.Failed or TurnStatus.Interrupted)
        {
            GetOrAdd(turn.Id, id => new CodexTurnResultItem(id)).Update(turn);
        }
    }

    private CodexThreadItem? FindStreaming(string itemId)
    {
        return ItemsById.TryGetValue(itemId, out var item) && item.IsStreaming ? item : null;
    }

    private void EndStreaming()
    {
        foreach (var item in ItemsById.Values)
        {
            item.IsStreaming = false;
        }
    }

    private T GetOrAdd<T>(string id, Func<string, T> create)
        where T : CodexThreadItem
    {
        if (ItemsById.TryGetValue(id, out var existing) && existing is T typed)
        {
            return typed;
        }

        var item = create(id);
        ItemsById[id] = item;
        Items.Add(item);
        return item;
    }
}
