using System.ComponentModel;
using System.Windows.Input;

namespace ZYC.Framework.Modules.Settings.Abstractions;

/// <summary>
///     Represents an editable configuration property. Committed changes are saved by the editor.
/// </summary>
public interface ISettingEditorItem : INotifyPropertyChanged
{
    /// <summary>Gets the property name.</summary>
    string Name { get; }

    /// <summary>Gets the property description, if available.</summary>
    string? Description { get; }

    /// <summary>Gets the declared property type, including when the current value is null.</summary>
    Type ValueType { get; }

    /// <summary>Gets whether the value uses multiline text or JSON editing.</summary>
    bool IsMultiline { get; }

    /// <summary>Gets whether the value is edited as individual strings.</summary>
    bool IsStringArray { get; }

    /// <summary>Gets whether the value differs from its known default.</summary>
    bool IsModified { get; }

    /// <summary>Gets or sets the typed property value.</summary>
    object? Value { get; set; }

    /// <summary>Gets or sets the text representation of the value.</summary>
    string Text { get; set; }

    /// <summary>Gets the reset command when the item can be reset.</summary>
    ICommand? ResetCommand { get; }

    /// <summary>Gets or sets the pending string to add to an array.</summary>
    string NewItem { get; set; }

    /// <summary>Gets the command to add the pending string for a string array.</summary>
    ICommand? AddItemCommand { get; }

    /// <summary>Gets the editable entries for a string array.</summary>
    ISettingEditorArrayItem[] ArrayItems { get; }
}
