using ZYC.Framework.Abstractions;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex;

/// <summary>
///     The query of a home page URI, see <see cref="CodexModuleConstants.CreateNewThreadUri" />.
/// </summary>
internal record CodexHomeUriOptions(
    [UriQueryName(CodexModuleConstants.WorkingDirectoryQueryName)] string? WorkingDirectory = null);
