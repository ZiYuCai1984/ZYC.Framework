using ZYC.Framework.Abstractions;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex;

/// <summary>
///     The query of an RPC log URI, see <see cref="CodexModuleConstants.CreateRpcLogUri" />.
/// </summary>
internal record CodexRpcLogUriOptions(
    [UriQueryName(CodexModuleConstants.ThreadQueryName)] string? ThreadId = null);
