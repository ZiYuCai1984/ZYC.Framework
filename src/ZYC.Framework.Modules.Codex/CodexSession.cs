using System.Collections.Concurrent;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Abstractions.Event;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex;


/// <summary>
///     The codex app-server session. Connects on first use and reconnects on the next call after a disconnect.
///     Requests only start work: thread content arrives through <see cref="Notifications" />, and turn/started or the
///     first deltas can arrive before <see cref="SendAsync" /> returns.
///     codex persists threads, but only threads started or resumed on the current connection accept turns; after
///     <see cref="CodexSessionDisconnectedEvent" /> they must be resumed again.
///     <see cref="Notifications" /> and <see cref="ObserveApprovals" /> span reconnects, so subscribe once.
/// </summary>
[RegisterSingleInstanceAs(typeof(CodexSession), typeof(ICodexSession))]
internal class CodexSession : ICodexSession
{
    private volatile CodexRpcClient? _rpcClient;

    public CodexSession(
        IEventAggregator eventAggregator,
        CodexConfig codexConfig,
        CodexRpcLog codexRpcLog,
        ILogger<CodexSession> logger)
    {
        EventAggregator = eventAggregator;
        CodexConfig = codexConfig;
        CodexRpcLog = codexRpcLog;
        Logger = logger;
    }

    private IEventAggregator EventAggregator { get; }

    private CodexConfig CodexConfig { get; }

    private CodexRpcLog CodexRpcLog { get; }

    private ILogger<CodexSession> Logger { get; }

    private SemaphoreSlim ConnectionLock { get; } = new(1, 1);

    private CancellationTokenSource Shutdown { get; } = new();

    private IReadOnlyDictionary<string, CodexThreadSummary> Threads { get; set; } =
        new Dictionary<string, CodexThreadSummary>();

    // Thread id -> id of the turn in progress, kept from turn/started and turn/completed.
    private ConcurrentDictionary<string, string> ActiveTurns { get; } = new();

    // Item id -> file change in progress. Approval requests only name the item, so its changes are kept from item/started.
    private ConcurrentDictionary<string, ItemStartedNotification> ActiveFileChanges { get; } = new();

    private Subject<CodexNotification> NotificationSubject { get; } = new();

    // Also locks PendingApprovals, so a new subscriber gets every pending approval exactly once.
    private Subject<CodexApprovalRequest> ApprovalSubject { get; } = new();

    private List<CodexApprovalRequest> PendingApprovals { get; } = [];

    /// <summary>All server notifications, pushed on the read loop. UI subscribers must observe on the UI thread.</summary>
    public IObservable<CodexNotification> Notifications => NotificationSubject;

    public IObservable<CodexNotification> ObserveThread(string threadId)
    {
        return Notifications.Where(notification => notification.ThreadId == threadId);
    }

    public IObservable<CodexApprovalRequest> ObserveApprovals()
    {
        return Observable.Create<CodexApprovalRequest>(observer =>
        {
            lock (ApprovalSubject)
            {
                foreach (var approval in PendingApprovals)
                {
                    observer.OnNext(approval);
                }

                return ApprovalSubject.Subscribe(observer);
            }
        });
    }

    public CodexThreadSummary? FindThread(string threadId)
    {
        return Threads.GetValueOrDefault(threadId);
    }

