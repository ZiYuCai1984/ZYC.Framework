using System.IO;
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
