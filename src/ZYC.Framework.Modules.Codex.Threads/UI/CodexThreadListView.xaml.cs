using System.Collections.ObjectModel;
using System.IO;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Abstractions.Event;

namespace ZYC.Framework.Modules.Codex.Threads.UI;

/// <summary>Working directories and their threads. Shared by the home and thread views.</summary>
[RegisterAs(typeof(ICodexThreadListView), typeof(CodexThreadListView))]
internal partial class CodexThreadListView : ICodexThreadListView
{
    public CodexThreadListView(
        ICodexSession codexSession,
        ITabManager tabManager,
        IEventAggregator eventAggregator,
        IToastManager toastManager,
        ILogger<CodexThreadListView> logger)
    {
        CodexSession = codexSession;
        TabManager = tabManager;
        EventAggregator = eventAggregator;
        ToastManager = toastManager;
        Logger = logger;

        InitializeComponent();
        this.OnFirstLoaded(OnCodexThreadListViewFirstLoaded).DisposeWith(CompositeDisposable);
        EventAggregator.Subscribe<CodexThreadStartedEvent>(OnCodexThreadStarted, true)
            .DisposeWith(CompositeDisposable);
    }

    private ICodexSession CodexSession { get; }

    private ITabManager TabManager { get; }

    private IEventAggregator EventAggregator { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexThreadListView> Logger { get; }

    private CancellationTokenSource CancellationTokenSource { get; } = new();

    private CompositeDisposable CompositeDisposable { get; } = new();

    private bool IsRefreshing { get; set; }

    private HashSet<string> CollapsedDirectories { get; } = new(StringComparer.OrdinalIgnoreCase);

    private CodexThreadSummary[] Threads { get; set; } = [];

    private ObservableCollection<object> Rows { get; set; } = [];

    public void Dispose()
    {
        CancellationTokenSource.Cancel();
        CancellationTokenSource.Dispose();

        CompositeDisposable.Dispose();
    }

    /// <summary>Reloads the threads. Failures are reported here.</summary>
    public Task RefreshAsync()
    {
        return RunAsync(RefreshCoreAsync);
    }

    private async void OnCodexThreadListViewFirstLoaded()
    {
        await RefreshAsync();
    }

    private async void OnRefreshClick(object sender, RoutedEventArgs e)
    {
        await RefreshAsync();
    }

    private async void OnCodexThreadStarted(CodexThreadStartedEvent codexThreadStartedEvent)
    {
        await RefreshAsync();
    }

    private async Task RefreshCoreAsync()
    {
        if (IsRefreshing)
        {
            return;
        }

        IsRefreshing = true;
        RefreshButton.IsEnabled = false;
        try
        {
            await foreach (var threads in CodexSession.ListThreadsAsync(CancellationTokenSource.Token))
            {
                Threads = threads;
                ShowRows(RowsList.SelectedItem);
            }
        }
        finally
        {
            IsRefreshing = false;
            RefreshButton.IsEnabled = true;
        }
    }

    private void ShowRows(object? selectedRow)
    {
        var directories = Threads.OrderByDescending(thread => thread.UpdatedAt)
            .GroupBy(thread => thread.WorkingDirectory, StringComparer.OrdinalIgnoreCase)
            .Select(group => CreateDirectoryRow(group.Key, group.ToArray()))
            .ToArray();

        var rows = new List<object>();
        foreach (var directory in directories)
        {
            rows.Add(directory);
            if (directory.IsExpanded)
            {
                rows.AddRange(directory.Threads);
            }
        }

        var hadFocus = RowsList.IsKeyboardFocusWithin;
        Rows = new ObservableCollection<object>(rows);
        RowsList.ItemsSource = Rows;

        if (Rows.FirstOrDefault(row => IsSameRow(row, selectedRow)) is { } selected)
        {
            SelectRow(selected, hadFocus);
        }
        else if (hadFocus)
        {
            RowsList.Focus();
        }
    }

    private CodexDirectoryRow CreateDirectoryRow(string workingDirectory, CodexThreadSummary[] threads)
    {
        return new CodexDirectoryRow(workingDirectory, threads, !CollapsedDirectories.Contains(workingDirectory));
    }

    private static bool IsSameRow(object row, object? selectedRow)
    {
        return (row, selectedRow) switch
        {
            (CodexDirectoryRow directory, CodexDirectoryRow selected) => string.Equals(directory.WorkingDirectory,
                selected.WorkingDirectory, StringComparison.OrdinalIgnoreCase),
            (CodexThreadSummary thread, CodexThreadSummary selected) => thread.Id == selected.Id,
            _ => false
        };
    }

    private CodexDirectoryRow? FindDirectoryRow(string workingDirectory)
    {
        return Rows.OfType<CodexDirectoryRow>().FirstOrDefault(directory =>
            string.Equals(directory.WorkingDirectory, workingDirectory, StringComparison.OrdinalIgnoreCase));
    }

    private void SelectRow(object row, bool focus)
    {
        RowsList.SelectedItem = row;
        RowsList.ScrollIntoView(row);
        if (focus)
        {
            RowsList.UpdateLayout();
            (RowsList.ItemContainerGenerator.ContainerFromItem(row) as ListBoxItem)?.Focus();
        }
    }

    private void SetExpanded(CodexDirectoryRow directory, bool isExpanded)
    {
        if (directory.IsExpanded == isExpanded)
        {
            return;
        }

        directory.IsExpanded = isExpanded;

        // Thread rows always follow their directory row, so they can be inserted or removed in place.
        var index = Rows.IndexOf(directory) + 1;
        if (isExpanded)
        {
            CollapsedDirectories.Remove(directory.WorkingDirectory);
            foreach (var thread in directory.Threads)
            {
                Rows.Insert(index++, thread);
            }
        }
        else
        {
            CollapsedDirectories.Add(directory.WorkingDirectory);
            for (var i = 0; i < directory.Threads.Length; i++)
            {
                Rows.RemoveAt(index);
            }
        }
    }

    private async void OnRowClick(object sender, MouseButtonEventArgs e)
    {
        switch (((ListBoxItem)sender).DataContext)
        {
            case CodexDirectoryRow directory:
                RequestNewThread(directory);
                break;
            case CodexThreadSummary thread:
                await OpenThreadAsync(thread);
                break;
        }
    }

    private void OnExpandClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: CodexDirectoryRow directory })
        {
            SetExpanded(directory, !directory.IsExpanded);
        }
    }

    //private async void OnRowKeyDown(object sender, KeyEventArgs e)
    //{
    //    //TODO-zyc Pending review CodexThreadListView.OnRowKeyDown

    //    if (e.OriginalSource is not ListBoxItem { DataContext: var row })
    //    {
    //        return;
    //    }

    //    switch (e.Key, row)
    //    {
    //        case (Key.Enter, CodexThreadSummary thread):
    //            e.Handled = true;
    //            await OpenThreadAsync(thread);
    //            break;
    //        case (Key.Enter, CodexDirectoryRow directory):
    //            e.Handled = true;
    //            SetExpanded(directory, !directory.IsExpanded);
    //            break;
    //        case (Key.Left, CodexDirectoryRow directory):
    //            e.Handled = true;
    //            SetExpanded(directory, false);
    //            break;
    //        case (Key.Left, CodexThreadSummary thread) when FindDirectoryRow(thread.WorkingDirectory) is { } directory:
    //            e.Handled = true;
    //            SelectRow(directory, true);
    //            break;
    //        case (Key.Right, CodexDirectoryRow { IsExpanded: false } directory):
    //            e.Handled = true;
    //            SetExpanded(directory, true);
    //            break;
    //        case (Key.Right, CodexDirectoryRow { ThreadCount: > 0 } directory):
    //            e.Handled = true;
    //            SelectRow(directory.Threads[0], true);
    //            break;
    //    }
    //}

    private void RequestNewThread(CodexDirectoryRow directory)
    {
        EventAggregator.Publish(new CodexNewThreadRequestedEvent(directory.WorkingDirectory));
    }

    private Task OpenThreadAsync(CodexThreadSummary thread)
    {
        return RunAsync(() => TabManager.NavigateAsync(CodexThreadsModuleConstants.CreateThreadUri(thread.Id)));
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
}