using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads.Commands;

/// <summary>
///     Accepts one approval request.
/// </summary>
[RegisterSingleInstance]
internal class CodexAcceptApprovalCommand : CommandBase<CodexApprovalRequest>
{
    protected override void InternalExecute(CodexApprovalRequest parameter)
    {
        parameter.Accept();
    }
}
