namespace ZYC.Framework.Abstractions.Tab;

/// <summary>
///     Optional capability for navigating within an existing tab instance.
/// </summary>
public interface INavigableTabItemInstance : ITabItemInstance
{
    /// <summary>
    ///     Gets whether the entire URI represents the state of one view. The tab manager
    ///     persists that state without adding navigation history and forwards every request,
    ///     even when the requested URI matches the current one.
    /// </summary>
    bool TracksViewStateInUri => false;

    /// <summary>
    ///     Gets whether the fragment tracks the current position within the page.
    ///     Reporting a position change does not add a history entry. Explicit navigation
    ///     to the same fragment still asks the tab to return to that position.
    /// </summary>
    bool TracksPositionInFragment => false;

    /// <summary>
    ///     Submits navigation to this tab without creating another tab or changing focus.
    ///     After its content changes URI, update the tab reference and call
    ///     <see cref="ITabManager.NotifyUriChangedAsync" />.
    /// </summary>
    /// <remarks>
    ///     The tab manager also calls this when a single-instance factory reuses the tab for a URI that differs
    ///     from the one in <see cref="ITabItemInstance.TabReference" />, such as one with a query that selects an
    ///     item. It forwards repeated requests for <see cref="TracksViewStateInUri" /> tabs and repeated
    ///     fragment requests when <see cref="TracksPositionInFragment" /> is true.
    ///     There it ignores the result and logs exceptions instead of replacing the tab.
    /// </remarks>
    /// <param name="uri">The requested absolute URI.</param>
    /// <returns>
    ///     True when the request is accepted, without waiting for content to finish loading;
    ///     false only when this tab cannot handle the URI, with no navigation side effects.
    ///     Failures and cancellation must throw rather than return false.
    /// </returns>
    Task<bool> TryNavigateAsync(Uri uri);
}
