using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.Framework.Abstractions.Config.Attributes;

namespace ZYC.Framework.Modules.ModuleManager.Abstractions;

/// <summary>
///     Tracks installed NuGet modules
/// </summary>
//!WARNING Must not be reset. Startup loads NuGet modules from nuget.module.assets.json, not from this state.
// Resetting it alone leaves the modules loaded but shown as not installed, so they cannot be uninstalled,
// and the next install rebuilds the assets file from the empty list, silently dropping them.
[SkipReset]
public class NuGetModuleState : IState
{
    /// <summary>
    ///     Gets or sets the installed modules tracked by the manifest.
    /// </summary>
    public InstalledNuGetModule[] InstalledModules { get; set; } = [];
}