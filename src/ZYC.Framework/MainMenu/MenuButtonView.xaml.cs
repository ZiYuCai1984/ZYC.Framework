using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Config;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core;

namespace ZYC.Framework.MainMenu;

[RegisterSingleInstance]
[Obsolete]
public sealed partial class MenuButtonView
{
    public MenuButtonView(IMainMenuManager mainMenuManager, MainMenuConfig mainMenuConfig)
    {
        MainMenuManager = mainMenuManager;
        MainMenuConfig = mainMenuConfig;

        InitializeComponent();

        this.OnFirstLoaded(OnMenuButtonViewFirstLoaded);
    }

    private IMainMenuManager MainMenuManager { get; }

    public MainMenuConfig MainMenuConfig { get; }

    public ObservableCollection<IMainMenuItem?> MainMenuItems { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnMenuButtonViewFirstLoaded()
    {
        MainMenuItems.Clear();

        var items = MainMenuManager.GetSortedItems();
        foreach (var item in items)
        {
            MainMenuItems.Add(item);
        }

        OnPropertyChanged(nameof(MainMenuItems));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}