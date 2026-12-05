using Microsoft.Extensions.Logging;

namespace ZYC.Framework.Abstractions.Notification.Toast;

/// <summary>
///     Provides extension members for <see cref="IToastManager" />.
/// </summary>
public static class ToastManagerExtensions
{
    extension(IToastManager toastManager)
    {
        /// <summary>
        ///     Logs an exception and displays it as a toast notification.
        /// </summary>
        /// <param name="exception">The exception to report.</param>
        /// <param name="logger">The logger that records the exception.</param>
        public void PromptException(Exception exception, IAppLogger logger)
        {
            logger.Error(exception);
            toastManager.PromptException(exception);
        }

        /// <summary>
        ///     Logs an exception and displays it as a toast notification.
        /// </summary>
        /// <param name="exception">The exception to report.</param>
        /// <param name="logger">The logger that records the exception.</param>
        public void PromptException(Exception exception, ILogger logger)
        {
            logger.Error(exception);
            toastManager.PromptException(exception);
        }
    }
}
