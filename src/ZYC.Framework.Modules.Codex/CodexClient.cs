using System.Runtime.CompilerServices;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
internal class CodexClient
{
    private volatile CodexAppServer? _server;

    private SemaphoreSlim ConnectionLock { get; } = new(1, 1);

    private CancellationTokenSource Shutdown { get; } = new();

    private IReadOnlyDictionary<string, CodexThreadSummary> Threads { get; set; } =
        new Dictionary<string, CodexThreadSummary>();

    public event Action<AccountLoginCompletedNotification?>? AccountChanged;

    public event Action<Exception?>? Disconnected;

    public CodexThreadSummary? FindThread(string threadId)
    {
        return Threads.GetValueOrDefault(threadId);
    }

    public async IAsyncEnumerable<IReadOnlyCollection<CodexThreadSummary>> ListThreadsAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, Shutdown.Token);
        var server = await GetServerAsync().ConfigureAwait(false);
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
            var page = await server.RequestAsync<ThreadListResponse>(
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
                yield return threads.Values;
                yield break;
            }

            // Show recent threads immediately, then replace the snapshot once when history is complete.
            if (cursors.Count == 1)
            {
                Threads = threads;
                yield return threads.Values;
                threads = new Dictionary<string, CodexThreadSummary>(threads);
            }

            parameters.Cursor = cursor;
        }
    }

    public async Task<Account?> ReadAccountAsync()
    {
        var server = await GetServerAsync().ConfigureAwait(false);
        var response = await server.RequestAsync<GetAccountResponse>(
            new AccountReadRequest { Params = new GetAccountParams() }, Shutdown.Token).ConfigureAwait(false);
        return response.Account.IsSpecified ? response.Account.Value : null;
    }

    public async Task<Chatgptv2LoginAccountResponse> StartLoginAsync()
    {
        var server = await GetServerAsync().ConfigureAwait(false);
        var response = await server.RequestAsync<LoginAccountResponse>(
            new AccountLoginStartRequest { Params = new Chatgptv2LoginAccountParams() }, Shutdown.Token)
            .ConfigureAwait(false);
        return response as Chatgptv2LoginAccountResponse ?? throw new InvalidOperationException(response.GetType().Name);
    }

    public async Task CancelLoginAsync(string loginId)
    {
        var server = await GetServerAsync().ConfigureAwait(false);
        await server.RequestAsync<CancelLoginAccountResponse>(new AccountLoginCancelRequest
        {
            Params = new CancelLoginAccountParams { LoginId = loginId }
        }, Shutdown.Token).ConfigureAwait(false);
    }

    public async Task LogoutAsync()
    {
        var server = await GetServerAsync().ConfigureAwait(false);
        await server.RequestAsync<LogoutAccountResponse>(new AccountLogoutRequest(), Shutdown.Token)
            .ConfigureAwait(false);
    }

    private async Task<CodexAppServer> GetServerAsync()
    {
        await ConnectionLock.WaitAsync(Shutdown.Token).ConfigureAwait(false);
        try
        {
            if (_server is { IsClosed: false } connected)
            {
                return connected;
            }

            if (_server is { } closed)
            {
                _server = null;
                await Task.Run(closed.Dispose).ConfigureAwait(false);
            }

            var server = new CodexAppServer();
            try
            {
                await Task.Run(() => server.InitializeAsync(Shutdown.Token), Shutdown.Token).ConfigureAwait(false);
            }
            catch
            {
                await Task.Run(server.Dispose).ConfigureAwait(false);
                throw;
            }

            server.AccountChanged += notification => AccountChanged?.Invoke(notification);
            server.Disconnected += exception =>
            {
                if (_server == server && !Shutdown.IsCancellationRequested)
                {
                    Disconnected?.Invoke(exception);
                }
            };
            _server = server;
            return server;
        }
        finally
        {
            ConnectionLock.Release();
        }
    }

    public async Task StopAsync()
    {
        await Shutdown.CancelAsync().ConfigureAwait(false);
        await ConnectionLock.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_server is { } server)
            {
                _server = null;
                await Task.Run(server.Dispose).ConfigureAwait(false);
            }
        }
        finally
        {
            ConnectionLock.Release();
        }
    }
}
