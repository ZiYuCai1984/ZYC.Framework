using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Autofac;
using Microsoft.Extensions.Logging;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Commands;
using ZYC.Framework.Modules.Codex.Threads.Conversation;
using ZYC.MdXaml;

namespace ZYC.Framework.Modules.Codex.Threads.UI;

[Register]
internal partial class CodexThreadView : IDisposable
{
    public CodexThreadView(
        ILifetimeScope lifetimeScope,
        CodexThreadTabItem codexThreadTabItem,
        CodexThreadListView codexThreadListView,
        CodexThreadPageState codexThreadPageState,
        CodexThreadConversation codexThreadConversation,
        ICodexSession codexSession,
        ITabManager tabManager,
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

        // The commands hold this page's conversation, so each page creates its own instead of sharing one.
        var conversationParameter = new TypedParameter(typeof(CodexThreadConversation), CodexThreadConversation);
        CodexSendTurnCommand = lifetimeScope.Resolve<CodexSendTurnCommand>(conversationParameter);
        CodexSendTurnCommand.DisposeWith(CompositeDisposable);
        CodexInterruptTurnCommand = lifetimeScope.Resolve<CodexInterruptTurnCommand>(conversationParameter);
        CodexInterruptTurnCommand.DisposeWith(CompositeDisposable);

        CodexSession = codexSession;
        TabManager = tabManager;
        ToastManager = toastManager;
        Logger = logger;

        InitializeComponent();

        ThreadSplitView.LeftContent = CodexThreadListView;

        this.OnFirstLoaded(OnCodexThreadViewFirstLoaded).DisposeWith(CompositeDisposable);

        CodexSendTurnCommand.ObserveProperty(nameof(CodexSendTurnCommand.IsExecuting))
            .Subscribe(OnSendTurnExecutingChanged)
            .DisposeWith(CompositeDisposable);
    }

    public CodexThreadTabItem CodexThreadTabItem { get; }

    public CodexThreadPageState CodexThreadPageState { get; }

    public CodexThreadConversation CodexThreadConversation { get; }

    public CodexSendTurnCommand CodexSendTurnCommand { get; }

    public CodexInterruptTurnCommand CodexInterruptTurnCommand { get; }

    private CodexThreadListView CodexThreadListView { get; }

    private ICodexSession CodexSession { get; }

