using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.Framework.Abstractions.Config.Attributes;

namespace ZYC.Framework.Modules.ChromeExtensions.Abstractions;

/// <summary>
///     Configures where the extension package manager finds Chrome Web Store extension packages.
///     Installed packages and their records are business data in the module's data folder, not configuration.
/// </summary>
[Hidden]
public class ChromeExtensionManagerConfig : IConfig
{
    /// <summary>
    ///     No longer used: installed extension records are kept in the module's data folder and returned by
    ///     <see cref="IChromeExtensionPackageManager.GetInstalledExtensions" />.
    /// </summary>
    [Obsolete("Installed extension records are kept in the module's data folder. Use IChromeExtensionPackageManager.GetInstalledExtensions().")]
    public ChromeInstalledExtension[] InstalledExtensions { get; set; } = [];

    /// <summary>
    ///     Gets or sets the Chrome Web Store home URL used by the extension store browser.
    /// </summary>
    public string StoreHomeUri { get; set; } = "https://chromewebstore.google.com/";

    /// <summary>
    ///     Gets or sets the Google Chrome extension update service URI template
    ///     used to retrieve CRX packages by extension ID.
    ///     The <c>{0}</c> placeholder is replaced with the extension ID.
    /// </summary>
    public string UpdateServiceUri { get; set; } =
        "https://clients2.google.com/service/update2/crx?response=updatecheck&prodversion=120.0.0.0&acceptformat=crx2,crx3&x=id%3D{0}%26uc";
}