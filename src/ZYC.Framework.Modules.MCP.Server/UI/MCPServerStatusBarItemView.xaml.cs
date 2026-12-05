using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autofac;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.MCP.Server.Abstractions;

namespace ZYC.Framework.Modules.MCP.Server.UI;

[RegisterSingleInstanceAs(typeof(MCPServerStatusBarItemView), typeof(IMCPServerManager))]
internal partial class MCPServerStatusBarItemView : INotifyPropertyChanged
{
    public MCPServerStatusBarItemView(
        ILogger<MCPServerStatusBarItemView> logger,
        IToastManager toastManager,
        ILifetimeScope lifetimeScope,
        IEventAggregator eventAggregator,
        MCPServerConfig mcpServerConfig)
    {
        Logger = logger;
        ToastManager = toastManager;
        LifetimeScope = lifetimeScope;
        EventAggregator = eventAggregator;
        MCPServerConfig = mcpServerConfig;

        InitializeComponent();

        this.OnFirstLoaded(OnMCPServerStatusBarItemViewFirstLoaded);
    }

    private IToastManager ToastManager { get; }

    private IEventAggregator EventAggregator { get; }

    private ILifetimeScope LifetimeScope { get; }

    private MCPServerConfig MCPServerConfig { get; }

    public IMainMenuItem[] MainMenuItems { get; set; } = [];

    public event PropertyChangedEventHandler? PropertyChanged;

    private async void OnMCPServerStatusBarItemViewFirstLoaded()
    {
        try
        {
            MainMenuItems = LifetimeScope.Resolve<IMCPServerMainMenuItemsProvider>().SubItems;
            OnPropertyChanged(nameof(MainMenuItems));
        }
        catch
        {
            //ignore
        }
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}