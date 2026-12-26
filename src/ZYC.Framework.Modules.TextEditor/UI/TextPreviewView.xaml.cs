using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.TextEditor.Abstractions;

namespace ZYC.Framework.Modules.TextEditor.UI;

[Register]
internal partial class TextPreviewView
{
    private readonly DebouncedFileWatcher _fileWatcher;
    private DateTime _lastKnownWriteUtc;
    private readonly string _currentFilePath;
    private (int Start, int End)? _pendingLines;

    public TextPreviewView(
        ILogger<TextPreviewView> logger,
        Uri documentUri,
        ITabManager tabManager,
        IToastManager toastManager)
    {
        Logger = logger;
        DocumentUri = documentUri;
        TabManager = tabManager;
        ToastManager = toastManager;

        _currentFilePath = documentUri.LocalPath;
        FilePathText = _currentFilePath;
        SyncStatusText = "Loading...";

        _fileWatcher = new DebouncedFileWatcher(Dispatcher, OnWatchedFileChanged);
        Editor.Loaded += (_, _) => ApplyPendingLines();
    }

    private ILogger<TextPreviewView> Logger { get; }

    private Uri DocumentUri { get; }

    private ITabManager TabManager { get; }

    private IToastManager ToastManager { get; }

    public string PageTitle { get; private set; } = TextEditorModuleConstants.PreviewTitle;

    public string FilePathText { get; private set; }

    public bool IsFileAvailable { get; private set; }

    public string SyncStatusText { get; private set; }

    protected override void InternalOnLoaded()
    {
        _fileWatcher.Watch(_currentFilePath);
        _ = LoadDocumentAsync(force: true);
    }

    public override void Dispose()
    {
        base.Dispose();

        _fileWatcher.Dispose();
    }

    public void NavigateToFragment(string fragment)
    {
        _pendingLines = null;
        var match = Regex.Match(fragment, @"^#L([0-9]+)(?:-L([0-9]+))?$", RegexOptions.IgnoreCase);
        if (!match.Success || !int.TryParse(match.Groups[1].Value, out var start) || start < 1)
        {
            return;
        }

        var end = start;
        if (match.Groups[2].Success && (!int.TryParse(match.Groups[2].Value, out end) || end < start))
        {
            return;
        }

        _pendingLines = (start, end);
        ApplyPendingLines();
    }

    private void ApplyPendingLines()
    {
        // Navigation can precede both the initial read and the reattachment of a background tab.
        if (_pendingLines is not { } lines || !IsFileAvailable || !Editor.IsLoaded)
        {
            return;
        }

        _pendingLines = null;
        var document = Editor.Document;
        var start = document.GetLineByNumber(Math.Min(lines.Start, document.LineCount));
        var end = document.GetLineByNumber(Math.Min(lines.End, document.LineCount));
        Editor.Select(start.Offset, end.EndOffset - start.Offset);
        Editor.ScrollToLine(start.LineNumber);
    }

    private async Task LoadDocumentAsync(bool force)
    {
        try
        {
            if (!File.Exists(_currentFilePath))
            {
                SetMissingState();
                return;
            }

            var currentLastWriteUtc = File.GetLastWriteTimeUtc(_currentFilePath);
            if (!force && currentLastWriteUtc == _lastKnownWriteUtc && IsFileAvailable)
            {
                return;
            }

            var document = await TextDocumentTools.ReadDocumentAsync(_currentFilePath);

            _lastKnownWriteUtc = document.LastWriteUtc;
            IsFileAvailable = true;

            TextDocumentTools.ApplySyntaxHighlighting(Editor, _currentFilePath);
            Editor.Text = document.Text;
            ApplyPendingLines();

            UpdatePageTitle();
            SyncStatusText = $"Watching for changes. Last sync {DateTime.Now:HH:mm:ss} ({document.EncodingName})";

            OnPropertyChanged(nameof(IsFileAvailable));
            OnPropertyChanged(nameof(SyncStatusText));
        }
        catch (Exception ex)
        {
            SyncStatusText = "Failed to synchronize from disk.";
            OnPropertyChanged(nameof(SyncStatusText));
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void SetMissingState()
    {
        IsFileAvailable = false;
        SyncStatusText = "File missing on disk.";
        UpdatePageTitle();

        OnPropertyChanged(nameof(IsFileAvailable));
        OnPropertyChanged(nameof(SyncStatusText));
    }

    private void UpdatePageTitle()
    {
        PageTitle = $"{TextEditorModuleConstants.PreviewTitle}";
        OnPropertyChanged(nameof(PageTitle));
    }

    private async void OnWatchedFileChanged()
    {
        try
        {
            await LoadDocumentAsync(force: false);
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private async void OnReloadButtonClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await LoadDocumentAsync(force: true);
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private async void OnEditButtonClick(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!IsFileAvailable)
            {
                return;
            }

            await TabManager.NavigateAsync(TextEditorModuleConstants.CreateEditorUri(DocumentUri));
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }
}
