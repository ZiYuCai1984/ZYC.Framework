using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads.Commands;

/// <summary>
///     Accepts an approval request and similar ones for the rest of the session.
/// </summary>
[RegisterSingleInstance]
internal class CodexAcceptApprovalForSessionCommand : CommandBase<CodexApprovalRequest>
{
    protected override void InternalExecute(CodexApprovalRequest parameter)
    {
        parameter.AcceptForSession();
    }
}
