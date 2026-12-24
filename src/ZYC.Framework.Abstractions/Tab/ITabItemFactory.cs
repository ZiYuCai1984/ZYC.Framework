namespace ZYC.Framework.Abstractions.Tab;

/// <summary>
///     Defines a factory responsible for identifying and creating instances of tab items based on URIs.
/// </summary>
public interface ITabItemFactory
{
    /// <summary>
    ///     Gets the default reuse policy for external navigation across all workspaces.
    ///     A single-instance factory reuses its open tab regardless of the requested URI.
    ///     A multi-instance factory creates a new tab unless <see cref="CanReuse" /> selects an existing one.
    /// </summary>
    bool IsSingle { get; }

    /// <summary>
    ///     Gets the priority of this factory.
    ///     When multiple factories match the same URI, the one with the highest priority is selected.
    /// </summary>
    int Priority { get; }

    /// <summary>
    ///     Determines whether an open tab owned by this factory can handle the requested navigation.
    ///     The default implementation returns <see cref="IsSingle" />.
    /// </summary>
    /// <param name="instance">An open tab owned by this factory, with its current URI.</param>
    /// <param name="uri">The requested URI.</param>
    /// <returns>True to reuse the tab, or false to continue looking for a match.</returns>
    bool CanReuse(ITabItemInstance instance, Uri uri)
    {
        return IsSingle;
    }

    /// <summary>
    ///     Asynchronously creates a new <see cref="ITabItemInstance" /> using the provided creation context.
    /// </summary>
    /// <param name="context">Contextual information required to initialize the tab item.</param>
    /// <returns>A new instance of <see cref="ITabItemInstance" />.</returns>
    Task<ITabItemInstance> CreateTabItemInstanceAsync(TabItemCreationContext context);

    /// <summary>
    ///     Asynchronously determines whether this factory can handle the specified URI.
    /// </summary>
    /// <param name="uri">The URI to check.</param>
    /// <returns><c>true</c> if this factory can handle the URI; otherwise, <c>false</c>.</returns>
    Task<bool> CheckUriMatchedAsync(Uri uri);
}