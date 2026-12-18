using System.IO;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Extensions.Logging;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Commands;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex.UI;

[Register]
internal partial class CodexHomeView : IDisposable
{
    public CodexHomeView(
        CodexSession codexSession,
        CodexHomePageState codexHomePageState,
        CodexStartThreadCommand codexStartThreadCommand,
        ICodexThreadListView codexThreadListView,
        IToastManager toastManager,
        ILogger<CodexHomeView> logger)
    {
        CodexSession = codexSession;
        CodexHomePageState = codexHomePageState;
        StartThreadCommand = codexStartThreadCommand;

        CodexThreadListView = codexThreadListView;
        CodexThreadListView.DisposeWith(CompositeDisposable);


        ToastManager = toastManager;
        Logger = logger;

        CodexHomePageState.ObserveProperty(nameof(CodexHomePageState.WorkingDirectory))
            .Merge(CodexHomePageState.ObserveProperty(nameof(CodexHomePageState.Prompt)))
            .Subscribe(_ => StartThreadCommand.RaiseCanExecuteChanged())
            .DisposeWith(CompositeDisposable);
        StartThreadCommand.Executed += OnStartThreadCommandExecuted;

        InitializeComponent();

        HomeSplitView.LeftContent = CodexThreadListView;

        this.OnFirstLoaded(OnCodexHomeViewFirstLoaded).DisposeWith(CompositeDisposable);
    }

    public CodexHomePageState CodexHomePageState { get; }

    public CodexStartThreadCommand StartThreadCommand { get; }

    private CodexSession CodexSession { get; }

    private ICodexThreadListView CodexThreadListView { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexHomeView> Logger { get; }

    private CompositeDisposable CompositeDisposable { get; } = new();


    private CancellationTokenSource CancellationTokenSource { get; } = new();

    public void Dispose()
    {
        StartThreadCommand.Executed -= OnStartThreadCommandExecuted;
        CancellationTokenSource.Cancel();
        CancellationTokenSource.Dispose();

        CompositeDisposable.Dispose();
    }

    /// <summary>Sets the working directory for a new thread and focuses the prompt.</summary>
    public void PrepareNewThread(string workingDirectory)
    {
        CodexHomePageState.WorkingDirectory = workingDirectory;
        PromptBox.Focus();
    }

    private async void OnCodexHomeViewFirstLoaded()
    {
        // The restored state or a new-thread request can set the directory before the view is loaded,
        // when focus is not possible.
        if (CodexHomePageState.WorkingDirectory != null)
        {
            PromptBox.Focus();
        }

        await RunAsync(LoadModelsAsync);
    }

    private async Task LoadModelsAsync()
    {
        var models = await CodexSession.ListModelsAsync(CancellationTokenSource.Token);
        ModelComboBox.ItemsSource = models;
        ModelComboBox.SelectedItem =
            models.FirstOrDefault(model => model.Model2 == CodexHomePageState.Model) ??
            models.FirstOrDefault(model => model.IsDefault) ??
            models.FirstOrDefault();
    }

    private void OnModelSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var model = ModelComboBox.SelectedItem as Model;
        CodexHomePageState.Model = model?.Model2;

        // Replacing the items clears the effort selection, which writes null to the state.
        var savedEffort = CodexHomePageState.ReasoningEffort;
        var efforts = model?.SupportedReasoningEfforts ?? [];
        EffortComboBox.ItemsSource = efforts;
        EffortComboBox.SelectedItem =
            efforts.FirstOrDefault(option => option.ReasoningEffort == savedEffort) ??
            efforts.FirstOrDefault(option => option.ReasoningEffort == model?.DefaultReasoningEffort);
    }

    private void OnEffortSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        CodexHomePageState.ReasoningEffort = (EffortComboBox.SelectedItem as ReasoningEffortOption)?.ReasoningEffort;
    }

    private void OnOpenFolderClick(object sender, RoutedEventArgs e)
    {
        var folder = DialogTools.SelectFolderDialog(CodexHomePageState.WorkingDirectory ?? "", "Working directory");
        if (folder != null)
        {
            PrepareNewThread(CodexThreadSummary.NormalizeDirectory(folder));
        }
    }

    private async void OnPromptPreviewKeyDown(object sender, KeyEventArgs e)
    {
        // Enter sends; Shift+Enter inserts a line break.
        if (e.Key != Key.Enter || Keyboard.Modifiers != ModifierKeys.None)
        {
            return;
        }

        e.Handled = true;
        await StartThreadCommand.ExecuteAsync(null);
    }

    private async void OnStartThreadCommandExecuted(object? sender, EventArgs e)
    {
        await CodexThreadListView.RefreshAsync();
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