using System.ComponentModel;

namespace ZYC.Framework.Modules.Settings.Abstractions;

/// <summary>
///     Hosts one settings editor with search and group navigation.
///     The page supplies a value control template keyed by <see cref="ISettingEditorItem"/>.
/// </summary>
public interface ISettingsEditorView : INotifyPropertyChanged, IDisposable
{
    /// <summary>Gets the visual content for the host page.</summary>
    object View { get; }

    /// <summary>Gets or sets the text in the page's search box.</summary>
    string FilterText { get; set; }

    /// <summary>Applies the search query and scrolls to the requested group.</summary>
    /// <param name="uri">The page URI with an optional query and fragment.</param>
    /// <returns>A task that completes when the resolved URI has been reported.</returns>
    Task NavigateAsync(Uri uri);

    /// <summary>Clears the filter and scrolls to the given configuration.</summary>
    /// <param name="configType">The configuration type to show.</param>
    void BringIntoView(Type configType);
}
