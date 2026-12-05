using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Autofac;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Config;
using ZYC.Framework.Abstractions.Event;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.State;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Abstractions.Workspace;
using ZYC.Framework.Commands;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Workspace;

namespace ZYC.Framework.Tab;

[Register]
internal partial class TabManagerView : INotifyPropertyChanged
{
    private StarCommand? _starCommand;

    public TabManagerView(
        IToastManager toastManager,
        WorkspaceConfig workspaceConfig,
        ILogger<TabManagerView> logger,
        IEventAggregator eventAggregator,
        WorkspaceNode workspaceNode,
        Func<WorkspaceNode, Task> disposeTabManagerViewAsyncFunc,
        ILifetimeScope lifetimeScope,
        TabItemLockState tabItemLockState,
        ITabManager tabManager,
        CloseTabItemCommand closeTabItemCommand)
    {
        WorkspaceConfig = workspaceConfig;
        ToastManager = toastManager;
        Logger = logger;
        EventAggregator = eventAggregator;
        WorkspaceNode = workspaceNode;
        DisposeTabManagerViewAsyncFunc = disposeTabManagerViewAsyncFunc;

        LifetimeScope = lifetimeScope;
        TabItemLockState = tabItemLockState;

        TabManager = tabManager;
        CloseTabItemCommand = closeTabItemCommand;

        NavigationState = tabManager.GetNavigationState(workspaceNode.Id);

        InitializeComponent();
        InitializeUriNavigation();

        WorkspaceMenuViewHost.Content = lifetimeScope.Resolve<WorkspaceMenuView>(
            new TypedParameter(typeof(WorkspaceNode), workspaceNode));


        EventAggregator.Subscribe<NavigateCompletedEvent>(OnNavigateCompleted)
            .DisposeWith(CompositeDisposable);

        EventAggregator.Subscribe<TabItemClosedEvent>(OnTabItemClosed)
            .DisposeWith(CompositeDisposable);

        EventAggregator.Subscribe<TabItemReloadedEvent>(OnTabItemReloaded)
            .DisposeWith(CompositeDisposable);

        EventAggregator.Subscribe<TabItemViewFaultedEvent>(OnTabItemViewFaulted)
            .DisposeWith(CompositeDisposable);

        EventAggregator.Subscribe<TabItemsMovedEvent>(OnTabItemsMoved)
            .DisposeWith(CompositeDisposable);

        EventAggregator.Subscribe<WorkspaceFocusChangedEvent>(OnWorkspaceFocusChangedEvent)
            .DisposeWith(CompositeDisposable);

        EventAggregator.Subscribe<TabManagerRestoreCompleted>(_ => { PreloadAllTabs(TabControl); })
            .DisposeWith(CompositeDisposable);


        WorkspaceConfig.ObserveProperty(nameof(WorkspaceConfig.IsWorkspaceEmptyIndexVisible))
            .Throttle(TimeSpan.FromMilliseconds(200))
            .Subscribe(_ => { OnPropertyChanged(nameof(IsWorkspaceEmptyIndexVisible)); })
            .DisposeWith(CompositeDisposable);
    }


    private IToastManager ToastManager { get; }
    private ILogger<TabManagerView> Logger { get; }

    private IEventAggregator EventAggregator { get; }

    private Func<WorkspaceNode, Task> DisposeTabManagerViewAsyncFunc { get; }

    private ILifetimeScope LifetimeScope { get; }

    private TabItemLockState TabItemLockState { get; }

    private NavigationState NavigationState { get; }

    private ITabManager TabManager { get; }

    public string Uri => FocusedTabItemInstance?.Uri.ToString() ?? string.Empty;

    public string[] NavigateHistory => NavigationState.History.Select(t => t.Uri).ToArray();

    public ObservableCollection<ITabItemInstance> TabItemSource { get; } = new();


    public CloseTabItemCommand CloseTabItemCommand { get; }

