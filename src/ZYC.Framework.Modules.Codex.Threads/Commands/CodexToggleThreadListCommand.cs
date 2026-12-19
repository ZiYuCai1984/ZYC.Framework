using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads.Commands;

/// <summary>
///     Collapses or expands the thread list on Codex thread pages.
/// </summary>
[RegisterSingleInstance]
internal class CodexToggleThreadListCommand : CommandBase
{
    public CodexToggleThreadListCommand(CodexThreadPageState codexThreadPageState)
    {
        CodexThreadPageState = codexThreadPageState;
    }

    private CodexThreadPageState CodexThreadPageState { get; }

    protected override void InternalExecute(object? parameter)
    {
        CodexThreadPageState.IsThreadListCollapsed = !CodexThreadPageState.IsThreadListCollapsed;
    }
}
