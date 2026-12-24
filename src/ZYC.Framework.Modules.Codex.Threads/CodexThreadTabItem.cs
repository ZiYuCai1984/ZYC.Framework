using System.ComponentModel;
using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.UI;

namespace ZYC.Framework.Modules.Codex.Threads;

[Register]
[ConstantsSource(typeof(CodexModuleConstants))]
internal class CodexThreadTabItem : TabItemInstanceBase, INotifyPropertyChanged
{
    private string _title;

    public CodexThreadTabItem(
        ILifetimeScope lifetimeScope,
        TabReference tabReference,
        CodexThreadTarget codexThreadTarget,
        ICodexSession codexSession)
        : base(lifetimeScope, tabReference)
    {
        ThreadId = codexThreadTarget.ThreadId;
        // Known only when the thread list has been read; the thread view sets it once the thread is read.
        _title = codexSession.FindThread(ThreadId)?.Title ?? ThreadId;
    }

    public string ThreadId { get; }

    public override string Title => _title;

    public override bool Localization => false;

    public override object View => _view ??= LifetimeScope.Resolve<CodexThreadView>(
        new TypedParameter(typeof(CodexThreadTabItem), this));

    public event PropertyChangedEventHandler? PropertyChanged;

    public void SetTitle(string title)
    {
        if (_title == title)
        {
            return;
        }

        _title = title;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
    }
}