    public async IAsyncEnumerable<CodexThreadSummary[]> ListThreadsAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, Shutdown.Token);
        var rpcClient = await GetRpcClientAsync(lifetime.Token).ConfigureAwait(false);
        var threads = new Dictionary<string, CodexThreadSummary>();
        var cursors = new HashSet<string>();
        var parameters = new ThreadListParams
        {
            Limit = 100,
            SortKey = ThreadSortKey.UpdatedAt,
            ModelProviders = new List<string>(),
            Archived = false
        };

        while (true)
        {
            var page = await rpcClient.RequestAsync<ThreadListResponse>(
                new ThreadListRequest { Params = parameters }, lifetime.Token).ConfigureAwait(false);
            foreach (var thread in page.Data)
            {
                threads.TryAdd(thread.Id, CodexThreadSummary.FromThread(thread));
            }

            lifetime.Token.ThrowIfCancellationRequested();
            var cursor = page.NextCursor.IsSpecified ? page.NextCursor.Value : null;
            if (string.IsNullOrEmpty(cursor) || !cursors.Add(cursor))
            {
                Threads = threads;
                yield return threads.Values.ToArray();
                yield break;
            }

            // Show recent threads immediately, then replace the snapshot once when history is complete.
            if (cursors.Count == 1)
            {
                // FindThread reads Threads from other threads while later pages keep filling this dictionary.
                Threads = new Dictionary<string, CodexThreadSummary>(threads);
                yield return threads.Values.ToArray();
            }

            parameters.Cursor = cursor;
        }
    }

    /// <summary>Lists the visible models across all pages. The result depends on the connection's account and provider.</summary>
    public async Task<Model[]> ListModelsAsync(CancellationToken cancellationToken = default)
    {
        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, Shutdown.Token);
        var rpcClient = await GetRpcClientAsync(lifetime.Token).ConfigureAwait(false);
        var models = new List<Model>();
        var parameters = new ModelListParams();
        while (true)
        {
            var page = await rpcClient.RequestAsync<ModelListResponse>(
                new ModelListRequest { Params = parameters }, lifetime.Token).ConfigureAwait(false);
            models.AddRange(page.Data);

            var cursor = page.NextCursor.GetValueOrDefault();
            if (string.IsNullOrEmpty(cursor))
            {
                return models.ToArray();
            }

            parameters = new ModelListParams { Cursor = cursor };
        }
    }

    public Task<ThreadStartResponse> StartThreadAsync(string cwd, CancellationToken cancellationToken = default)
    {
        return RequestAsync<ThreadStartResponse>(new ThreadStartRequest
        {
            Params = new ThreadStartParams
            {
                Cwd = cwd,
                Sandbox = CodexConfig.Sandbox,
                ApprovalPolicy = CodexConfig.ApprovalPolicy
            }
        }, cancellationToken);
    }

    /// <summary>Reads a thread with all its turns without loading it; call <see cref="ResumeThreadAsync" /> before sending.</summary>
    public Task<ThreadReadResponse> ReadThreadAsync(string threadId, CancellationToken cancellationToken = default)
    {
        return RequestAsync<ThreadReadResponse>(new ThreadReadRequest
        {
            Params = new ThreadReadParams { ThreadId = threadId, IncludeTurns = true }
        }, cancellationToken);
    }

    /// <summary>
    ///     Loads a saved thread into the current connection so it accepts turns; also valid when already loaded.
    ///     Turns are excluded by default because the view usually shows them already.
    /// </summary>
    public Task<ThreadResumeResponse> ResumeThreadAsync(
        string threadId,
        bool excludeTurns = true,
        CancellationToken cancellationToken = default)
    {
        return RequestAsync<ThreadResumeResponse>(new ThreadResumeRequest
        {
            Params = new ThreadResumeParams
            {
                ThreadId = threadId,
                ExcludeTurns = excludeTurns,
                Sandbox = CodexConfig.Sandbox,
                ApprovalPolicy = CodexConfig.ApprovalPolicy
            }
        }, cancellationToken);
    }

    /// <summary>Renames a thread; the server then sends thread/name/updated.</summary>
    public Task SetThreadNameAsync(string threadId, string name, CancellationToken cancellationToken = default)
    {
        return RequestAsync<ThreadSetNameResponse>(new ThreadNameSetRequest
        {
            Params = new ThreadSetNameParams { ThreadId = threadId, Name = name }
        }, cancellationToken);
    }

    /// <summary>Archives a thread; the server then sends thread/archived.</summary>
    public Task ArchiveThreadAsync(string threadId, CancellationToken cancellationToken = default)
    {
        return RequestAsync<ThreadArchiveResponse>(new ThreadArchiveRequest
        {
            Params = new ThreadArchiveParams { ThreadId = threadId }
        }, cancellationToken);
    }

    /// <summary>
    ///     Starts a turn. Returning only means the server accepted it; content arrives through notifications.
    ///     A non-null <paramref name="model" /> or <paramref name="effort" /> applies to this and later turns.
    /// </summary>
    public Task<TurnStartResponse> SendAsync(
        string threadId,
        string text,
        string? model = null,
        string? effort = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = new TurnStartParams
        {
            ThreadId = threadId,
            Input = new List<UserInput> { new TextUserInput { Text = text } }
        };

        // An unassigned Optional is omitted; assigning null would send an explicit null.
        if (model != null)
        {
            parameters.Model = model;
        }

        if (effort != null)
        {
            parameters.Effort = effort;
        }

        return RequestAsync<TurnStartResponse>(new TurnStartRequest { Params = parameters }, cancellationToken);
    }

    /// <summary>Interrupts the thread's turn in progress; does nothing when there is none.</summary>
    public async Task InterruptAsync(string threadId, CancellationToken cancellationToken = default)
    {
        if (!ActiveTurns.TryGetValue(threadId, out var turnId))
        {
            return;
        }

        await RequestAsync<TurnInterruptResponse>(new TurnInterruptRequest
        {
            Params = new TurnInterruptParams { ThreadId = threadId, TurnId = turnId }
        }, cancellationToken).ConfigureAwait(false);
    }

    public async Task<Account?> ReadAccountAsync(CancellationToken cancellationToken = default)
    {
        var response = await RequestAsync<GetAccountResponse>(
            new AccountReadRequest { Params = new GetAccountParams() }, cancellationToken).ConfigureAwait(false);
        return response.Account.GetValueOrDefault();
    }

    public Task<GetAccountRateLimitsResponse> ReadRateLimitsAsync(CancellationToken cancellationToken = default)
    {
        return RequestAsync<GetAccountRateLimitsResponse>(new AccountRateLimitsReadRequest(), cancellationToken);
    }

    public async Task<Chatgptv2LoginAccountResponse> StartLoginAsync(CancellationToken cancellationToken = default)
    {
        var response = await RequestAsync<LoginAccountResponse>(
                new AccountLoginStartRequest { Params = new Chatgptv2LoginAccountParams() }, cancellationToken)
            .ConfigureAwait(false);
        return response as Chatgptv2LoginAccountResponse ??
               throw new InvalidOperationException(response.GetType().Name);
    }

    public Task CancelLoginAsync(string loginId, CancellationToken cancellationToken = default)
    {
        return RequestAsync<CancelLoginAccountResponse>(new AccountLoginCancelRequest
        {
            Params = new CancelLoginAccountParams { LoginId = loginId }
        }, cancellationToken);
    }

    public Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        return RequestAsync<LogoutAccountResponse>(new AccountLogoutRequest(), cancellationToken);
    }

    public async Task StopAsync()
    {
        await Shutdown.CancelAsync().ConfigureAwait(false);
        await ConnectionLock.WaitAsync().ConfigureAwait(false);
        try
        {
            ActiveTurns.Clear();
            ActiveFileChanges.Clear();
            if (_rpcClient is { } rpcClient)
            {
                _rpcClient = null;
                await Task.Run(rpcClient.Dispose).ConfigureAwait(false);
            }
        }
        finally
        {
            ConnectionLock.Release();
        }

        NotificationSubject.OnCompleted();
        lock (ApprovalSubject)
        {
            ApprovalSubject.OnCompleted();
        }
    }

    private async Task<T> RequestAsync<T>(ClientRequest request, CancellationToken cancellationToken)
    {
        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, Shutdown.Token);
        var rpcClient = await GetRpcClientAsync(lifetime.Token, request is AccountReadRequest).ConfigureAwait(false);
        return await rpcClient.RequestAsync<T>(request, lifetime.Token).ConfigureAwait(false);
    }

    private async Task<CodexRpcClient> GetRpcClientAsync(CancellationToken cancellationToken, bool readingAccount = false)
    {
        await ConnectionLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_rpcClient is { IsClosed: false } connected)
            {
                return connected;
            }

            if (_rpcClient is { } closed)
            {
                _rpcClient = null;
                await Task.Run(closed.Dispose).ConfigureAwait(false);
            }

            // Subscribe and publish the connection before starting it, so nothing sent during the handshake is lost.
            var rpcClient = new CodexRpcClient(HandleServerRequestAsync, CodexRpcLog, Logger);
            rpcClient.Notifications.Subscribe(notification => OnNotification(rpcClient, notification));
            rpcClient.Disconnected += exception => OnDisconnected(rpcClient, exception);
            ActiveTurns.Clear();
            ActiveFileChanges.Clear();
            _rpcClient = rpcClient;

            try
            {
                // The connection is shared by all callers, so only shutdown cancels it.
                await Task.Run(() => rpcClient.InitializeAsync(Shutdown.Token), Shutdown.Token).ConfigureAwait(false);
            }
            catch
            {
                _rpcClient = null;
                await Task.Run(rpcClient.Dispose).ConfigureAwait(false);
                throw;
            }

            // A thread or model request can reconnect the session after the account was cleared.
            if (!readingAccount)
            {
                EventAggregator.Publish(new CodexAccountChangedEvent(null));
            }

            return rpcClient;
        }
        finally
        {
            ConnectionLock.Release();
        }
    }

    private void OnNotification(CodexRpcClient rpcClient, CodexNotification notification)
    {
        // Late notifications from a replaced or stopped connection are dropped.
        if (_rpcClient != rpcClient)
        {
            return;
        }

        switch (notification.Message)
        {
            case TurnStartedNotification2 started:
                ActiveTurns[started.Params.ThreadId] = started.Params.Turn.Id;
                break;
            case TurnCompletedNotification2 completed:
                ActiveTurns.TryRemove(completed.Params.ThreadId, out _);
                // Items of an interrupted turn do not have to complete.
                foreach (var (itemId, started) in ActiveFileChanges)
                {
                    if (started.ThreadId == completed.Params.ThreadId)
                    {
                        ActiveFileChanges.TryRemove(itemId, out _);
                    }
                }

                break;
            case ItemStartedNotification2 { Params: { Item: FileChangeThreadItem fileChange } itemStarted }:
                ActiveFileChanges[fileChange.Id] = itemStarted;
                break;
            case ItemCompletedNotification2 { Params.Item: FileChangeThreadItem fileChange }:
                ActiveFileChanges.TryRemove(fileChange.Id, out _);
                break;
            case AccountUpdatedNotification2:
                EventAggregator.Publish(new CodexAccountChangedEvent(null));
                break;
            case AccountLoginCompletedNotification2 loginCompleted:
                EventAggregator.Publish(new CodexAccountChangedEvent(loginCompleted.Params));
                break;
            case AccountRateLimitsUpdatedNotification2 rateLimitsUpdated:
                EventAggregator.Publish(new CodexRateLimitsUpdatedEvent(rateLimitsUpdated.Params.RateLimits));
                break;
        }

        NotificationSubject.OnNext(notification);
    }

    private void OnDisconnected(CodexRpcClient rpcClient, Exception? exception)
    {
        if (_rpcClient != rpcClient || Shutdown.IsCancellationRequested)
        {
            return;
        }

        ActiveTurns.Clear();
        ActiveFileChanges.Clear();
        EventAggregator.Publish(new CodexSessionDisconnectedEvent(exception));
    }

    private async Task<object> HandleServerRequestAsync(ServerRequest request, CancellationToken resolved)
    {
        switch (request)
        {
            case ItemCommandExecutionRequestApprovalRequest commandApproval:
            {
                var p = commandApproval.Params;
                var decision = await RequestApprovalAsync(new CodexApprovalRequest(
                    CodexApprovalKind.CommandExecution,
                    p.ThreadId,
                    p.TurnId,
                    p.ItemId,
                    p.Command.GetValueOrDefault(),
                    p.NetworkApprovalContext.GetValueOrDefault(),
                    [],
                    p.Cwd.GetValueOrDefault(),
                    p.Reason.GetValueOrDefault()), resolved).ConfigureAwait(false);

                return new CommandExecutionRequestApprovalResponse
                {
                    Decision = decision switch
                    {
                        CodexApprovalDecision.Accept => new CommandExecutionApprovalDecisionAccept(),
                        CodexApprovalDecision.AcceptForSession =>
                            new CommandExecutionApprovalDecisionAcceptForSession(),
                        _ => new CommandExecutionApprovalDecisionDecline()
                    }
                };
            }

            case ItemFileChangeRequestApprovalRequest fileChangeApproval:
            {
                var p = fileChangeApproval.Params;
                var changes = ActiveFileChanges.TryGetValue(p.ItemId, out var started)
                    ? ((FileChangeThreadItem)started.Item).Changes.ToArray()
                    : [];
                var decision = await RequestApprovalAsync(new CodexApprovalRequest(
                    CodexApprovalKind.FileChange,
                    p.ThreadId,
                    p.TurnId,
                    p.ItemId,
                    null,
                    null,
                    changes,
                    p.GrantRoot.GetValueOrDefault(),
                    p.Reason.GetValueOrDefault()), resolved).ConfigureAwait(false);

                return new FileChangeRequestApprovalResponse
                {
                    Decision = decision switch
                    {
                        CodexApprovalDecision.Accept => FileChangeApprovalDecision.Accept,
                        CodexApprovalDecision.AcceptForSession => FileChangeApprovalDecision.AcceptForSession,
                        _ => FileChangeApprovalDecision.Decline
                    }
                };
            }

            default:
                // User input, MCP elicitation, permission approvals, auth refresh and others are not supported yet.
                throw new CodexRpcException(CodexRpcException.MethodNotFound,
                    $"Unsupported server request {request.GetType().Name}.");
        }
    }

    private async Task<CodexApprovalDecision> RequestApprovalAsync(
        CodexApprovalRequest approval,
        CancellationToken resolved)
    {
        // Expire the request in the view when the server withdraws it or the connection closes.
        await using var registration = resolved.Register(approval.Expire);
        try
        {
            lock (ApprovalSubject)
            {
                // Nothing could answer it, so the turn would hang.
                if (!ApprovalSubject.HasObservers)
                {
                    Logger.LogWarning("No approval handler; declined {Kind} in thread {ThreadId}.", approval.Kind,
                        approval.ThreadId);
                    return CodexApprovalDecision.Decline;
                }

                PendingApprovals.Add(approval);
                ApprovalSubject.OnNext(approval);
            }

            return await approval.Decision.ConfigureAwait(false);
        }
        finally
        {
            lock (ApprovalSubject)
            {
                PendingApprovals.Remove(approval);
            }
        }
    }
}