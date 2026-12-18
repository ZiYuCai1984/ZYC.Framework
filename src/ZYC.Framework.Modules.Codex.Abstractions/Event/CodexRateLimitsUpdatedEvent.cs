using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Abstractions.Event;

/// <summary>
///     Published when the Codex app-server updates one of the current account's rate limits.
/// </summary>
public class CodexRateLimitsUpdatedEvent
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CodexRateLimitsUpdatedEvent" /> class.
    /// </summary>
    /// <param name="rateLimits">The updated snapshot for a single limit identifier.</param>
    public CodexRateLimitsUpdatedEvent(RateLimitSnapshot rateLimits)
    {
        RateLimits = rateLimits;
    }

    /// <summary>
    ///     Gets the rate limits reported by the server.
    /// </summary>
    public RateLimitSnapshot RateLimits { get; }
}
