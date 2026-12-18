using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.UI;

namespace ZYC.Framework.Modules.Codex.Threads;

[Register]
[ConstantsSource(typeof(CodexModuleConstants))]
internal class CodexThreadTabItem : TabItemInstanceBase
{
    public CodexThreadTabItem(
        ILifetimeScope lifetimeScope,
        TabReference tabReference,
        CodexThreadTarget codexThreadTarget,
        ICodexSession codexSession)
        : base(lifetimeScope, tabReference)
    {
        ThreadId = codexThreadTarget.ThreadId;
        Title = codexSession.FindThread(ThreadId)?.Title ?? ThreadId;
    }

    public string ThreadId { get; }

    public override string Title { get; }

    public override bool Localization => false;

    public override object View => _view ??= LifetimeScope.Resolve<CodexThreadView>(
        new TypedParameter(typeof(CodexThreadTabItem), this));
}