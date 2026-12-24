using System.ComponentModel;
using System.Windows;
using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Codex.Accounts.Abstractions;
using ZYC.Framework.Modules.Codex.Accounts.Commands;

namespace ZYC.Framework.Modules.Codex.Accounts.UI;

[RegisterSingleInstance]
internal partial class CodexAccountWindowTitleItemView : INotifyPropertyChanged
{
    public CodexAccountWindowTitleItemView(
        CodexAccountManager codexAccountManager,
        ICodexAccountMainMenuItemsProvider codexAccountMainMenuItemsProvider,
        CodexOpenBrowserCommand codexOpenBrowserCommand,
        CodexCancelLoginCommand codexCancelLoginCommand,
        CopyAndNotifyCommand copyAndNotifyCommand)
    {
        CodexAccountManager = codexAccountManager;
        CodexOpenBrowserCommand = codexOpenBrowserCommand;
        CodexCancelLoginCommand = codexCancelLoginCommand;
        CopyAndNotifyCommand = copyAndNotifyCommand;
        MainMenuItems = codexAccountMainMenuItemsProvider.SubItems;

        InitializeComponent();

        Loaded += OnLoaded;
        CodexAccountManager.PropertyChanged +=
            (_, _) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    private CodexAccountManager CodexAccountManager { get; }

    public IMainMenuItem[] MainMenuItems { get; }

    public CodexOpenBrowserCommand CodexOpenBrowserCommand { get; }

    public CodexCancelLoginCommand CodexCancelLoginCommand { get; }

    public CopyAndNotifyCommand CopyAndNotifyCommand { get; }

    public bool IsBusy => CodexAccountManager.IsBusy;

    public bool IsSigningIn => CodexAccountManager.Login != null;

    public bool IsMenuEnabled => !IsBusy && !IsSigningIn;

    public string? LoginUrl => CodexAccountManager.Login?.AuthUrl;

    public bool IsIconGray => CodexAccountManager.Account == null;

    public string AccountLabel => CodexAccountManager.Account switch
    {
        ChatgptAccount chatgpt => chatgpt.Email ?? "",
        ApiKeyAccount => "API key",
        AmazonBedrockAccount => "Amazon Bedrock",
        GcpAccount => "GCP",
        null when CodexAccountManager.Login != null => "Browser sign-in",
        null when CodexAccountManager.HasReadAccount => "Sign in",
        _ => "Codex"
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;

        if (Window.GetWindow(this) is { } window)
        {
            window.LocationChanged += OnWindowLayoutChanged;
            window.SizeChanged += OnWindowLayoutChanged;
        }
    }

    private void OnWindowLayoutChanged(object? sender, EventArgs e)
    {
        if (!SignInPopup.IsOpen)
        {
            return;
        }

        // A popup does not follow its target when the window moves; changing the offset makes it re-anchor.
        var offset = SignInPopup.HorizontalOffset;
        SignInPopup.HorizontalOffset = offset + 1;
        SignInPopup.HorizontalOffset = offset;
    }
}
