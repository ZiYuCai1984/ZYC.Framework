using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using Autofac;
using Microsoft.Web.WebView2.Core;
using ZYC.CoreToolkit;
using ZYC.CoreToolkit.WebView2;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Core;

namespace ZYC.Framework.WebView2;

// ReSharper disable VirtualMemberNeverOverridden.Global
// ReSharper disable UnusedMember.Global
public abstract partial class WebViewHostBase : UserControl,
    IDisposable,
    INotifyPropertyChanged
{
    private CoreWebView2BrowserExtension[] _coreWebView2BrowserExtensions = [];

    protected WebViewHostBase(
        ILifetimeScope lifetimeScope)
    {
        ComponentTools.TryCallInitializeComponent(this);

        LifetimeScope = lifetimeScope;

        Logger = lifetimeScope.Resolve<IAppLogger<WebViewHostBase>>();
        AppContext = lifetimeScope.Resolve<IAppContext>();

        EventDisposables.Hook(
                () => Loaded += OnWebViewHostLoaded,
                () => Loaded -= OnWebViewHostLoaded)
            .DisposeWith(CompositeDisposable);

        WebView2 = new Microsoft.Web.WebView2.Wpf.WebView2();

        Margin = new Thickness(0);
        Padding = new Thickness(0);

        MainGrid = new Grid();
        MainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        MainGrid.RowDefinitions.Add(new RowDefinition());

        //!WARNING Design defeat !!
        SetupMenuBar();

        WebView2.SetValue(Grid.RowProperty, 1);
        MainGrid.Children.Add(WebView2);

        Content = MainGrid;
    }

    protected ILifetimeScope LifetimeScope { get; }

    private Grid MainGrid { get; }

    protected HttpClient InnerHttpClient { get; } = new();

    private IAppLogger<WebViewHostBase> Logger { get; }

    private IAppContext AppContext { get; }

    private CompositeDisposable CompositeDisposable { get; } = new();

    protected CoreWebView2 CoreWebView2 => WebView2.CoreWebView2;

    public CoreWebView2CookieManager CookieManager => CoreWebView2.CookieManager;

    protected virtual IReadOnlyList<string> BuiltInBrowserArguments { get; } =
    [
        "--unsafely-disable-devtools-self-xss-warnings",
        "--webview-disable-safebrowsing-support"
    ];


    protected string AdditionalBrowserArguments =>
        string.Join(" ",
            BuiltInBrowserArguments
                .Concat(CustomBrowserArguments)
                .Where(s => !string.IsNullOrWhiteSpace(s)));

    /// <summary>
    ///     !WARNING Not use WebView2CompositionControl !!
    /// </summary>
    public Microsoft.Web.WebView2.Wpf.WebView2 WebView2 { get; }

    private TaskCompletionSource? NavigateTaskCompletionSource { get; set; }

    private bool FirstRending { get; set; } = true;


    /// <summary>
    ///     Gets the list of custom browser command-line arguments.
    ///     <para>
    ///         Examples:
    ///         --ignore-certificate-errors,
    ///         --proxy-server=http://localhost:10808,
    ///         --disable-web-security
    ///         --load-extension="C:\extensions\ext1,C:\extensions\ext2,C:\extensions\ext3"
    ///     </para>
    /// </summary>
    /// <remarks>
    ///     !WARNING If any arguments are added to this list, you MUST override <see cref="WebView2UserDataFolder" /> to
    ///     provide a unique folder path.
    ///     WebView2 does not support sharing the same User Data Folder (UDF) between instances
    ///     that use different command-line arguments, which will trigger a COMException (0x8007139F).
    /// </remarks>
    protected List<string> CustomBrowserArguments { get; } = new();

    /// <summary>
    ///     Gets the path for the WebView2 User Data Folder (UDF).
    /// </summary>
    /// <remarks>
    ///     This property must be overridden to return a unique path if <see cref="CustomBrowserArguments" />
    ///     are customized. This ensures that this instance maintains its own browser process environment
    ///     and avoids state conflicts with other WebView2 instances.
    /// </remarks>
    protected virtual string WebView2UserDataFolder => AppContext.GetDefaultWebView2UserDataFolder();


    protected virtual bool IsApplyFaviconChanged { get; set; }

    public CoreWebView2BrowserExtension[] CoreWebView2BrowserExtensions
    {
        get => _coreWebView2BrowserExtensions;
        set
        {
            _coreWebView2BrowserExtensions = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;


    public async Task RefreshAsync()
    {
        await NavigateAsync(CoreWebView2.Source);
    }

    public async Task<string> ExecuteScriptAsync(string script)
    {
        return await CoreWebView2.ExecuteScriptAsync(script);
    }

    protected virtual Task<CoreWebView2Environment> GetCoreWebView2Environment()
    {
        var options = new CoreWebView2EnvironmentOptions
        {
            AdditionalBrowserArguments = AdditionalBrowserArguments,
            AreBrowserExtensionsEnabled = true,
            IsCustomCrashReportingEnabled = false
        };
        ApplyDevToolsPreferences(WebView2UserDataFolder);
        return CoreWebView2Environment.CreateAsync(
            null,
            WebView2UserDataFolder,
            options);
    }


    public async Task NavigateAsync(string uri)
    {
        NavigateTaskCompletionSource = new TaskCompletionSource();

        try
        {
            CoreWebView2.Navigate(uri);
            await NavigateTaskCompletionSource.Task;
        }
        catch (Exception e)
        {
            Logger.Error(e);

            //!WARNING Here CoreWebView2 may be empty !!
            // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if (CoreWebView2 != null)
            {
                CoreWebView2.NavigateToString(e.ToString());
            }
            else
            {
                Content = ResolveErrorView(e);
            }
        }

        NavigateTaskCompletionSource = null;
    }

    public async Task NavigateAsync(Uri uri)
    {
        await NavigateAsync(uri.ToString());
    }


    protected virtual async Task OnWebViewHostLoaded()
    {
        if (!FirstRending)
        {
            return;
        }

        FirstRending = false;

        var env = await GetCoreWebView2Environment();
        await WebView2.EnsureCoreWebView2Async(env);

        OnWebViewHostApplySettings();

        HookEvent();

        await EnsurePrivateBrowserExtensionsAsync();

        await EnsureWebView2ScriptsAsync();

        CoreWebView2BrowserExtensions = (await CoreWebView2.Profile.GetBrowserExtensionsAsync()).ToArray();

        await InternalWebViewHostLoadedAsync();
    }

    protected virtual void OnWebViewHostApplySettings()
    {
        CoreWebView2.Settings.IsReputationCheckingRequired = false;
        CoreWebView2.Settings.HiddenPdfToolbarItems = CoreWebView2PdfToolbarItems.None;
    }

    private IErrorView? ResolveErrorView(Exception e)
    {
        if (Disposing)
        {
            return null;
        }

        return LifetimeScope.Resolve<IErrorView>(new TypedParameter(typeof(Exception), e));
    }

    private async void OnWebViewHostLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var dllPath = Path.Combine(
                AppContext.GetCurrentDirectory(),
                "runtimes",
                "win-x64",
                "native",
                "WebView2Loader.dll");
            NativeDllLoaderTools.LoadFrom(dllPath);

            await OnWebViewHostLoaded();
        }
        catch (Exception ex)
        {
            Logger.Error(ex);
            Content = ResolveErrorView(ex);
        }
    }

    public void DeleteAllCookies()
    {
        CoreWebView2.CookieManager.DeleteAllCookies();
    }

    public async Task ClearBrowsingDataAsync()
    {
        await CoreWebView2.Profile.ClearBrowsingDataAsync();
    }

    protected virtual Task InternalWebViewHostLoadedAsync()
    {
        return Task.CompletedTask;
    }

    protected virtual Task InternalFaviconChangedAsync(object? sender, string base64)
    {
        return Task.CompletedTask;
    }

    // ReSharper disable once UnusedParameter.Local
    private void EventDebug([CallerMemberName] string caller = "")
    {
        //Logger.Debug($"Event: {caller}");
    }

    public void OpenDevToolsWindow()
    {
        CoreWebView2.OpenDevToolsWindow();
    }

    public static bool TryCreateCookie(
        string cookieString,
        string currentUrl,
        CoreWebView2CookieManager cookieManager,
        out CoreWebView2Cookie? cookie)
    {
        cookie = null;

        var cookieDict = WebView2Tools.ParseCookie(cookieString);

        if (!cookieDict.TryGetValue("Name", out var name) ||
            !cookieDict.TryGetValue("Value", out var cookieValue))
        {
            return false;
        }

        var uri = new Uri(currentUrl);

        var domain = cookieDict.ContainsKey("Domain") ? cookieDict["Domain"] : uri.Host;
        var path = cookieDict.ContainsKey("Path") ? cookieDict["Path"] : "/";

        try
        {
            cookie = cookieManager.CreateCookie(name, cookieValue, domain, path);
        }
        catch
        {
            return false;
        }

        if (cookieDict.TryGetValue("Max-Age", out var maxAgeStr) &&
            int.TryParse(maxAgeStr, out var maxAgeSeconds))
        {
            cookie.Expires = DateTime.UtcNow.AddSeconds(maxAgeSeconds);
        }
        else if (cookieDict.TryGetValue("Expires", out var expiresStr) &&
                 DateTime.TryParse(
                     expiresStr,
                     CultureInfo.InvariantCulture,
                     DateTimeStyles.AdjustToUniversal,
                     out var expires))
        {
            cookie.Expires = expires.ToUniversalTime();
        }

        cookie.IsSecure = cookieDict.ContainsKey("Secure");
        cookie.IsHttpOnly = cookieDict.ContainsKey("HttpOnly");

        if (cookieDict.TryGetValue("SameSite", out var sameSiteStr))
        {
            switch (sameSiteStr.ToLowerInvariant())
            {
                case "strict":
                    cookie.SameSite = CoreWebView2CookieSameSiteKind.Strict;
                    break;
                case "lax":
                    cookie.SameSite = CoreWebView2CookieSameSiteKind.Lax;
                    break;
                case "none":
                    cookie.SameSite = CoreWebView2CookieSameSiteKind.None;
                    break;
                default:
                    cookie.SameSite = CoreWebView2CookieSameSiteKind.None;
                    break;
            }
        }

        return true;
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }



}