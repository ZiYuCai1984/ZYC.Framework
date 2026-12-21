using System.Text.Json.Serialization;
using PropertyChanged;
using ZYC.CoreToolkit.Abstractions.Settings;

namespace ZYC.Framework.Modules.Codex.Abstractions;

/// <summary>
///     Stores Codex home page UI state.
/// </summary>
[AddINotifyPropertyChangedInterface]
public class CodexHomePageState : IState
{
    /// <summary>
    ///     Gets or sets the split ratio between the thread list and the composer.
    /// </summary>
    public double Ratio { get; set; } = 0.3;

    /// <summary>
    ///     Gets or sets the model for new threads, or <see langword="null" /> for the server default.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    ///     Gets or sets the reasoning effort for new threads, or <see langword="null" /> for the model default.
    /// </summary>
    public string? ReasoningEffort { get; set; }

    /// <summary>
    ///     Gets or sets the working directory for the next new thread, or <see langword="null" /> when none is selected.
    /// </summary>
    public string? WorkingDirectory { get; set; }

    /// <summary>
    ///     Gets or sets the prompt being composed for the next new thread.
    /// </summary>
    public string Prompt { get; set; } = "";

    /// <summary>
    ///     Gets or sets the keyboard shortcut for sending the prompt.
    /// </summary>
    public CodexSendShortcut SendShortcut { get; set; } = CodexSendShortcut.Enter;

    // Read the previous setting without writing it back.
    [JsonInclude]
    [JsonPropertyName("UseCtrlEnterToSend")]
    private bool LegacyCtrlEnter
    {
        set => SendShortcut = value ? CodexSendShortcut.CtrlEnter : CodexSendShortcut.Enter;
    }
}
