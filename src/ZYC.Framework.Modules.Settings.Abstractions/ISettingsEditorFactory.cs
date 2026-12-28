using ZYC.CoreToolkit.Abstractions.Settings;

namespace ZYC.Framework.Modules.Settings.Abstractions;

/// <summary>
///     Creates independent editors for caller-selected configurations.
/// </summary>
public interface ISettingsEditorFactory
{
    /// <summary>
    ///     Creates an editor for the supplied instances. The caller selects the configuration
    ///     types to include. The editor skips hidden properties on each instance.
    /// </summary>
    /// <param name="configs">The configuration instances to edit.</param>
    /// <returns>An editor that the caller disposes when the page closes.</returns>
    ISettingsEditor Create(IConfig[] configs);

    /// <summary>
    ///     Creates a view that owns its editor and reports changes to the page URI.
    /// </summary>
    /// <param name="configs">The configuration instances selected by the host page.</param>
    /// <param name="baseUri">The page URI without a query or fragment.</param>
    /// <param name="updateUriAsync">Updates the owning tab when the filter or current group changes.</param>
    /// <returns>A view that the caller disposes when the page closes.</returns>
    ISettingsEditorView CreateView(IConfig[] configs, Uri baseUri, Func<Uri, Task> updateUriAsync);
}
