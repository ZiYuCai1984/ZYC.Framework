using System.Collections.Concurrent;
using System.IO;
using System.Reactive.Subjects;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using ZYC.Codex.Protocol;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;
using ProductInfo = ZYC.Framework.Abstractions.ProductInfo;

namespace ZYC.Framework.Modules.Codex;

/// <summary>
///     JSON-RPC over the standard streams of one codex app-server process: requests and responses, notifications,
///     and server requests. Single use: <see cref="CodexSession" /> creates one per connection and never reuses a
///     closed one.
/// </summary>
internal class CodexRpcClient : StdioProcessHost
{
    private const int ErrorTailLines = 5;

    private volatile bool _closed;
    private long _lastRequestId;

    /// <param name="serverRequestHandler">
    ///     Handles server requests such as approvals. The result is sent as the reply; a <see cref="CodexRpcException" />
    ///     is sent with its code. The token is canceled when the server sends serverRequest/resolved or the connection
    ///     closes, and nothing is sent then.
    /// </param>
    /// <param name="codexRpcLog">Records every line written and read, under a new connection number.</param>
    /// <param name="logger">Logger for protocol traffic and dispatch failures.</param>
    public CodexRpcClient(
        Func<ServerRequest, CancellationToken, Task<object>> serverRequestHandler,
        CodexRpcLog codexRpcLog,
        ILogger logger)
    {
        ServerRequestHandler = serverRequestHandler;
        CodexRpcLog = codexRpcLog;
        Logger = logger;
        Connection = CodexRpcLog.BeginConnection();
    }

    protected override string FileName => CodexTools.FindExecutable() ??
                                          throw new FileNotFoundException("codex.exe was not found.", "codex.exe");

    protected override string WorkingDirectory => AppContext.BaseDirectory;

    protected override string[] ArgumentList => ["app-server"];

    private static TimeSpan InitializeTimeout { get; } = TimeSpan.FromSeconds(30);

    private Func<ServerRequest, CancellationToken, Task<object>> ServerRequestHandler { get; }

    private CodexRpcLog CodexRpcLog { get; }

    private ILogger Logger { get; }

    private int Connection { get; }

    private StreamWriter Writer { get; set; } = null!;

    private SemaphoreSlim WriteLock { get; } = new(1, 1);

    private ConcurrentDictionary<RequestId, TaskCompletionSource<JsonElement>> PendingRequests { get; } = new();

    private ConcurrentDictionary<RequestId, CancellationTokenSource> InFlightServerRequests { get; } = new();

    private Subject<CodexNotification> NotificationSubject { get; } = new();

    public bool IsClosed => _closed || Exited.IsCompleted;

    /// <summary>
    ///     Server notifications in arrival order, pushed on the read loop. Subscribe before
    ///     <see cref="InitializeAsync" />; completes when the connection closes.
    /// </summary>
    public IObservable<CodexNotification> Notifications => NotificationSubject;

    /// <summary>Raised once when the connection closes; null when a pending request already received the exception.</summary>
    public event Action<Exception?>? Disconnected;

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        Start();
        Writer = new StreamWriter(StandardInput, Encoding) { NewLine = "\n", AutoFlush = true };
        var reader = new StreamReader(StandardOutput, Encoding);
        _ = ReadAsync(reader);

        await RequestAsync<InitializeResponse>(new InitializeRequest
        {
            Params = new InitializeParams
            {
                ClientInfo = new ClientInfo
                {
                    Name = "zyc_framework",
                    Title = "ZYC.Framework",
                    Version = ProductInfo.Version
                }
            }
        }, InitializeTimeout, cancellationToken).ConfigureAwait(false);

