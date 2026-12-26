using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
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
    private bool _isTurnRunning;

    private string? _model;

    private string _prompt = "";

    private string? _reasoningEffort;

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

    /// <summary>The approvals the thread waits for, oldest first; each is removed once it is settled.</summary>
    public ObservableCollection<CodexApprovalItem> Approvals { get; } = [];

    public string? WorkingDirectory { get; private set; }

    /// <summary>The thread's title from the read and later renames; null until the thread has been read or renamed.</summary>
    public string? Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    /// <summary>The message being composed for the next turn.</summary>
    public string Prompt
    {
        get => _prompt;
        set => SetProperty(ref _prompt, value);
    }

    /// <summary>
    ///     The model sent with the next turn: the thread's model from the read and thread/settings/updated until the
    ///     user picks another, or null when unknown, which keeps the thread's model.
    /// </summary>
    public string? Model
    {
        get => _model;
        set => SetProperty(ref _model, value);
    }

    /// <summary>The reasoning effort sent with the next turn, kept like <see cref="Model" />.</summary>
    public string? ReasoningEffort
    {
        get => _reasoningEffort;
        set => SetProperty(ref _reasoningEffort, value);
    }

    /// <summary>A turn of this thread is in progress on the server.</summary>
    public bool IsTurnRunning
    {
        get => _isTurnRunning;
        private set => SetProperty(ref _isTurnRunning, value);
    }

    private ICodexSession CodexSession { get; }

    private IEventAggregator EventAggregator { get; }

    private CompositeDisposable Subscriptions { get; } = new();

    private Dictionary<(string TurnId, string ItemId), CodexThreadItem> ItemsById { get; } = new();

    // A thread runs one turn at a time. Its completion may omit both the start time and the items.
    private (string Id, long? StartedAt)? ActiveTurn { get; set; }

    // Notifications received while the history is being read; null once they apply directly.
    private List<CodexNotification>? PendingNotifications { get; set; }

    // The title falls back to the preview when a rename clears the name.
    private string? Preview { get; set; }

    // Set by LoadAsync.
    private string? ThreadId { get; set; }

    // Whether the thread was resumed on the current connection, which it needs before it accepts turns.
    private bool IsResumed { get; set; }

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
        ThreadId = threadId;
        var pending = new List<CodexNotification>();
        PendingNotifications = pending;
        Subscriptions.Add(CodexSession.ObserveThread(threadId).ObserveOnUI().Subscribe(OnNotification));
        Subscriptions.Add(CodexSession.ObserveApprovals()
            .Where(request => request.ThreadId == threadId)
            .ObserveOnUI()
            .Subscribe(OnApprovalRequested));
        Subscriptions.Add(EventAggregator.Subscribe<CodexSessionDisconnectedEvent>(OnSessionDisconnected, true));

        try
        {
            var response = await CodexSession.ReadThreadAsync(threadId, cancellationToken);
            // Set before the pending notifications apply, so a rename received during the read wins.
            Preview = response.Thread.Preview;
            var summary = CodexThreadSummary.FromThread(response.Thread);
            WorkingDirectory = summary.WorkingDirectory;
            Title = summary.Title;
            Model = response.Thread.Model.IsSpecified ? response.Thread.Model.Value : null;
            ReasoningEffort = response.Thread.ReasoningEffort.IsSpecified
                ? response.Thread.ReasoningEffort.Value
                : null;
            // Turns read back can be left in progress by a process that ended; only a loaded thread runs one.
            IsTurnRunning = response.Thread.Status is ActiveThreadStatus;
            foreach (var turn in response.Thread.Turns)
            {
                ShowTurn(turn);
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

    /// <summary>
    ///     Sends <see cref="Prompt" /> as a new turn with <see cref="Model" /> and <see cref="ReasoningEffort" />,
    ///     resuming the thread first when the current connection has not loaded it, and clears the prompt once the
    ///     server accepts the turn.
    /// </summary>
    public async Task SendAsync()
    {
        var threadId = ThreadId ?? throw new InvalidOperationException("The conversation is not loaded.");
        if (!IsResumed)
        {
            await CodexSession.ResumeThreadAsync(threadId);
            IsResumed = true;
        }

        await CodexSession.SendAsync(threadId, Prompt.Trim(), Model, ReasoningEffort);
        Prompt = "";
    }

    /// <summary>Interrupts the thread's turn in progress; does nothing when this connection runs none.</summary>
    public Task InterruptAsync()
    {
        var threadId = ThreadId ?? throw new InvalidOperationException("The conversation is not loaded.");
        return CodexSession.InterruptAsync(threadId);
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

    private async void OnApprovalRequested(CodexApprovalRequest request)
    {
        var item = new CodexApprovalItem(request);
        Approvals.Add(item);
        // Unlike the decision itself, WhenAny does not throw when the request expires.
        await Task.WhenAny(request.Decision);
        Approvals.Remove(item);
    }

    private void OnSessionDisconnected(CodexSessionDisconnectedEvent e)
    {
        // The turn in progress ends with the connection; its items will not complete.
        EndStreaming();
        ActiveTurn = null;
        IsTurnRunning = false;
        IsResumed = false;
    }

    private void Apply(CodexNotification notification)
    {
        switch (notification.Message)
        {
            case ItemStartedNotification2 started:
                // An item already shown from history restarts empty here; the deltas that follow rebuild it.
                if (Show(started.Params.TurnId, started.Params.Item, started.Params.StartedAtMs) is { } startedItem)
                {
                    startedItem.IsStreaming = true;
                }

                break;

            case ItemCompletedNotification2 completed:
                // The completed item carries the full content and replaces whatever the deltas built.
                if (Show(completed.Params.TurnId, completed.Params.Item) is { } completedItem)
                {
                    completedItem.IsStreaming = false;
                }

                break;

            case ItemAgentMessageDeltaNotification delta:
                if (FindStreaming(delta.Params.TurnId, delta.Params.ItemId) is CodexAgentMessageItem message)
                {
                    message.Append(delta.Params.Delta);
                }

                break;

            case ItemCommandExecutionOutputDeltaNotification outputDelta:
                if (FindStreaming(outputDelta.Params.TurnId, outputDelta.Params.ItemId) is CodexCommandItem command)
                {
                    command.AppendOutput(outputDelta.Params.Delta);
                }

                break;

            case TurnStartedNotification2 turnStarted:
                IsTurnRunning = true;
                ShowTurn(turnStarted.Params.Turn);
                break;

            case TurnCompletedNotification2 turnCompleted:
                IsTurnRunning = false;
                EndStreaming();
                ShowTurn(turnCompleted.Params.Turn);
                ActiveTurn = null;
                break;

            case ThreadStatusChangedNotification2 statusChanged:
                IsTurnRunning = statusChanged.Params.Status is ActiveThreadStatus;
                break;

            case ThreadSettingsUpdatedNotification2 settingsUpdated:
            {
                var settings = settingsUpdated.Params.ThreadSettings;
                Model = settings.Model;
                ReasoningEffort = settings.Effort.IsSpecified ? settings.Effort.Value : null;
                break;
            }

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

    private CodexThreadItem? Show(string turnId, ThreadItem item, long? startedAtMs = null)
    {
        switch (item)
        {
            case UserMessageThreadItem user:
            {
                var entry = GetOrAdd(turnId, user.Id, id => new CodexUserMessageItem(id));
                entry.Update(user);
                return entry;
            }

            case AgentMessageThreadItem agent:
            {
                var entry = GetOrAdd(turnId, agent.Id, id => new CodexAgentMessageItem(id));
                entry.Update(agent, startedAtMs);
                return entry;
            }

            case CommandExecutionThreadItem command:
            {
                var entry = GetOrAdd(turnId, command.Id, id => new CodexCommandItem(id));
                entry.Update(command);
                return entry;
            }

            case FileChangeThreadItem fileChange:
            {
                var entry = GetOrAdd(turnId, fileChange.Id, id => new CodexFileChangeItem(id));
                entry.Update(fileChange);
                return entry;
            }

            //TODO-zyc Reasoning, plans, web searches, MCP and other tool calls are not shown yet.
            default:
                return null;
        }
    }

    private void ShowTurn(Turn turn)
    {
        foreach (var item in turn.Items)
        {
            Show(turn.Id, item);
        }

        var startedAt = turn.StartedAt.IsSpecified ? turn.StartedAt.Value : null;
        if (turn.Status == TurnStatus.InProgress)
        {
            ActiveTurn = (turn.Id, startedAt);
            return;
        }

        if (ActiveTurn is { } active && active.Id == turn.Id)
        {
            startedAt ??= active.StartedAt;
        }

        var durationMs = turn.DurationMs.IsSpecified ? turn.DurationMs.Value : null;
        CollapseActivity(turn.Id, startedAt, durationMs);
        if (turn.Status is TurnStatus.Failed or TurnStatus.Interrupted)
        {
            GetOrAdd(turn.Id, turn.Id, id => new CodexTurnResultItem(id)).Update(turn);
        }
    }

    private void CollapseActivity(string turnId, long? startedAt, long? durationMs)
    {
        // Only visit this turn's entries. A queued completion can already be reflected in the history.
        var first = Items.Count;
        while (first > 0 && ItemsById.ContainsKey((turnId, Items[first - 1].Id)))
        {
            first--;
        }

        var items = Items.Skip(first).ToArray();
        var grouped = CodexTurnActivityItem.Group(items, startedAt, durationMs);
        foreach (var item in grouped)
        {
            if (item is CodexTurnActivityItem activity)
            {
                Items[first] = activity;
                for (var i = activity.Items.Length - 1; i > 0; i--)
                {
                    Items.RemoveAt(first + i);
                }
            }

            first++;
        }
    }

    private CodexThreadItem? FindStreaming(string turnId, string itemId)
    {
        return ItemsById.TryGetValue((turnId, itemId), out var item) && item.IsStreaming ? item : null;
    }

    private void EndStreaming()
    {
        foreach (var item in ItemsById.Values)
        {
            item.IsStreaming = false;
        }
    }

    private T GetOrAdd<T>(string turnId, string id, Func<string, T> create)
        where T : CodexThreadItem
    {
        if (ItemsById.TryGetValue((turnId, id), out var existing) && existing is T typed)
        {
            return typed;
        }

        var item = create(id);
        ItemsById[(turnId, id)] = item;
        Items.Add(item);
        return item;
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
