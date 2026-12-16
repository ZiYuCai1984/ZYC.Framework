using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.UI;

namespace ZYC.Framework.Modules.Codex;

[Register]
[ConstantsSource(typeof(CodexModuleConstants))]
internal class CodexThreadTabItem : TabItemInstanceBase
{
    public CodexThreadTabItem(
        ILifetimeScope lifetimeScope,
        TabReference tabReference,
        CodexThreadTarget codexThreadTarget,
        CodexClient codexClient)
        : base(lifetimeScope, tabReference)
    {
        ThreadId = codexThreadTarget.ThreadId;
        var thread = ThreadId == null ? null : codexClient.FindThread(ThreadId);
        Title = thread?.Title ?? ThreadId ?? "New thread";
        WorkingDirectory = thread?.WorkingDirectory ?? codexThreadTarget.WorkingDirectory;
    }

    public string? ThreadId { get; }

    public string? WorkingDirectory { get; }

    public override string Title { get; }

    public override bool Localization => false;

    public override object View => _view ??= LifetimeScope.Resolve<CodexThreadView>(
        new TypedParameter(typeof(CodexThreadTabItem), this));
}