using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Event;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.QuickBar;

namespace ZYC.Framework.QuickBar;

[Register]
internal partial class ManageStarredItemsDialog : INotifyPropertyChanged
{
    private StarQuickBarItem? _selectedStarredItem;

    public ManageStarredItemsDialog(
        ILogger<ManageStarredItemsDialog> logger,
        IStarQuickBarItemsProvider starQuickBarItemsProvider,
        IToastManager toastManager,
        IEventAggregator eventAggregator)
    {
        Logger = logger;
        StarQuickBarItemsProvider = starQuickBarItemsProvider;
        ToastManager = toastManager;

        InitializeComponent();
        RefreshItems();
        QuickMenuItemsChangedSubscription = eventAggregator.Subscribe<QuickMenuItemsChangedEvent>(
            _ => RefreshItems(), onUiThread: true);
    }

    public StarQuickBarItem[] StarredItems { get; private set; } = [];

    public StarQuickBarItem? SelectedStarredItem
    {
        get => _selectedStarredItem;
        set
        {
            if (_selectedStarredItem == value)
            {
                return;
            }

            _selectedStarredItem = value;
            OnPropertyChanged();
            RefreshButtonState();
        }
    }

    private ILogger<ManageStarredItemsDialog> Logger { get; }

    private IStarQuickBarItemsProvider StarQuickBarItemsProvider { get; }

    private IToastManager ToastManager { get; }

    private IDisposable QuickMenuItemsChangedSubscription { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected override void OnClosed(EventArgs e)
    {
        QuickMenuItemsChangedSubscription.Dispose();
        base.OnClosed(e);
    }

    private void RefreshItems()
    {
        try
        {
            var selectedItem = SelectedStarredItem;
            var previousIndex = Array.IndexOf(StarredItems, selectedItem);

            StarredItems = StarQuickBarItemsProvider.GetTitleMenuItems().Cast<StarQuickBarItem>().ToArray();
            OnPropertyChanged(nameof(StarredItems));

            if (StarredItems.Length == 0)
            {
                SelectedStarredItem = null;
            }
            else
            {
                SelectedStarredItem = selectedItem != null && StarredItems.Contains(selectedItem)
                    ? selectedItem
                    : StarredItems[Math.Clamp(previousIndex, 0, StarredItems.Length - 1)];
                StarredItemsListBox.ScrollIntoView(SelectedStarredItem);
            }

            RefreshButtonState();
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void RefreshButtonState()
    {
        var index = Array.IndexOf(StarredItems, SelectedStarredItem);
        MoveUpButton.IsEnabled = index > 0;
        MoveDownButton.IsEnabled = index >= 0 && index < StarredItems.Length - 1;
        RemoveButton.IsEnabled = index >= 0;
    }

    private void OnMoveUpButtonClick(object sender, RoutedEventArgs e)
    {
        UpdateSelectedItem(StarQuickBarItemsProvider.MoveUp);
    }

    private void OnMoveDownButtonClick(object sender, RoutedEventArgs e)
    {
        UpdateSelectedItem(StarQuickBarItemsProvider.MoveDown);
    }

    private void OnRemoveButtonClick(object sender, RoutedEventArgs e)
    {
        UpdateSelectedItem(StarQuickBarItemsProvider.DetachItem);
    }

    private void UpdateSelectedItem(Action<StarQuickBarItem> update)
    {
        if (SelectedStarredItem == null)
        {
            return;
        }

        try
        {
            update(SelectedStarredItem);
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void OnCloseButtonClick(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