        await WriteAsync(JsonSerializer.Serialize<ClientNotification>(new InitializedNotification()),
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends a request and waits for its response. The id is assigned here.</summary>
    public Task<T> RequestAsync<T>(ClientRequest request, CancellationToken cancellationToken)
    {
        return RequestAsync<T>(request, Timeout.InfiniteTimeSpan, cancellationToken);
    }

    private async Task<T> RequestAsync<T>(ClientRequest request, TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        var pending = new TaskCompletionSource<JsonElement>(TaskCreationOptions.RunContinuationsAsynchronously);
        request.Id = Interlocked.Increment(ref _lastRequestId);
        PendingRequests[request.Id] = pending;
        try
        {
            // Checked after registering: Close marks the connection closed before failing pending requests.
            if (IsClosed)
            {
                throw new CodexConnectionClosedException(GetStandardErrorTail(ErrorTailLines));
            }

            await WriteAsync(JsonSerializer.Serialize(request), cancellationToken).ConfigureAwait(false);
            var result = await pending.Task.WaitAsync(timeout, cancellationToken).ConfigureAwait(false);
            return result.Deserialize<T>() ?? throw new JsonException(request.Method);
        }
        finally
        {
            PendingRequests.TryRemove(request.Id, out _);
        }
    }

    private async Task WriteAsync(string line, CancellationToken cancellationToken)
    {
        await WriteLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (Logger.IsEnabled(LogLevel.Trace))
            {
                Logger.LogTrace("codex -> {Line}", line);
            }

            // Recorded before writing, so that the reply cannot be recorded first.
            CodexRpcLog.Add(Connection, CodexRpcDirection.Sent, line);
            await Writer.WriteLineAsync(line.AsMemory(), cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            WriteLock.Release();
        }
    }

    private async Task ReadAsync(StreamReader reader)
    {
        Exception? error = null;
        try
        {
            using (reader)
            {
                while (await reader.ReadLineAsync().ConfigureAwait(false) is { } line)
                {
                    if (line.Length == 0)
                    {
                        continue;
                    }

                    if (Logger.IsEnabled(LogLevel.Trace))
                    {
                        Logger.LogTrace("codex <- {Line}", line);
                    }

                    // Recorded before dispatch, so that lines it cannot read are kept as well.
                    CodexRpcLog.Add(Connection, CodexRpcDirection.Received, line);

                    // One bad message must not close the connection.
                    try
                    {
                        Dispatch(line);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWarning(ex, "Failed to dispatch a codex app-server message.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            error = ex;
        }

        Close(error);
    }

    private void Close(Exception? error)
    {
        _closed = true;

        var closed = new CodexConnectionClosedException(GetStandardErrorTail(ErrorTailLines), error);
        var handledByCaller = false;
        foreach (var request in PendingRequests.Values)
        {
            handledByCaller |= request.TrySetException(closed);
        }

        foreach (var resolved in InFlightServerRequests.Values)
        {
            TryCancel(resolved);
        }

        NotificationSubject.OnCompleted();
        Disconnected?.Invoke(handledByCaller ? null : closed);
    }

    private void Dispatch(string line)
    {
        switch (JsonSerializer.Deserialize<JSONRPCMessage>(line))
        {
            case JSONRPCMessageJSONRPCResponse response:
                if (PendingRequests.TryRemove(response.Value.Id, out var pending))
                {
                    pending.TrySetResult(response.Value.Result);
                }

                break;
            case JSONRPCMessageJSONRPCError error:
                if (PendingRequests.TryRemove(error.Value.Id, out var failed))
                {
                    var value = error.Value.Error;
                    failed.TrySetException(new CodexRpcException(value.Code, value.Message,
                        value.Data.IsSpecified ? value.Data.Value : null));
                }

                break;
            case JSONRPCMessageJSONRPCNotification notification:
                PublishNotification(line, notification.Value);
                break;
            case JSONRPCMessageJSONRPCRequest request:
                StartServerRequest(line, request.Value);
                break;
        }
    }

    private void PublishNotification(string line, JSONRPCNotification raw)
    {
        var parameters = raw.Params.GetValueOrDefault();
        var threadId = parameters.ValueKind == JsonValueKind.Object
                       && parameters.TryGetProperty("threadId", out var threadIdElement)
                       && threadIdElement.ValueKind == JsonValueKind.String
            ? threadIdElement.GetString()
            : null;

        // Unknown methods and schema mismatches are still published, with a null Message.
        ServerNotification? message = null;
        try
        {
            message = JsonSerializer.Deserialize<ServerNotification>(line);
        }
        catch (JsonException ex)
        {
            Logger.LogDebug(ex, "Unrecognized codex notification {Method}.", raw.Method);
        }

        // The server withdrew a server request, e.g. because the turn was interrupted.
        if (message is ServerRequestResolvedNotification2 resolved &&
            InFlightServerRequests.TryGetValue(resolved.Params.RequestId, out var resolvedSource))
        {
            TryCancel(resolvedSource);
        }

        NotificationSubject.OnNext(new CodexNotification(raw.Method, threadId, parameters, message));
    }

    private void StartServerRequest(string line, JSONRPCRequest raw)
    {
        // Registered on the read loop, so a later serverRequest/resolved always finds it.
        var resolved = new CancellationTokenSource();
        InFlightServerRequests[raw.Id] = resolved;

        // Approvals wait for the user; the read loop must keep reading meanwhile.
        _ = Task.Run(() => HandleServerRequestAsync(line, raw, resolved));
    }

    private async Task HandleServerRequestAsync(string line, JSONRPCRequest raw, CancellationTokenSource resolved)
    {
        try
        {
            ServerRequest? request = null;
            try
            {
                request = JsonSerializer.Deserialize<ServerRequest>(line);
            }
            catch (JsonException ex)
            {
                Logger.LogDebug(ex, "Unrecognized codex server request {Method}.", raw.Method);
            }

            if (request == null)
            {
                await ReplyErrorAsync(raw.Id, CodexRpcException.MethodNotFound, raw.Method).ConfigureAwait(false);
                return;
            }

            object result;
            try
            {
                result = await ServerRequestHandler(request, resolved.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (resolved.IsCancellationRequested)
            {
                return;
            }
            catch (CodexRpcException ex)
            {
                await ReplyErrorAsync(raw.Id, ex.Code, ex.Message).ConfigureAwait(false);
                return;
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "Failed to handle codex server request {Method}.", raw.Method);
                await ReplyErrorAsync(raw.Id, CodexRpcException.InternalError, ex.Message).ConfigureAwait(false);
                return;
            }

            var response = new JSONRPCResponse
            {
                Id = raw.Id,
                // Serialize by runtime type so the concrete response DTO is written in full.
                Result = JsonSerializer.SerializeToElement(result, result.GetType())
            };
            await WriteAsync(JsonSerializer.Serialize(response), CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "Failed to reply to codex server request {Method}.", raw.Method);
        }
        finally
        {
            InFlightServerRequests.TryRemove(raw.Id, out _);
            resolved.Dispose();
        }
    }

    private Task ReplyErrorAsync(RequestId id, long code, string message)
    {
        var reply = new JSONRPCError
        {
            Id = id,
            Error = new JSONRPCErrorError { Code = code, Message = message }
        };
        return WriteAsync(JsonSerializer.Serialize(reply), CancellationToken.None);
    }

    private static void TryCancel(CancellationTokenSource source)
    {
        try
        {
            source.Cancel();
        }
        catch (ObjectDisposedException)
        {
        }
    }
}
