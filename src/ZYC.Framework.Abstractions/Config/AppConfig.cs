using PropertyChanged;
using ZYC.CoreToolkit.Abstractions.Settings;

namespace ZYC.Framework.Abstractions.Config;

/// <summary>
///     Represents the global configuration for the application.
/// </summary>
[AddINotifyPropertyChangedInterface]
public class AppConfig : IConfig
{
    /// <summary>
    ///     Gets or sets the title of the application window.
    /// </summary>
    public string Title { get; set; } = ProductInfo.ProductName;

    /// <summary>
    ///     Gets or sets the path of an <c>.ico</c> file that overrides the application icon
    ///     (main window, taskbar, tray icon, dialogs and desktop shortcut).
    ///     A relative path is resolved against the application root directory (the folder that contains <c>settings</c>).
    ///     When empty, the icon embedded in the executable is used. Changes take effect after restart.
    /// </summary>
    public string? IconPath { get; set; } = "";

    /// <summary>
    ///     Gets or sets the minimum width of the main window.
    /// </summary>
    public int MinWidth { get; set; } = 800;

    /// <summary>
    ///     Gets or sets the minimum height of the main window.
    /// </summary>
    public int MinHeight { get; set; } = 600;

    /// <summary>
    ///     Gets or sets a value indicating whether global exceptions should be handled by the framework.
    /// </summary>
    public bool HandleGlobalException { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the application runs in debug mode.
    /// </summary>
    public bool DebugMode { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether a desktop shortcut should be created.
    /// </summary>
    public bool DesktopShortcut { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the application should start automatically at system startup.
    /// </summary>
    public bool StartAtBoot { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the application window should appear in the taskbar.
    /// </summary>
    public bool ShowInTaskbar { get; set; } = true;

    /// <summary>
    ///     Gets or sets whether left clicks display fireworks in WPF windows.
    /// </summary>
    public bool EnableClickFireworks { get; set; } = true;

    /// <summary>
    ///     Gets or sets the window corner preference used by the application.
    /// </summary>
    public CornerPreference CornerPreference { get; set; } = CornerPreference.DoNotRound;

    /// <summary>
    ///     Gets or sets a value indicating whether module load errors should be suppressed.
    ///     When set to true, errors will be caught or ignored rather than throwing an exception.
    /// </summary>
    public bool SuppressModuleLoadError { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the application's URI scheme should be associated with this application.
    /// </summary>
    public bool AssociateUriScheme { get; set; }
}