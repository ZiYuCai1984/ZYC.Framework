using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.UI;

[Register]
internal partial class CodexHomeView
{
    public CodexHomeView(
        CodexClient codexClient,
        ITabManager tabManager,
        IToastManager toastManager,
        ILogger<CodexHomeView> logger)
    {
        CodexClient = codexClient;
        TabManager = tabManager;
        ToastManager = toastManager;
        Logger = logger;
    }

    private CodexClient CodexClient { get; }

    private ITabManager TabManager { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexHomeView> Logger { get; }

    private CancellationTokenSource CancellationTokenSource { get; } = new();

    private HashSet<string> OtherFolders { get; } = new(StringComparer.OrdinalIgnoreCase);

    private HashSet<string> CollapsedDirectories { get; } = new(StringComparer.OrdinalIgnoreCase);

    private IReadOnlyCollection<CodexThreadSummary> Threads { get; set; } = [];

    private ObservableCollection<object> Rows { get; set; } = [];

    private string? SelectedDirectory => RowsList.SelectedItem switch
    {
        CodexDirectoryRow directory => directory.WorkingDirectory,
        CodexThreadSummary thread => thread.WorkingDirectory,
        _ => null
    };

    public override void Dispose()
    {
        CancellationTokenSource.Cancel();
        CancellationTokenSource.Dispose();
        base.Dispose();
    }

    protected override async void InternalOnLoaded()
    {
        base.InternalOnLoaded();
        await RunAsync(RefreshAsync);
    }

    private async void OnRefreshClick(object sender, RoutedEventArgs e)
    {
        await RunAsync(RefreshAsync);
    }

    private async Task RefreshAsync()
    {
        RefreshButton.IsEnabled = false;
        try
        {
            await foreach (var threads in CodexClient.ListThreadsAsync(CancellationTokenSource.Token))
            {
                Threads = threads;
                ShowRows(RowsList.SelectedItem);
            }
        }
        finally
        {
            RefreshButton.IsEnabled = true;
        }
    }

    private void ShowRows(object? selectedRow)
    {
        var directories = Threads.OrderByDescending(thread => thread.UpdatedAt)
            .GroupBy(thread => thread.WorkingDirectory, StringComparer.OrdinalIgnoreCase)
            .Select(group => CreateDirectoryRow(group.Key, group.ToArray()))
            .ToList();

        foreach (var folder in OtherFolders.Except(directories.Select(directory => directory.WorkingDirectory),
                     StringComparer.OrdinalIgnoreCase))
        {
            directories.Add(CreateDirectoryRow(folder, []));
        }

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
            for (var i = 0; i < directory.Threads.Count; i++)
            {
                Rows.RemoveAt(index);
            }
        }
    }

    private async void OnRowClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is not DependencyObject source ||
            ItemsControl.ContainerFromElement(RowsList, source) is not ListBoxItem container ||
            (source is Visual && VisualTreeTools.FindParent<ButtonBase>(source) != null))
        {
            return;
        }

        switch (container.DataContext)
        {
            case CodexDirectoryRow directory:
                SetExpanded(directory, !directory.IsExpanded);
                break;
            case CodexThreadSummary thread:
                await OpenThreadAsync(thread);
                break;
        }
    }

    private async void OnRowKeyDown(object sender, KeyEventArgs e)
    {
        if (e.OriginalSource is not ListBoxItem { DataContext: var row })
        {
            return;
        }

        switch (e.Key, row)
        {
            case (Key.Enter, CodexThreadSummary thread):
                e.Handled = true;
                await OpenThreadAsync(thread);
                break;
            case (Key.Enter, CodexDirectoryRow directory):
                e.Handled = true;
                SetExpanded(directory, !directory.IsExpanded);
                break;
            case (Key.Left, CodexDirectoryRow directory):
                e.Handled = true;
                SetExpanded(directory, false);
                break;
            case (Key.Left, CodexThreadSummary thread) when FindDirectoryRow(thread.WorkingDirectory) is { } directory:
                e.Handled = true;
                SelectRow(directory, true);
                break;
            case (Key.Right, CodexDirectoryRow { IsExpanded: false } directory):
                e.Handled = true;
                SetExpanded(directory, true);
                break;
            case (Key.Right, CodexDirectoryRow { ThreadCount: > 0 } directory):
                e.Handled = true;
                SelectRow(directory.Threads[0], true);
                break;
        }
    }

    private async void OnOpenFolderClick(object sender, RoutedEventArgs e)
    {
        await RunAsync(OpenFolderAsync);
    }

    private async Task OpenFolderAsync()
    {
        var folder = DialogTools.SelectFolderDialog(SelectedDirectory ?? "", "Working directory");
        if (folder == null)
        {
            return;
        }

        var directory = CodexThreadSummary.NormalizeDirectory(folder);
        OtherFolders.Add(directory);
        ShowRows(RowsList.SelectedItem);
        if (FindDirectoryRow(directory) is { } row)
        {
            SelectRow(row, false);
        }

        await TabManager.NavigateAsync(CodexModuleConstants.CreateNewThreadUri(directory));
    }

    private async void OnNewThreadClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: CodexDirectoryRow directory })
        {
            await RunAsync(() =>
                TabManager.NavigateAsync(CodexModuleConstants.CreateNewThreadUri(directory.WorkingDirectory)));
        }
    }

    private Task OpenThreadAsync(CodexThreadSummary thread)
    {
        return RunAsync(() => TabManager.NavigateAsync(CodexModuleConstants.CreateThreadUri(thread.Id)));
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
