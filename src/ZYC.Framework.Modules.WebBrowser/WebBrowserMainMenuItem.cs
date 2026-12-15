using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Runtime.CompilerServices;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.WebBrowser.Abstractions;

namespace ZYC.Framework.Modules.WebBrowser;

[RegisterSingleInstance]
public class WebBrowserMainMenuItem : MainMenuItem, INotifyPropertyChanged, IDisposable
{
    public WebBrowserMainMenuItem(
        ITabManager tabManager,
        WebBrowserConfig webBrowserConfig,
        WebBrowserState webBrowserState)
    {
        WebBrowserState = webBrowserState;

        // Read the home page on each click, so a changed StartupUri applies without a restart.
        Command = new RelayCommand(
            _ => true,
            _ => tabManager.NavigateAsync(new Uri(webBrowserConfig.StartupUri)));
        Info = new MenuItemInfo
        {
            Title = WebBrowserModuleConstants.MenuTitle,
            Icon = WebBrowserModuleConstants.MenuIcon
        };

        webBrowserState.ObserveProperty(nameof(WebBrowserState.Icon))
            .Subscribe(_ => OnPropertyChanged(nameof(Icon)))
            .DisposeWith(CompositeDisposable);
    }

    private CompositeDisposable CompositeDisposable { get; } = new();

    private WebBrowserState WebBrowserState { get; }

    /// <summary>
    ///     The favicon of <see cref="WebBrowserConfig.StartupUri" /> cached in <see cref="WebBrowserState" />.
    /// </summary>
    public override string Icon => WebBrowserState.Icon;

    public void Dispose()
    {
        CompositeDisposable.Dispose();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
