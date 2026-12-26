using System.Globalization;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads;

[Register]
internal class CodexRecentThreadMainMenuItem : MainMenuItem
{
    private const int MaxTitleLength = 60;

    public CodexRecentThreadMainMenuItem(
        int index,
        CodexRecentThread codexRecentThread,
        Lazy<ITabManager> tabManager,
        IToastManager toastManager,
        ILogger<CodexRecentThreadMainMenuItem> logger)
    {
        // Truncate by text elements to avoid splitting an emoji sequence or a letter from its combining marks.
        var title = new StringInfo(codexRecentThread.Title);
        var displayTitle = title.LengthInTextElements > MaxTitleLength
            ? title.SubstringByTextElements(0, MaxTitleLength) + "…"
            : codexRecentThread.Title;

        Info = new MenuItemInfo
        {
            Title = $"{index + 1}.   {displayTitle}",
            Localization = false
        };

        Command = new RelayCommand(_ => true, async _ =>
        {
            try
            {
                await tabManager.Value.NavigateAsync(CodexModuleConstants.CreateThreadUri(codexRecentThread.ThreadId));
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                toastManager.PromptException(ex, logger);
            }
        });
    }
}