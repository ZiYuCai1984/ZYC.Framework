using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Modules.TextEditor.Abstractions;
using ZYC.Framework.Modules.WebView2Scripts.Abstractions;

namespace ZYC.Framework.Modules.WebView2Scripts.UI;

[Register]
internal partial class WebView2ScriptsView
{
    private bool _isScriptsLoaded;

    private string? _requestedScriptId;

    private WebView2Script? _selectedScript;

    public WebView2ScriptsView(
        IWebView2ScriptsManager webView2ScriptsManager,
        ITabManager tabManager,
        IToastManager toastManager,
        ILogger<WebView2ScriptsView> logger)
    {
        WebView2ScriptsManager = webView2ScriptsManager;
        TabManager = tabManager;
        ToastManager = toastManager;
        Logger = logger;

        WebView2ScriptsManager.ScriptsChanged += OnScriptsChanged;
    }

    private IWebView2ScriptsManager WebView2ScriptsManager { get; }

    private ITabManager TabManager { get; }

    private IToastManager ToastManager { get; }

    private ILogger<WebView2ScriptsView> Logger { get; }

    public ObservableCollection<WebView2Script> Scripts { get; } = new();

    public int ScriptsCount => Scripts.Count;

    public string ScriptsDirectory => WebView2ScriptsManager.ScriptsDirectory;

    public WebView2Script? SelectedScript
    {
        get => _selectedScript;
        set
        {
            if (ReferenceEquals(_selectedScript, value))
            {
                return;
            }

            _selectedScript = value;
            OnPropertyChanged();
        }
    }

    private ListBox? ScriptsListBox { get; set; }

    public override void Dispose()
    {
        WebView2ScriptsManager.ScriptsChanged -= OnScriptsChanged;
        base.Dispose();
    }

    /// <summary>
    ///     Selects the script with the specified identifier, once the list is loaded if it is not loaded yet.
    /// </summary>
    public void SelectScript(string scriptId)
    {
        if (!_isScriptsLoaded)
        {
            _requestedScriptId = scriptId;
            return;
        }

        RefreshScripts(scriptId);
        ScrollSelectedScriptIntoView();
    }

    protected override void InternalOnLoaded()
    {
        base.InternalOnLoaded();

        _isScriptsLoaded = true;
        var requestedScriptId = _requestedScriptId;
        _requestedScriptId = null;

        RefreshScripts(requestedScriptId);
        ScrollSelectedScriptIntoView();
    }

    private void ScrollSelectedScriptIntoView()
    {
        if (SelectedScript is { } script)
        {
            ScriptsListBox?.ScrollIntoView(script);
        }
    }

    private void OnScriptsChanged(object? sender, EventArgs e)
    {
        // Raised on file watcher threads, and while a check box of the list is still handling its click.
        Dispatcher.InvokeAsync(() => RefreshScripts());
    }

    private void RefreshScripts(string? selectedScriptId = null)
    {
        selectedScriptId ??= SelectedScript?.Id;

        Scripts.Clear();
        foreach (var script in WebView2ScriptsManager.GetScripts())
        {
            Scripts.Add(script);
        }

        OnPropertyChanged(nameof(ScriptsCount));

        SelectedScript = Scripts.FirstOrDefault(script =>
                             string.Equals(script.Id, selectedScriptId, StringComparison.OrdinalIgnoreCase))
                         ?? Scripts.FirstOrDefault();
    }

    private async void OnNewScriptButtonClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var script = WebView2ScriptsManager.CreateScript();
            RefreshScripts(script.Id);
            await EditAsync(script);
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
            if (SelectedScript is { } script)
            {
                await EditAsync(script);
            }
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void OnEnabledCheckBoxClick(object sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox { DataContext: WebView2Script script } checkBox)
        {
            return;
        }

        try
        {
            WebView2ScriptsManager.SetEnabled(script.Id, checkBox.IsChecked == true);
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private async Task EditAsync(WebView2Script script)
    {
        await TabManager.NavigateAsync(TextEditorModuleConstants.CreateEditorUri(new Uri(script.FilePath)));
    }

    private void OnScriptsListBoxLoaded(object sender, RoutedEventArgs e)
    {
        ScriptsListBox = (ListBox)sender;
        ScriptsListBox.Loaded -= OnScriptsListBoxLoaded;
    }
}