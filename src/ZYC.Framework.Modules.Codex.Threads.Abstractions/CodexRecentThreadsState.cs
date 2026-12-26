using PropertyChanged;
using ZYC.CoreToolkit.Abstractions.Settings;

namespace ZYC.Framework.Modules.Codex.Threads.Abstractions;

/// <summary>
///     Stores the local Codex thread history across application restarts.
/// </summary>
[AddINotifyPropertyChangedInterface]
public class CodexRecentThreadsState : IState
{
    /// <summary>
    ///     Gets or sets the visited threads, most recently focused first.
    /// </summary>
    public CodexRecentThread[] Threads { get; set; } = [];
}