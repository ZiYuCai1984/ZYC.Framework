using System.Reactive.Disposables.Fluent;
using Autofac;
using Microsoft.Web.WebView2.Core;
using ZYC.Framework.Abstractions.WebView2;
using ZYC.Framework.Core;

namespace ZYC.Framework.WebView2;

public partial class WebViewHostBase
{
    private readonly Dictionary<IWebView2ScriptsProvider, InjectedWebView2Scripts> _injectedWebView2Scripts = new();

    private readonly SemaphoreSlim _webViewScriptsLock = new(1, 1);

    private bool _hasWebView2ScriptsProviders;

    private IWebView2Script[] _matchedWebView2Scripts = [];

    /// <summary>
    ///     Gets a value indicating whether this host injects the scripts of every registered
    ///     <see cref="IWebView2ScriptsProvider" /> into the documents it loads.
    /// </summary>
    protected virtual bool IsWebView2ScriptsEnabled => true;

    /// <summary>
    ///     Gets a value indicating whether this host injects scripts and at least one
    ///     <see cref="IWebView2ScriptsProvider" /> is registered.
    /// </summary>
    public bool HasWebView2ScriptsProviders
    {
        get => _hasWebView2ScriptsProviders;
        private set
        {
            if (_hasWebView2ScriptsProviders == value)
            {
                return;
            }

            _hasWebView2ScriptsProviders = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the injected scripts that matched the current top-level document when its content started loading.
    /// </summary>
    /// <remarks>
    ///     Scripts only check the URL when a document is created, so the list does not change on same-document
    ///     navigations, such as <c>history.pushState</c>, and is empty on error pages.
    /// </remarks>
    public IWebView2Script[] MatchedWebView2Scripts
    {
        get => _matchedWebView2Scripts;
        private set
        {
            _matchedWebView2Scripts = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Injects the scripts of every registered provider and follows their changes; must run before the first
    ///     navigation so that the scripts apply to it.
    /// </summary>
    private async Task EnsureWebView2ScriptsAsync()
    {
        if (!IsWebView2ScriptsEnabled)
        {
            return;
        }

        IWebView2ScriptsProvider[] providers;
        try
        {
            providers = LifetimeScope.Resolve<IWebView2ScriptsProvider[]>();
        }
        catch (Exception e)
        {
            Logger.Error(e);
            return;
        }

        if (providers.Length == 0)
        {
            return;
        }

        var coreWebView2 = CoreWebView2;
        EventDisposables.Hook(
                () => coreWebView2.ContentLoading += OnWebView2ScriptsContentLoading,
                () => coreWebView2.ContentLoading -= OnWebView2ScriptsContentLoading)
            .DisposeWith(CompositeDisposable);

        HasWebView2ScriptsProviders = true;

        foreach (var provider in providers)
        {
            EventHandler<WebView2ScriptsChangedEventArgs> handler = (_, e) => OnWebView2ScriptsChanged(provider, e);
            EventDisposables.Hook(
                    () => provider.ScriptsChanged += handler,
                    () => provider.ScriptsChanged -= handler)
                .DisposeWith(CompositeDisposable);

            try
            {
                await InjectWebView2ScriptsAsync(provider);
            }
            catch (Exception e)
            {
                Logger.Error(e);
            }
        }
    }

    /// <summary>
    ///     Replaces the scripts this host injected for <paramref name="provider" /> with its current scripts.
    ///     They apply to documents created from now on.
    /// </summary>
    private async Task InjectWebView2ScriptsAsync(IWebView2ScriptsProvider provider)
    {
        await _webViewScriptsLock.WaitAsync();
        try
        {
            if (Disposing || IsCoreWebView2Null())
            {
                return;
            }

            if (_injectedWebView2Scripts.Remove(provider, out var injected))
            {
                foreach (var injectedId in injected.Ids)
                {
                    CoreWebView2.RemoveScriptToExecuteOnDocumentCreated(injectedId);
                }
            }

            var ids = new List<string>();
            var scripts = new List<IWebView2Script>();
            try
            {
                foreach (var script in provider.GetScripts())
                {
                    ids.Add(await CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(script.Source));
                    scripts.Add(script);
                }
            }
            finally
            {
                _injectedWebView2Scripts[provider] = new InjectedWebView2Scripts(ids.ToArray(), scripts.ToArray());
            }
        }
        finally
        {
            _webViewScriptsLock.Release();
        }
    }

    private void OnWebView2ScriptsContentLoading(object? sender, CoreWebView2ContentLoadingEventArgs e)
    {
        try
        {
            if (e.IsErrorPage || Disposing || IsCoreWebView2Null())
            {
                MatchedWebView2Scripts = [];
                return;
            }

            var source = CoreWebView2.Source;
            MatchedWebView2Scripts = _injectedWebView2Scripts.Values
                .SelectMany(injected => injected.Scripts)
                .Where(script => script.IsMatch(source))
                .ToArray();
        }
        catch (Exception ex)
        {
            Logger.Error(ex);
            MatchedWebView2Scripts = [];
        }
    }

    private void OnWebView2ScriptsChanged(IWebView2ScriptsProvider provider, WebView2ScriptsChangedEventArgs e)
    {
        Dispatcher.InvokeAsync(() => OnWebView2ScriptsChangedAsync(provider, e));
    }

    private async Task OnWebView2ScriptsChangedAsync(IWebView2ScriptsProvider provider, WebView2ScriptsChangedEventArgs e)
    {
        try
        {
            if (Disposing || IsCoreWebView2Null())
            {
                return;
            }

            await InjectWebView2ScriptsAsync(provider);

            if (!e.IsReloadRequested || Disposing || IsCoreWebView2Null())
            {
                return;
            }

            var source = CoreWebView2.Source;
            if (e.ChangedScripts.Any(script => script.IsMatch(source)))
            {
                CoreWebView2.Reload();
            }
        }
        catch (Exception ex)
        {
            Logger.Error(ex);
        }
    }

    private record InjectedWebView2Scripts(string[] Ids, IWebView2Script[] Scripts);
}
