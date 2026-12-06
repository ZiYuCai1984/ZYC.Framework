using PropertyChanged;
using ZYC.CoreToolkit.Abstractions.Settings;

namespace ZYC.Framework.Modules.CLI.Abstractions;

/// <summary>
///     Persisted state of the CLI module.
/// </summary>
[AddINotifyPropertyChangedInterface]
public class CLIState : IState
{
    /// <summary>
    ///     Gets or sets the <see cref="CLIConfig.StartupCommandLine" /> that <see cref="Icon" /> was resolved from.
    /// </summary>
    public string StartupCommandLine { get; set; } = "";

    /// <summary>
    ///     Gets or sets the icon shown on CLI tabs: the Base64-encoded PNG icon of the startup executable,
    ///     or <see cref="CLIModuleConstants.Icon" /> when it is unavailable.
    /// </summary>
    public string Icon { get; set; } = CLIModuleConstants.Icon;
}
