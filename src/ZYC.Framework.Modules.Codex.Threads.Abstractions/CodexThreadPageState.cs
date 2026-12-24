using PropertyChanged;
using ZYC.CoreToolkit.Abstractions.Settings;

namespace ZYC.Framework.Modules.Codex.Threads.Abstractions;

/// <summary>
///     Stores the UI state shared by all Codex thread pages.
/// </summary>
[AddINotifyPropertyChangedInterface]
public class CodexThreadPageState : IState
{
    /// <summary>
    ///     Gets or sets the split ratio between the thread list and the conversation.
    /// </summary>
    public double Ratio { get; set; } = 0.3;

    /// <summary>
    ///     Gets or sets whether the thread list is collapsed.
    /// </summary>
    public bool IsThreadListCollapsed { get; set; }
}
