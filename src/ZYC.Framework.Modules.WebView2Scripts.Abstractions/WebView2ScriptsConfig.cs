using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.Framework.Abstractions.Config.Attributes;

namespace ZYC.Framework.Modules.WebView2Scripts.Abstractions;

/// <summary>
///     Configuration for the WebView2 scripts module.
/// </summary>
public class WebView2ScriptsConfig : IConfig
{
    /// <summary>
    ///     Gets or sets the folder that holds the script files (<c>*.js</c>, top level only).
    /// </summary>
    /// <remarks>
    ///     Empty means the module's folder in the data directory, <c>data/WebView2Scripts</c>, which Reset All does
    ///     not touch. A relative path is resolved against the application root directory. Changes take effect after a
    ///     restart.
    /// </remarks>
    public string ScriptsDirectory { get; set; } = "";

    /// <summary>
    ///     Gets or sets a value indicating whether a page is reloaded when a script that acts on it is added,
    ///     changed, enabled, disabled or removed.
    /// </summary>
    public bool ReloadMatchingPagesOnChange { get; set; } = true;

    /// <summary>
    ///     Gets or sets the file names of the disabled scripts. Scripts not listed here are enabled.
    /// </summary>
    [Hidden]
    public string[] DisabledScripts { get; set; } = [];
}
