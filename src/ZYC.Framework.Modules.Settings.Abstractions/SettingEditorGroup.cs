using ZYC.Framework.Abstractions;

namespace ZYC.Framework.Modules.Settings.Abstractions;

/// <summary>
///     Groups the matching editor items for one configuration.
/// </summary>
/// <param name="Type">The configuration type used for navigation.</param>
/// <param name="SettingItems">The matching properties in display order.</param>
public record SettingEditorGroup(Type Type, ISettingEditorItem[] SettingItems)
{
    /// <summary>
    ///     Gets the module-qualified group name used in the page and URI fragment.
    /// </summary>
    public string Name => ModuleNameTools.GetTypeModuleName(Type);
}
