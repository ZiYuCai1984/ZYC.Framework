using System.Collections.Concurrent;
using System.IO;
using System.Text.Json;
using ZYC.Codex.Protocol;
using ZYC.Framework.Core;
using ProductInfo = ZYC.Framework.Abstractions.ProductInfo;

namespace ZYC.Framework.Modules.Codex;

internal class CodexAppServer : StdioProcessHost
{
    private volatile bool _closed;
    private long _lastRequestId;

    protected override string FileName => CodexTools.FindExecutable() ??
                                          throw new FileNotFoundException("codex.exe was not found.", "codex.exe");

    protected override string WorkingDirectory => AppContext.BaseDirectory;

    protected override string[] ArgumentList => ["app-server"];

    private StreamWriter Writer { get; set; } = null!;

    private SemaphoreSlim WriteLock { get; } = new(1, 1);

    private ConcurrentDictionary<RequestId, TaskCompletionSource<JsonElement>> PendingRequests { get; } = new();

    public bool IsClosed => _closed || Exited.IsCompleted;

    public event Action<AccountLoginCompletedNotification?>? AccountChanged;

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
        }, cancellationToken).ConfigureAwait(false);

        await WriteAsync(JsonSerializer.Serialize<ClientNotification>(new InitializedNotification()),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<T> RequestAsync<T>(ClientRequest request, CancellationToken cancellationToken)
    {
        var pending = new TaskCompletionSource<JsonElement>(TaskCreationOptions.RunContinuationsAsynchronously);
        request.Id = Interlocked.Increment(ref _lastRequestId);
        PendingRequests[request.Id] = pending;
        try
        {
            if (IsClosed)
            {
                throw new EndOfStreamException();
            }

            await WriteAsync(JsonSerializer.Serialize(request), cancellationToken).ConfigureAwait(false);
            var result = await pending.Task.WaitAsync(TimeSpan.FromSeconds(30), cancellationToken)
                .ConfigureAwait(false);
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
            await Writer.WriteLineAsync(line.AsMemory(), cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            WriteLock.Release();
        }
    }

    private async Task ReadAsync(StreamReader reader)
    {
        try
        {
            using (reader)
            {
                while (await reader.ReadLineAsync().ConfigureAwait(false) is { } line)
                {
                    if (line.Length > 0)
                    {
                        await DispatchAsync(line).ConfigureAwait(false);
                    }
                }
            }

            var tail = GetStandardErrorTail(5);
            throw string.IsNullOrWhiteSpace(tail) ? new EndOfStreamException() : new EndOfStreamException(tail);
        }
        catch (Exception ex)
        {
            _closed = true;
            var handledByCaller = false;
            foreach (var request in PendingRequests.Values)
            {
                handledByCaller |= request.TrySetException(ex);
            }

            Disconnected?.Invoke(handledByCaller ? null : ex);
        }
    }

    private async Task DispatchAsync(string line)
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
                    failed.TrySetException(new InvalidOperationException(error.Value.Error.Message));
                }

                break;
            case JSONRPCMessageJSONRPCNotification notification:
                var value = notification.Value;
                if (value.Method == "account/updated")
                {
                    AccountChanged?.Invoke(null);
                }
                else if (value.Method == "account/login/completed" && value.Params.IsSpecified)
                {
                    AccountChanged?.Invoke(value.Params.Value.Deserialize<AccountLoginCompletedNotification>());
                }

                break;
            case JSONRPCMessageJSONRPCRequest request:
                var reply = new JSONRPCError
                {
                    Id = request.Value.Id,
                    Error = new JSONRPCErrorError { Code = -32601, Message = request.Value.Method }
                };
                await WriteAsync(JsonSerializer.Serialize(reply), CancellationToken.None).ConfigureAwait(false);
                break;
        }
    }
}