    public ITabItemInstance? FocusedTabItemInstance
    {
        get => TabManager.GetFocusedTabItemInstance(WorkspaceNode.Id);
        set => TabManager.SetFocusedTabItemInstance(WorkspaceNode.Id, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public static void PreloadAllTabs(TabControl tab)
    {
        if (tab.Items.Count == 0)
        {
            return;
        }

        var old = tab.SelectedIndex;
        try
        {
            tab.UpdateLayout();

            for (var i = 0; i < tab.Items.Count; i++)
            {
                tab.SelectedIndex = i;
                tab.UpdateLayout();
                Dispatcher.CurrentDispatcher.Invoke(
                    DispatcherPriority.Background,
                    new Action(() => { }));
            }
        }
        finally
        {
            tab.SelectedIndex = old;
            tab.UpdateLayout();
        }
    }

    private void OnTabItemsMoved(TabItemsMovedEvent e)
    {
        if (e.FromWorkspaceId != WorkspaceNode.Id
            && e.ToWorkspaceId != WorkspaceNode.Id)
        {
            return;
        }


        if (e.FromWorkspaceId == WorkspaceNode.Id)
        {
            foreach (var instance in e.TabItems)
            {
                if (TabItemSource.Contains(instance))
                {
                    TabItemSource.Remove(instance);
                }
                else
                {
                    Debugger.Break();
                }
            }
        }


        if (e.ToWorkspaceId == WorkspaceNode.Id)
        {
            if (e.InsertIndex == null)
            {
                foreach (var instance in e.TabItems)
                {
                    if (!TabItemSource.Contains(instance))
                    {
                        TabItemSource.Add(instance);
                    }
                    else
                    {
                        Debugger.Break();
                    }
                }
            }
            else
            {
                var items = e.TabItems.Reverse();
                foreach (var instance in items)
                {
                    if (!TabItemSource.Contains(instance))
                    {
                        TabItemSource.Insert(e.InsertIndex.Value, instance);
                    }
                    else
                    {
                        Debugger.Break();
                    }
                }
            }

            //!WARNING When moving TabItems within the same workspace, the focus is initially set to empty, then to the default value. Therefore, it is set again here to override this.
            FocusedTabItemInstance = e.TabItems.LastOrDefault();
        }


        OnPropertyChanged(nameof(Uri));
        OnPropertyChanged(nameof(FocusedTabItemInstance));
        OnPropertyChanged(nameof(NavigateHistory));
    }

    private void OnTabItemClosed(TabItemClosedEvent e)
    {
        if (e.WorkspaceId != WorkspaceNode.Id)
        {
            return;
        }


        var instance = e.TabItemInstance;
        TabItemSource.Remove(instance);

        if (FocusedTabItemInstance == instance)
        {
            FocusedTabItemInstance = null;
        }

        OnPropertyChanged(nameof(Uri));
        OnPropertyChanged(nameof(FocusedTabItemInstance));
    }

    private void OnTabItemReloaded(TabItemReloadedEvent e)
    {
        ReplaceTabItem(e.WorkspaceId, e.OldTabItemInstance, e.NewTabItemInstance, e.InsertIndex);
    }

    private void OnTabItemViewFaulted(TabItemViewFaultedEvent e)
    {
        ReplaceTabItem(e.WorkspaceId, e.OldTabItemInstance, e.NewTabItemInstance, e.InsertIndex);
    }

    private void ReplaceTabItem(
        Guid workspaceId,
        ITabItemInstance oldInstance,
        ITabItemInstance newInstance,
        int insertIndex)
    {
        if (workspaceId != WorkspaceNode.Id)
        {
            return;
        }

        var index = TabItemSource.IndexOf(oldInstance);
        if (index == -1)
        {
            index = Math.Min(insertIndex, TabItemSource.Count);
            TabItemSource.Insert(index, newInstance);
        }
        else
        {
            TabItemSource[index] = newInstance;
        }

        OnPropertyChanged(nameof(Uri));
        OnPropertyChanged(nameof(FocusedTabItemInstance));
        OnPropertyChanged(nameof(NavigateHistory));
    }

    private void OnNavigateCompleted(NavigateCompletedEvent e)
    {
        if (e.WorkspaceId != WorkspaceNode.Id)
        {
            return;
        }

        var instance = e.TabItemInstance;
        if (!TabItemSource.Contains(instance))
        {
            TabItemSource.Add(instance);
        }

        if (instance == FocusedTabItemInstance)
        {
            OnPropertyChanged(nameof(Uri));
            OnPropertyChanged(nameof(FocusedTabItemInstance));
        }

        OnPropertyChanged(nameof(NavigateHistory));
    }


    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }


    private void OnTabControlSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(Uri));
    }

    private void OnTabHeaderMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState != MouseButtonState.Pressed
            || e.ChangedButton != MouseButton.Middle)
        {
            return;
        }

        var element = (FrameworkElement)sender;
        //!WARNING WPF may replace an item container's DataContext with BindingOperations.DisconnectedSource while a closed tab header is being removed from the visual tree.
        if (element.DataContext is not ITabItemInstance instance)
        {
            e.Handled = true;
            return;
        }

        CloseTabItemCommand.Execute(instance);
        e.Handled = true;
    }

    private void OnTabHeaderContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
        var element = (FrameworkElement)sender;
        //!WARNING WPF may replace an item container's DataContext with BindingOperations.DisconnectedSource while a closed tab header is being removed from the visual tree.
        if (element.DataContext is not ITabItemInstance instance
            || element.ContextMenu == null)
        {
            e.Handled = true;
            return;
        }

        //!WARNING Items are resolved on every opening so that each one receives the current tab through its constructor and reflects the current state.
        element.ContextMenu.ItemsSource = TabItemHeaderContextMenuItemsResolver.Resolve(LifetimeScope, instance);
    }
}
