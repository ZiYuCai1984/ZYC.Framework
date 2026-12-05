namespace ZYC.Framework.Abstractions.BusyWindow;

/// <summary>
///     Provides extension members for <see cref="IAppBusyWindow" />.
/// </summary>
public static class AppBusyWindowExtensions
{
    extension(IAppBusyWindow appBusyWindow)
    {
        /// <summary>
        ///     Shows the busy window with an indeterminate progress bar while <paramref name="action" /> runs,
        ///     and closes it when the action completes or throws.
        /// </summary>
        /// <param name="title">The title shown in the busy window.</param>
        /// <param name="action">The work to run.</param>
        /// <returns>A task that completes when <paramref name="action" /> completes.</returns>
        public async Task RunAsync(string title, Func<Task> action)
        {
            using var handler = appBusyWindow.Enqueue();
            handler.Title = title;
            handler.ShowProgress = true;
            handler.IsProgressIndeterminate = true;

            await action();
        }
    }
}
