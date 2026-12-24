using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.UI;

/// <summary>
///     The JSON-RPC lines of every connection to codex app-server. Each request is shown with its reply, matched by
///     connection, id and direction, because server requests number their ids apart from client requests.
/// </summary>
[Register]
internal partial class CodexRpcLogView
{
    public CodexRpcLogView(CodexRpcLog codexRpcLog, ICodexSession codexSession)
    {
        CodexRpcLog = codexRpcLog;
        CodexSession = codexSession;

        ExchangesViewSource.Source = Exchanges;
        ExchangesViewSource.Filter += OnFilter;
        // thread/start names its thread only in the response.
        ExchangesViewSource.IsLiveFilteringRequested = true;
        ExchangesViewSource.LiveFilteringProperties.Add(nameof(CodexRpcExchange.ThreadId));

        this.SubscribeFilterChanged(
                () => (SelectedThreadOption, MethodFilter, ShowDeltas),
                ExchangesView.Refresh,
                nameof(SelectedThreadOption),
                nameof(MethodFilter),
                nameof(ShowDeltas))
            .DisposeWith(CompositeDisposable);
    }

    private CodexRpcLog CodexRpcLog { get; }

    private ICodexSession CodexSession { get; }

    private CollectionViewSource ExchangesViewSource { get; } = new();

    private ObservableCollection<CodexRpcExchange> Exchanges { get; } = new();

    // Requests waiting for their reply, by connection, the request's direction and id.
    private Dictionary<(int Connection, CodexRpcDirection Direction, string Id), CodexRpcExchange>
        PendingRequests { get; } = new();

    private Dictionary<string, CodexRpcThreadOption> ThreadOptionsById { get; } = new();

    private List<CodexRpcMessage> PausedMessages { get; } = new();

    // Starts true so the view opens at the latest line.
    private bool IsFollowingEnd { get; set; } = true;

    public ICollectionView ExchangesView => ExchangesViewSource.View;

    public ObservableCollection<CodexRpcThreadOption> ThreadOptions { get; } =
        [CodexRpcThreadOption.All, CodexRpcThreadOption.Session];

    public CodexRpcThreadOption SelectedThreadOption
    {
        get;
        set
        {
            // The combo box clears its selection when its items are replaced.
            value ??= CodexRpcThreadOption.All;
            if (field == value)
            {
                return;
            }

            field = value;
            OnPropertyChanged();
        }
    } = CodexRpcThreadOption.All;

    public string? MethodFilter
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            OnPropertyChanged();
        }
    }

    public bool ShowDeltas
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            OnPropertyChanged();
        }
    }

    /// <summary>Holds new lines back while set, so that the list stays still; recording goes on.</summary>
    public bool IsPaused
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            OnPropertyChanged();

            if (!value)
            {
                AddMessages(PausedMessages);
                PausedMessages.Clear();
            }
        }
    }

    public CodexRpcExchange? SelectedExchange
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            OnPropertyChanged();
        }
    }

    /// <summary>Filters the log to one thread, adding it to the filter when no line names it yet.</summary>
    public void ShowThread(string threadId)
    {
        SelectedThreadOption = GetThreadOption(threadId);
    }

    protected override void InternalOnLoaded()
    {
        base.InternalOnLoaded();

        CodexRpcLog.Observe()
            .Buffer(TimeSpan.FromMilliseconds(100))
            .Where(messages => messages.Count > 0)
            .ObserveOnUI()
            .Subscribe(OnMessages)
            .DisposeWith(CompositeDisposable);
    }

    private void OnMessages(IList<CodexRpcMessage> messages)
    {
        if (!IsPaused)
        {
            AddMessages(messages);
            return;
        }

        PausedMessages.AddRange(messages);
        if (PausedMessages.Count > CodexRpcLog.Capacity)
        {
            PausedMessages.RemoveRange(0, PausedMessages.Count - CodexRpcLog.Capacity);
        }
    }

    private void AddMessages(IEnumerable<CodexRpcMessage> messages)
    {
        foreach (var message in messages)
        {
            if (message is { Kind: CodexRpcMessageKind.Response or CodexRpcMessageKind.Error, Id: { } id }
                && PendingRequests.Remove((message.Connection, Reverse(message.Direction), id), out var request))
            {
                request.SetReply(message);
                AddThreadOption(request.ThreadId);
                continue;
            }

            var exchange = new CodexRpcExchange(message);
            if (message is { Kind: CodexRpcMessageKind.Request, Id: { } requestId })
            {
                PendingRequests[(message.Connection, message.Direction, requestId)] = exchange;
            }

            Exchanges.Add(exchange);
            AddThreadOption(exchange.ThreadId);
        }

        while (Exchanges.Count > CodexRpcLog.Capacity)
        {
            var removed = Exchanges[0];
            Exchanges.RemoveAt(0);
            if (removed is { Reply: null, Message: { Kind: CodexRpcMessageKind.Request, Id: { } removedId } })
            {
                PendingRequests.Remove((removed.Message.Connection, removed.Message.Direction, removedId));
            }
        }
    }

    private void AddThreadOption(string? threadId)
    {
        if (threadId != null)
        {
            GetThreadOption(threadId);
        }
    }

    private CodexRpcThreadOption GetThreadOption(string threadId)
    {
        if (!ThreadOptionsById.TryGetValue(threadId, out var option))
        {
            // Titles are known only once the thread list has been read.
            option = new CodexRpcThreadOption(CodexSession.FindThread(threadId)?.Title ?? threadId, threadId);
            ThreadOptionsById.Add(threadId, option);
            ThreadOptions.Add(option);
        }

        return option;
    }

    private static CodexRpcDirection Reverse(CodexRpcDirection direction)
    {
        return direction == CodexRpcDirection.Sent ? CodexRpcDirection.Received : CodexRpcDirection.Sent;
    }

    private void OnFilter(object sender, FilterEventArgs e)
    {
        var exchange = (CodexRpcExchange)e.Item;
        var methodFilter = MethodFilter?.Trim();
        e.Accepted = SelectedThreadOption.Matches(exchange.ThreadId)
                     && (ShowDeltas || !exchange.IsDelta)
                     && (string.IsNullOrEmpty(methodFilter)
                         || exchange.Method?.Contains(methodFilter, StringComparison.OrdinalIgnoreCase) == true);
    }

    /// <summary>Keeps the latest line in view while the user is at the end of the list.</summary>
    private void OnExchangesScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (e.OriginalSource is not ScrollViewer viewer || viewer.TemplatedParent != ExchangesList)
        {
            return;
        }

        var isAtEnd = viewer.VerticalOffset >= viewer.ScrollableHeight - 1;
        if (e.VerticalChange < 0 || isAtEnd)
        {
            IsFollowingEnd = isAtEnd;
        }
        else if (IsFollowingEnd)
        {
            viewer.ScrollToBottom();
        }
    }

    private void OnClearClick(object sender, RoutedEventArgs e)
    {
        CodexRpcLog.Clear();
        Exchanges.Clear();
        PendingRequests.Clear();
        PausedMessages.Clear();
    }

    private void OnCopyClick(object sender, RoutedEventArgs e)
    {
        if (SelectedExchange is { } exchange)
        {
            ClipboardTools.SetText(exchange.Lines);
        }
    }
}
