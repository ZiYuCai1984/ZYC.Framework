using Autofac;
using Microsoft.Extensions.Logging;
using Microsoft.Web.WebView2.Core;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Modules.WebBrowser.Abstractions;

namespace ZYC.Framework.Modules.WebBrowser.UI;

[Register]
internal partial class WebBrowserView
{
    public WebBrowserView(
        IToastManager toastManager,
        ILogger<WebBrowserView> logger,
        IWebBrowserUriPolicy webBrowserUriPolicy,
        ITabManager tabManager,
        ILifetimeScope lifetimeScope,
        Uri uri,
        IWebTabItemInstance instance,
        WebBrowserConfig webBrowserConfig,
        WebBrowserState webBrowserState) : base(lifetimeScope)
    {
        ToastManager = toastManager;
        Logger = logger;
        WebBrowserUriPolicy = webBrowserUriPolicy;
        TabManager = tabManager;
        Uri = uri;
        Instance = instance;
        WebBrowserConfig = webBrowserConfig;
        WebBrowserState = webBrowserState;

        CustomBrowserArguments.AddRange(webBrowserConfig.CustomBrowserArguments);
    }

    private IToastManager ToastManager { get; }

    private ILogger<WebBrowserView> Logger { get; }

    private IWebBrowserUriPolicy WebBrowserUriPolicy { get; }

    private ITabManager TabManager { get; }

    private Uri Uri { get; set; }

    private bool IsNavigationReady { get; set; }

    private IWebTabItemInstance Instance { get; }

    private WebBrowserConfig WebBrowserConfig { get; }

    private WebBrowserState WebBrowserState { get; }

    /// <summary>
    ///     The <see cref="WebBrowserConfig.StartupUri" /> the current navigation was started for, until its favicon
    ///     is cached in <see cref="WebBrowserState" />; null when the navigation is not to the home page.
    /// </summary>
    private string? PendingHomePageUri { get; set; }

    protected override bool IsApplyFaviconChanged => true;

    public override string HomePageUri => WebBrowserConfig.StartupUri;

    protected override Task InternalWebViewHostLoadedAsync()
    {
        IsNavigationReady = true;
        return NavigateInTabAsync(Uri);
    }

    public Task NavigateInTabAsync(Uri uri)
    {
        if (Disposing)
        {
            throw new OperationCanceledException("The browser tab has been disposed.");
        }

        // Keep the latest request while WebView2 initializes. SourceChanged confirms the actual URI.
        Uri = uri;
        if (IsNavigationReady)
        {
            CoreWebView2.Navigate(uri.ToString());
        }

        return Task.CompletedTask;
    }

    protected override void OnDocumentTitleChanged(object? sender, object e)
    {
        base.OnDocumentTitleChanged(sender, e);
        Instance.SetTitle(CoreWebView2.DocumentTitle);
    }

    protected override Task InternalFaviconChangedAsync(object? sender, string base64)
    {
        Instance.SetIcon(base64);

        // Keep the first favicon of a home page navigation; later changes (e.g. unread badges) are not cached.
        if (PendingHomePageUri != null)
        {
            WebBrowserIconTools.UpdateIcon(WebBrowserConfig, WebBrowserState, PendingHomePageUri, base64);
            PendingHomePageUri = null;
        }

        return Task.CompletedTask;
    }

    protected override void OnNavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        base.OnNavigationStarting(sender, e);

        // A redirect continues the navigation it belongs to: the home page often redirects
        // (https://google.com -> https://www.google.com/), so only the requested URI is compared.
        if (e.IsRedirected)
        {
            return;
        }

        var startupUri = WebBrowserConfig.StartupUri;
        PendingHomePageUri = WebBrowserIconTools.IsHomePage(e.Uri, startupUri) ? startupUri : null;
    }


    protected override async void OnSourceChanged(object? sender, CoreWebView2SourceChangedEventArgs e)
    {
        //!WARNING Replaced the OnNavigationStarting
        try
        {
            base.OnSourceChanged(sender, e);

            var target = CoreWebView2.Source;
            await Instance.NotifyUriChangedAsync(new Uri(target));
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }


    protected override async void OnNewWindowRequested(
        object? sender,
        CoreWebView2NewWindowRequestedEventArgs e)
    {
        try
        {
            //!WARNING There appears to be a bug here.
            e.Handled = true;
            if (!WebBrowserUriPolicy.IsAllowed(new Uri(e.Uri)))
            {
                return;
            }

            await TabManager.NavigateAsync(e.Uri);
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }
}
