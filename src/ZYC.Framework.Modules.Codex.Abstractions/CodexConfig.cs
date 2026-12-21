using PropertyChanged;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.Framework.Abstractions.Config.Attributes;

namespace ZYC.Framework.Modules.Codex.Abstractions;

/// <summary>
///     Configuration options for the Codex module.
/// </summary>
[AddINotifyPropertyChangedInterface]
public class CodexConfig : IConfig
{
    /// <summary>
    ///     Gets or sets the sandbox mode sent when a thread is started or resumed; overrides sandbox_mode in config.toml.
    /// </summary>
    public SandboxMode Sandbox { get; set; } = SandboxMode.WorkspaceWrite;

    /// <summary>
    ///     Gets or sets the approval policy sent when a thread is started or resumed; overrides approval_policy in
    ///     config.toml.
    /// </summary>
    [JsonObject]
    public AskForApproval ApprovalPolicy { get; set; } = new AskForApprovalOnRequest();
}