    private ITabManager TabManager { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexThreadView> Logger { get; }

    private CancellationTokenSource CancellationTokenSource { get; } = new();

    private CompositeDisposable CompositeDisposable { get; } = new();

    // Starts true so the view opens at the latest entry.
    private bool IsFollowingEnd { get; set; } = true;

    // Set while the combo boxes are made to show the conversation's model and effort, so the selection changes
    // this causes are not written back to it.
    private bool IsSyncingModelSelection { get; set; }

    public void Dispose()
    {
        CancellationTokenSource.Cancel();
        CancellationTokenSource.Dispose();

        CompositeDisposable.Dispose();
    }

    private async void OnCodexThreadViewFirstLoaded()
    {
        await RunAsync(() => CodexThreadConversation.LoadAsync(CodexThreadTabItem.ThreadId,
            CancellationTokenSource.Token));
        await RunAsync(LoadModelsAsync);
    }

    private async Task LoadModelsAsync()
    {
        ModelComboBox.ItemsSource = await CodexSession.ListModelsAsync(CancellationTokenSource.Token);
        SyncModelSelection();
    }

    private void OnCodexThreadConversationPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(CodexThreadConversation.Title) when CodexThreadConversation.Title is { } title:
                CodexThreadTabItem.SetTitle(title);
                break;

            case nameof(CodexThreadConversation.Model):
            case nameof(CodexThreadConversation.ReasoningEffort):
                SyncModelSelection();
                break;
        }
    }

    /// <summary>Shows the conversation's model and effort; an unknown or unlisted one shows no selection.</summary>
    private void SyncModelSelection()
    {
        IsSyncingModelSelection = true;
        try
        {
            var model = (ModelComboBox.ItemsSource as Model[])?
                .FirstOrDefault(option => option.Model2 == CodexThreadConversation.Model);
            ModelComboBox.SelectedItem = model;

            var efforts = model?.SupportedReasoningEfforts ?? [];
            EffortComboBox.ItemsSource = efforts;
            EffortComboBox.SelectedItem =
                efforts.FirstOrDefault(option => option.ReasoningEffort == CodexThreadConversation.ReasoningEffort);
        }
        finally
        {
            IsSyncingModelSelection = false;
        }
    }

    private void OnModelSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsSyncingModelSelection || ModelComboBox.SelectedItem is not Model model)
        {
            return;
        }

        // The model goes first: each change re-syncs both boxes, and an effort written first would show the old model.
        CodexThreadConversation.Model = model.Model2;

        // Keep the effort when the new model supports it.
        var efforts = model.SupportedReasoningEfforts;
        if (efforts.All(option => option.ReasoningEffort != CodexThreadConversation.ReasoningEffort))
        {
            CodexThreadConversation.ReasoningEffort = model.DefaultReasoningEffort;
        }
    }

    private void OnEffortSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsSyncingModelSelection || EffortComboBox.SelectedItem is not ReasoningEffortOption option)
        {
            return;
        }

        CodexThreadConversation.ReasoningEffort = option.ReasoningEffort;
    }

    private void OnSendTurnExecutingChanged(CodexSendTurnCommand command)
    {
        if (command.IsExecuting)
        {
            // Follow the new turn from its first entry, even when the user had scrolled up.
            IsFollowingEnd = true;
        }
    }

    private async Task RunAsync(Func<Task> action)
    {
        try
        {
            await action();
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

    private async void OnMarkdownLinkExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        e.Handled = true;
        if (e.Parameter is string link && !string.IsNullOrWhiteSpace(link))
        {
            await RunAsync(() => OpenMarkdownLinkAsync((MarkdownScrollViewer)sender, link.Trim()));
        }
    }

    private async Task OpenMarkdownLinkAsync(MarkdownScrollViewer viewer, string link)
    {
        if (link.StartsWith('#'))
        {
            // Reset the fragment so the same anchor can be followed again after scrolling away.
            viewer.Fragment = string.Empty;
            viewer.Fragment = Uri.UnescapeDataString(link);
            return;
        }

        var uri = ResolveMarkdownLink(link);
        if (uri?.Scheme is "http" or "https")
        {
            using var process = Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
        }
        else if (uri is { IsFile: true })
        {
            await TabManager.NavigateAsync(uri);
        }
    }

    private Uri? ResolveMarkdownLink(string link)
    {
        if (link.StartsWith('/') && UriTools.LooksLikeWindowsPath(link[1..]))
        {
            link = link[1..];
        }

        if (!Path.IsPathFullyQualified(link) && Uri.TryCreate(link, UriKind.Absolute, out var uri))
        {
            return uri;
        }

        // A Uri constructed from a Windows path treats '#' as part of the file name.
        var hash = link.IndexOf('#');
        var path = Uri.UnescapeDataString(hash < 0 ? link : link[..hash]);
        if (!Path.IsPathFullyQualified(path))
        {
            if (CodexThreadConversation.WorkingDirectory is not { } directory)
            {
                return null;
            }

            path = Path.GetFullPath(path, directory);
        }

        var fileUri = new Uri(path);
        return hash < 0 ? fileUri : new Uri(fileUri.AbsoluteUri + link[hash..]);
    }

    private void OnActivityClick(object sender, RoutedEventArgs e)
    {
        // Keep the header in view when opening a long group at the bottom of the thread.
        if (sender is ToggleButton { IsChecked: true })
        {
            IsFollowingEnd = false;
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
    ///     Markdown viewers and user message boxes scroll their own content and would swallow the wheel even when they
    ///     have nothing to scroll, so the wheel is passed on to the conversation list.
    /// </summary>
    private void OnEntryPreviewMouseWheel(object sender, MouseWheelEventArgs e)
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
