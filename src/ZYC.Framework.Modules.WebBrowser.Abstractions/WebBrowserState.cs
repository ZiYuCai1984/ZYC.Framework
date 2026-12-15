using PropertyChanged;
using ZYC.CoreToolkit.Abstractions.Settings;

namespace ZYC.Framework.Modules.WebBrowser.Abstractions;

/// <summary>
///     Persisted state of the web browser module.
/// </summary>
[AddINotifyPropertyChangedInterface]
public class WebBrowserState : IState
{
    /// <summary>
    ///     Gets or sets the <see cref="WebBrowserConfig.StartupUri" /> that <see cref="Icon" /> belongs to.
    ///     The icon is reset when this no longer matches the configured home page.
    /// </summary>
    public string StartupUri { get; set; } = "";

    /// <summary>
    ///     Gets or sets the icon shown on the web browser main menu item: the Base64-encoded favicon captured
    ///     the last time the home page was opened, or <see cref="WebBrowserModuleConstants.MenuIcon" /> until then.
    /// </summary>
    public string Icon { get; set; } = WebBrowserModuleConstants.MenuIcon;
}
