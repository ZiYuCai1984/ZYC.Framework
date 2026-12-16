using System.ComponentModel;
using System.IO;
using System.Windows;
using Microsoft.Extensions.Logging;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.UI;

[RegisterSingleInstance]
internal partial class CodexAccountStatusBarItemView : INotifyPropertyChanged
{
    public CodexAccountStatusBarItemView(
        CodexAccountManager codexAccountManager,
        ICodexAccountMainMenuItemsProvider codexAccountMainMenuItemsProvider,
        IToastManager toastManager,
        ILogger<CodexAccountStatusBarItemView> logger)
    {
        CodexAccountManager = codexAccountManager;
        ToastManager = toastManager;
        Logger = logger;
        MainMenuItems = codexAccountMainMenuItemsProvider.SubItems;

        InitializeComponent();

        Loaded += OnLoaded;
        CodexAccountManager.PropertyChanged += (_, _) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    private CodexAccountManager CodexAccountManager { get; }

    private IToastManager ToastManager { get; }

    private ILogger<CodexAccountStatusBarItemView> Logger { get; }

    public IMainMenuItem[] MainMenuItems { get; }

    public bool IsBusy => CodexAccountManager.IsBusy;

    public bool IsIconGray => CodexAccountManager.Account == null;

    public string AccountLabel => CodexAccountManager.Account switch
    {
        ChatgptAccount chatgpt => $"Codex · {chatgpt.Email}",
        ApiKeyAccount => "Codex · API key",
        AmazonBedrockAccount => "Codex · Amazon Bedrock",
        GcpAccount => "Codex · GCP",
        null when CodexAccountManager.Login != null => "Codex · Browser sign-in",
        null when CodexAccountManager.HasReadAccount => "Codex · Sign in",
        _ => "Codex"
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        try
        {
            await CodexAccountManager.ReadAccountAsync();
        }
        catch (OperationCanceledException)
        {
        }
        catch (FileNotFoundException ex) when (ex.FileName == "codex.exe")
        {
            // Codex is optional: stay quiet until the user picks an account action.
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }
}
