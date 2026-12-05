using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.TextEditor.Abstractions;

namespace ZYC.Framework.Modules.TextEditor.UI;

// ReSharper disable AsyncVoidEventHandlerMethod

[Register]
internal partial class TextEditorView
{
    private readonly DebouncedFileWatcher _fileWatcher;
    private bool _hasExternalChange;
    private bool _isLoading;
    private DateTime _lastKnownWriteUtc;
    private string _currentFilePath;
    private Encoding _documentEncoding = TextDocumentTools.DefaultEncoding;
    private string _documentEncodingName = TextDocumentTools.DefaultEncodingName;
    private string _savedText = string.Empty;

    public TextEditorView(
        ILogger<TextEditorView> logger,
        TextEditorTabItem instance,
        IToastManager toastManager)
    {
        Logger = logger;
        Instance = instance;
        ToastManager = toastManager;

        _currentFilePath = instance.DocumentUri.LocalPath;
        FilePathText = _currentFilePath;
        StatusText = "Loading...";

        _fileWatcher = new DebouncedFileWatcher(Dispatcher, OnWatchedFileChanged);
    }

    private ILogger<TextEditorView> Logger { get; }
    private TextEditorTabItem Instance { get; }

    private IToastManager ToastManager { get; }

    public string PageTitle { get; private set; } = TextEditorModuleConstants.EditorTitle;

    public string FilePathText { get; private set; }

    public bool IsReadOnlyDocument { get; private set; }

    public string StatusText { get; private set; }

    protected override void InternalOnLoaded()
    {
        _fileWatcher.Watch(_currentFilePath);
        _ = LoadDocumentAsync(force: true, triggeredByExternalChange: false);
    }

    public override void Dispose()
    {
        base.Dispose();

        _fileWatcher.Dispose();
    }

    private async Task HandleExternalFileChangeAsync()
    {
        if (!File.Exists(_currentFilePath))
        {
            _hasExternalChange = true;
            IsReadOnlyDocument = false;
            StatusText = "File was removed on disk. Save to recreate it or use Save As.";
            OnPropertyChanged(nameof(IsReadOnlyDocument));
            OnPropertyChanged(nameof(StatusText));
            return;
        }

        var currentLastWriteUtc = File.GetLastWriteTimeUtc(_currentFilePath);
        if (currentLastWriteUtc == _lastKnownWriteUtc && !_hasExternalChange)
        {
            return;
        }

        if (Instance.IsDirty)
        {
            if (!_hasExternalChange)
            {
                ToastManager.PromptMessage(
                    ToastMessage.Warn(
                        $"File changed on disk: {TextDocumentTools.GetDisplayName(_currentFilePath)}",
                        false));
            }

            _hasExternalChange = true;
            StatusText = "File changed on disk. Reload to sync or keep editing.";
            OnPropertyChanged(nameof(StatusText));
            return;
        }

        await LoadDocumentAsync(force: true, triggeredByExternalChange: true);
    }

