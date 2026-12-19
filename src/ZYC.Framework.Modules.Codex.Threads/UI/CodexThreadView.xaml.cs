using System.ComponentModel;
using System.IO;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Conversation;

namespace ZYC.Framework.Modules.Codex.Threads.UI;

[Register]
internal partial class CodexThreadView : IDisposable
{
    public CodexThreadView(
        CodexThreadTabItem codexThreadTabItem,
        CodexThreadListView codexThreadListView,
        CodexThreadPageState codexThreadPageState,
        CodexThreadConversation codexThreadConversation,
        IToastManager toastManager,
        ILogger<CodexThreadView> logger)
    {
        CodexThreadTabItem = codexThreadTabItem;
        CodexThreadPageState = codexThreadPageState;

        CodexThreadListView = codexThreadListView;
        CodexThreadListView.DisposeWith(CompositeDisposable);

        CodexThreadConversation = codexThreadConversation;
        CodexThreadConversation.DisposeWith(CompositeDisposable);
        CodexThreadConversation.PropertyChanged += OnCodexThreadConversationPropertyChanged;

        ToastManager = toastManager;
        Logger = logger;

        InitializeComponent();

        ThreadSplitView.LeftContent = CodexThreadListView;
        this.OnFirstLoaded(OnCodexThreadViewFirstLoaded).DisposeWith(CompositeDisposable);
    }

    public CodexThreadTabItem CodexThreadTabItem { get; }

    public CodexThreadPageState CodexThreadPageState { get; }

    public CodexThreadConversation CodexThreadConversation { get; }

    private CodexThreadListView CodexThreadListView { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexThreadView> Logger { get; }

    private CancellationTokenSource CancellationTokenSource { get; } = new();

    private CompositeDisposable CompositeDisposable { get; } = new();

    // Starts true so the view opens at the latest entry.
    private bool IsFollowingEnd { get; set; } = true;

    public void Dispose()
    {
        CancellationTokenSource.Cancel();
        CancellationTokenSource.Dispose();

        CompositeDisposable.Dispose();
    }

    private async void OnCodexThreadViewFirstLoaded()
    {
        try
        {
            await CodexThreadConversation.LoadAsync(CodexThreadTabItem.ThreadId, CancellationTokenSource.Token);
        }
        catch (OperationCanceledException)
        {
        }
        catch (FileNotFoundException ex) when (ex.FileName == "codex.exe")
        {
            ToastManager.PromptMessage(ToastMessage.Warn(ex.Message, false));
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void OnCodexThreadConversationPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CodexThreadConversation.Title) && CodexThreadConversation.Title is { } title)
        {
            CodexThreadTabItem.SetTitle(title);
        }
    }

    /// <summary>
    ///     Keeps the end in view while the user is there. Virtualized entries change the extent as they are measured,
    ///     so this follows every growth instead of scrolling to the end once.
    /// </summary>
    private void OnItemsScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        // The output and diff boxes inside entries raise this too.
        if (e.OriginalSource is not ScrollViewer viewer || viewer.TemplatedParent != ItemsList)
        {
            return;
        }

        var isAtEnd = viewer.VerticalOffset >= viewer.ScrollableHeight - 1;
        if (e.VerticalChange < 0 || isAtEnd)
        {
            IsFollowingEnd = isAtEnd;
        }
        else if (IsFollowingEnd)
        {
            viewer.ScrollToBottom();
        }
    }

    /// <summary>
    ///     A Markdown viewer scrolls its own document and would swallow the wheel even when it has nothing to scroll,
    ///     so the wheel is passed on to the conversation list.
    /// </summary>
    private void OnMarkdownPreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (e.Handled || VisualTreeHelper.GetParent((DependencyObject)sender) is not UIElement parent)
        {
            return;
        }

        e.Handled = true;
        parent.RaiseEvent(new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
        {
            RoutedEvent = MouseWheelEvent,
            Source = sender
        });
    }
}
