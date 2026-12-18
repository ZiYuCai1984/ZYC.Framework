using ZYC.Codex.Protocol;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex.Abstractions;

public interface ICodexSession
{
    CodexThreadSummary? FindThread(string threadId);

    IAsyncEnumerable<CodexThreadSummary[]> ListThreadsAsync(
        CancellationToken cancellationToken);

    Task CancelLoginAsync(string loginId, CancellationToken cancellationToken = default);

    Task<Chatgptv2LoginAccountResponse> StartLoginAsync(CancellationToken cancellationToken = default);

    Task<Account?> ReadAccountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Reads the current ChatGPT account's rate limits across all available quota windows.
    /// </summary>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    /// <returns>The account's rate limits, including per-limit snapshots when available.</returns>
    Task<GetAccountRateLimitsResponse> ReadRateLimitsAsync(CancellationToken cancellationToken = default);

    Task LogoutAsync(CancellationToken cancellationToken = default);
}