    private async Task LoadDocumentAsync(bool force, bool triggeredByExternalChange)
    {
        try
        {
            if (!File.Exists(_currentFilePath))
            {
                _hasExternalChange = true;
                IsReadOnlyDocument = false;
                StatusText = "File is missing on disk. Save to recreate it or use Save As.";
                UpdatePageTitle();
                OnPropertyChanged(nameof(IsReadOnlyDocument));
                OnPropertyChanged(nameof(StatusText));
                return;
            }

            var currentLastWriteUtc = File.GetLastWriteTimeUtc(_currentFilePath);
            if (!force && currentLastWriteUtc == _lastKnownWriteUtc && !_hasExternalChange)
            {
                return;
            }

            _isLoading = true;

            var document = await TextDocumentTools.ReadDocumentAsync(_currentFilePath);

            _savedText = document.Text;
            _documentEncoding = document.Encoding;
            _documentEncodingName = document.EncodingName;
            _lastKnownWriteUtc = document.LastWriteUtc;
            _hasExternalChange = false;

            FilePathText = _currentFilePath;
            IsReadOnlyDocument = new FileInfo(_currentFilePath).IsReadOnly;

            TextDocumentTools.ApplySyntaxHighlighting(Editor, _currentFilePath);
            Editor.Text = document.Text;

            Instance.SetDirty(false);
            UpdatePageTitle();

            StatusText = triggeredByExternalChange
                ? $"Reloaded from disk at {DateTime.Now:HH:mm:ss} ({_documentEncodingName})"
                : $"Editing {TextDocumentTools.GetDisplayName(_currentFilePath)} ({_documentEncodingName})";

            OnPropertyChanged(nameof(FilePathText));
            OnPropertyChanged(nameof(IsReadOnlyDocument));
            OnPropertyChanged(nameof(StatusText));
        }
        catch (Exception ex)
        {
            StatusText = "Failed to read file.";
            OnPropertyChanged(nameof(StatusText));
            ToastManager.PromptException(ex);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async Task ReloadFromDiskAsync()
    {
        if (Instance.IsDirty && !MessageBoxTools.Confirm(
                $"Discard unsaved changes to '{TextDocumentTools.GetDisplayName(_currentFilePath)}' and reload from disk?",
                "Reload",
                false))
        {
            return;
        }

        await LoadDocumentAsync(force: true, triggeredByExternalChange: true);
    }

    private async Task SaveDocumentAsync(bool saveAs)
    {
        try
        {
            var targetPath = _currentFilePath;
            if (saveAs || IsReadOnlyDocument)
            {
                var selectedPath = DialogTools.SaveFileDialog(
                    Path.GetFileName(targetPath),
                    Path.GetDirectoryName(targetPath) ?? string.Empty,
                    TextEditorModuleConstants.FileDialogFilter);

                if (string.IsNullOrWhiteSpace(selectedPath))
                {
                    return;
                }

                targetPath = selectedPath;
            }

            await TextDocumentTools.WriteDocumentAsync(targetPath, Editor.Text, _documentEncoding);

            var isPathChanged = !string.Equals(_currentFilePath, targetPath, StringComparison.OrdinalIgnoreCase);

            _currentFilePath = targetPath;
            _savedText = Editor.Text;
            _lastKnownWriteUtc = File.GetLastWriteTimeUtc(targetPath);
            _hasExternalChange = false;

            FilePathText = targetPath;
            IsReadOnlyDocument = new FileInfo(targetPath).IsReadOnly;

            TextDocumentTools.ApplySyntaxHighlighting(Editor, targetPath);
            _fileWatcher.Watch(targetPath);
            UpdatePageTitle();

            StatusText = $"Saved at {DateTime.Now:HH:mm:ss} ({_documentEncodingName})";

            Instance.SetDirty(false);

            OnPropertyChanged(nameof(FilePathText));
            OnPropertyChanged(nameof(IsReadOnlyDocument));
            OnPropertyChanged(nameof(StatusText));

            if (isPathChanged)
            {
                await Instance.UpdateDocumentUriAsync(new Uri(targetPath));
            }
        }
        catch (EncoderFallbackException)
        {
            StatusText =
                $"Failed to save file. The document contains characters not supported by {_documentEncodingName}.";
            OnPropertyChanged(nameof(StatusText));
            ToastManager.PromptMessage(ToastMessage.Warn(StatusText, false));
        }
        catch (Exception ex)
        {
            StatusText = "Failed to save file.";
            OnPropertyChanged(nameof(StatusText));
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void UpdatePageTitle()
    {
        PageTitle = $"{TextEditorModuleConstants.EditorTitle}";
        OnPropertyChanged(nameof(PageTitle));
    }

    private async void OnWatchedFileChanged()
    {
        try
        {
            await HandleExternalFileChangeAsync();
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void OnEditorTextChanged(object sender, EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        Instance.SetDirty(Editor.Text != _savedText);
    }

    private async void OnReloadButtonClick(object sender, RoutedEventArgs e)
    {
        await ReloadFromDiskAsync();
    }

    private async void OnReloadMenuItemClick(object sender, RoutedEventArgs e)
    {
        await ReloadFromDiskAsync();
    }

    private async void OnSaveButtonClick(object sender, RoutedEventArgs e)
    {
        await SaveDocumentAsync(false);
    }
    
    private async void OnSaveAsButtonClick(object sender, RoutedEventArgs e)
    {
        await SaveDocumentAsync(true);
    }
    
    private async void OnSaveMenuItemClick(object sender, RoutedEventArgs e)
    {
        await SaveDocumentAsync(false);
    }

    private async void OnSaveAsMenuItemClick(object sender, RoutedEventArgs e)
    {
        await SaveDocumentAsync(true);
    }

    private async void OnEditorPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.S || (Keyboard.Modifiers & ModifierKeys.Control) == 0)
        {
            return;
        }

        e.Handled = true;
        await SaveDocumentAsync((Keyboard.Modifiers & ModifierKeys.Shift) != 0);
    }
}
