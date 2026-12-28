namespace ZYC.Framework.Modules.Settings.Abstractions;

/// <summary>
///     Owns editable settings and their change subscriptions for one page.
/// </summary>
public interface ISettingsEditor : IDisposable
{
    /// <summary>
    ///     Gets the nonempty groups matching a group or property name, ignoring case.
    ///     A matching group name includes all its items.
    /// </summary>
    /// <param name="filterText">The search text, or an empty string to include all groups.</param>
    /// <returns>A snapshot of the matching groups that reuses the editor's item instances.</returns>
    SettingEditorGroup[] GetGroups(string filterText = "");
}
