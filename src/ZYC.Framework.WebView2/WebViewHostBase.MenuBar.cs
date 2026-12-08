using System.Diagnostics;
using Autofac;
using Microsoft.Web.WebView2.Core;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Core.Localizations;
using ZYC.Framework.WebView2.Commands;
using ZYC.Framework.WebView2.Menu;

namespace ZYC.Framework.WebView2;

// ReSharper disable ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
public partial class WebViewHostBase
{
    private CommandBase? _goBackCommand;

    private CommandBase? _goForwardCommand;

    private CommandBase? _homePageCommand;

    private bool _isMenuBarVisible = true;

    private CommandBase? _openDevToolsWindowCommand;

    private CommandBase? _refreshCommand;

    public virtual string? HomePageUri { get; protected set; }

    public virtual CommandBase? GoBackCommand
    {
        get
        {
            if (_goBackCommand == null)
            {
                var command = LifetimeScope.Resolve<GoBackCommand>();
                command.SetView(this);
                _goBackCommand = command;
            }

            return _goBackCommand;
        }
    }

    public virtual CommandBase? GoForwardCommand
    {
        get
        {
            if (_goForwardCommand == null)
            {
                var command = LifetimeScope.Resolve<GoForwardCommand>();
                command.SetView(this);
                _goForwardCommand = command;
            }

            return _goForwardCommand;
        }
    }

    public virtual CommandBase? RefreshCommand
    {
        get
        {
            if (_refreshCommand == null)
            {
                var command = LifetimeScope.Resolve<RefreshCommand>();
                command.SetView(this);
                _refreshCommand = command;
            }

            return _refreshCommand;
        }
    }

    public virtual CommandBase? OpenDevToolsWindowCommand
    {
        get
        {
            if (_openDevToolsWindowCommand == null)
            {
                var command = LifetimeScope.Resolve<OpenDevToolsWindowCommand>();
                command.SetView(this);
                _openDevToolsWindowCommand = command;
            }

            return _openDevToolsWindowCommand;
        }
    }

    public virtual CommandBase? HomePageCommand
    {
        get
        {
            if (_homePageCommand == null)
            {
                var command = LifetimeScope.Resolve<HomePageCommand>();
                command.SetView(this);
                _homePageCommand = command;
            }

            return _homePageCommand;
        }
    }

    private bool IsMenuBarSetuped { get; set; }

    public virtual bool IsMenuBarVisible
    {
        get => _isMenuBarVisible;
        set
        {
            if (_isMenuBarVisible == value)
            {
                return;
            }

            _isMenuBarVisible = value;
            OnPropertyChanged();
        }
    }

    protected virtual bool IsMenuBarToggleInContextMenu => true;

    protected virtual ExtendedMenuItem[] WebViewHostBaseExtendedMenuItems { get; } = [];

    protected virtual PluginExtendedMenuItem[] GetPluginMenuItems()
    {
        return [];
    }

    internal void RaiseMenuBarCommandsCanExecuteChanged()
    {
        GoBackCommand?.RaiseCanExecuteChanged();
        GoForwardCommand?.RaiseCanExecuteChanged();
        RefreshCommand?.RaiseCanExecuteChanged();
        OpenDevToolsWindowCommand?.RaiseCanExecuteChanged();
        HomePageCommand?.RaiseCanExecuteChanged();
    }

    protected void SetupMenuBar()
    {
        if (IsMenuBarSetuped)
        {
            Debugger.Break();
            return;
        }

        IsMenuBarSetuped = true;

        var menuBarView = LifetimeScope.Resolve<MenuBarView>(
            new TypedParameter(typeof(ExtendedMenuItem[]), WebViewHostBaseExtendedMenuItems),
            new TypedParameter(typeof(PluginExtendedMenuItem[]), GetPluginMenuItems()));
        menuBarView.DataContext = this;

        MainGrid.Children.Add(menuBarView);
    }

    public bool CanGoBack()
    {
        if (CoreWebView2 == null)
        {
            return false;
        }

        return CoreWebView2.CanGoBack;
    }

    public bool CanGoForward()
    {
        if (CoreWebView2 == null)
        {
            return false;
        }

        return CoreWebView2.CanGoForward;
    }

    public void GoBack()
    {
        CoreWebView2?.GoBack();
    }

    public void GoForward()
    {
        CoreWebView2?.GoForward();
    }

    private void OnMenuBarContextMenuRequested(object? sender, CoreWebView2ContextMenuRequestedEventArgs e)
    {
        if (!IsMenuBarToggleInContextMenu)
        {
            return;
        }

        var environment = CoreWebView2.Environment;
        var menuItems = e.MenuItems;

        if (menuItems.Count > 0
            && menuItems[^1].Kind != CoreWebView2ContextMenuItemKind.Separator)
        {
            menuItems.Add(environment.CreateContextMenuItem(
                string.Empty, null, CoreWebView2ContextMenuItemKind.Separator));
        }

        var menuBarItem = environment.CreateContextMenuItem(
            L.T("Show Menu Bar"), null, CoreWebView2ContextMenuItemKind.CheckBox);
        menuBarItem.IsChecked = IsMenuBarVisible;
        menuBarItem.CustomItemSelected += (_, _) => IsMenuBarVisible = !IsMenuBarVisible;
        menuItems.Add(menuBarItem);
    }
}