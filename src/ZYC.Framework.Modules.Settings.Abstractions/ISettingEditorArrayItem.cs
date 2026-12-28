using System.Windows.Input;

namespace ZYC.Framework.Modules.Settings.Abstractions;

/// <summary>
///     Represents a single entry in an editable string array.
/// </summary>
public interface ISettingEditorArrayItem
{
    /// <summary>Gets or sets the entry text.</summary>
    string Text { get; set; }

    /// <summary>Gets the command that removes this entry.</summary>
    ICommand RemoveCommand { get; }
}
