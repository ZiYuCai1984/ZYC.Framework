using System.IO;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.Logging;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex.UI;

[Register]
internal partial class CodexHomeView : IDisposable
{
    public CodexHomeView(
        CodexSession codexSession,
        CodexHomePageState codexHomePageState,
        ICodexThreadListView codexThreadListView,
        ICodexSendShortcutButton codexSendShortcutButton,
        IToastManager toastManager,
        ILogger<CodexHomeView> logger)
    {
        CodexSession = codexSession;
        CodexHomePageState = codexHomePageState;

        CodexThreadListView = codexThreadListView;
        CodexThreadListView.DisposeWith(CompositeDisposable);


        ToastManager = toastManager;
        Logger = logger;

        InitializeComponent();

        HomeSplitView.LeftContent = CodexThreadListView;
        SendShortcutPresenter.Content = codexSendShortcutButton;

        this.OnFirstLoaded(OnCodexHomeViewFirstLoaded).DisposeWith(CompositeDisposable);
    }

    public CodexHomePageState CodexHomePageState { get; }

    private CodexSession CodexSession { get; }

    private ICodexThreadListView CodexThreadListView { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexHomeView> Logger { get; }

    private CompositeDisposable CompositeDisposable { get; } = new();


    private CancellationTokenSource CancellationTokenSource { get; } = new();

    public void Dispose()
    {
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