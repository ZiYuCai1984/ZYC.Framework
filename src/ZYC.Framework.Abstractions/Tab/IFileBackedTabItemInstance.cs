namespace ZYC.Framework.Abstractions.Tab;

/// <summary>
///     Exposes the file associated with a tab.
/// </summary>
public interface IFileBackedTabItemInstance : ITabItemInstance
{
    /// <summary>
    ///     Gets the absolute file URI of the current document. Defaults to the tab's current URI.
    ///     Tabs that use an application route provide their own document URI.
    /// </summary>
    Uri DocumentUri => TabReference.Uri;
}
