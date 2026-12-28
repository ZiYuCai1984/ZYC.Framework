using Autofac;
using System.Diagnostics;
using System.IO;
using System.Reactive.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using ZYC.CoreToolkit;
using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.CoreToolkit.Extensions.Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.CoreToolkit.Extensions.Settings;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Config;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.State;
using ZYC.Framework.Core;
using ZYC.Framework.Overlay;

namespace ZYC.Framework;

[RegisterSingleInstanceAs(typeof(AppContext), typeof(IAppContext))]
internal partial class AppContext : IAppContext
{
    public AppContext(
        AppState appState,
        ILifetimeScope lifetimeScope,
        ModuleBase[] modules,
        IAppLogger<AppContext> logger,
        AppConfig appConfig)
    {
        InitializeComponent();

        AppState = appState;
        LifetimeScope = lifetimeScope;
        Modules = modules;
        Logger = logger;
        AppConfig = appConfig;

        DispatcherUnhandledException += OnAppDispatcherUnhandledException;

        AppDomain.CurrentDomain.UnhandledException += OnAppDomainExceptionUnhandled;
        TaskScheduler.UnobservedTaskException += OnTaskExceptionUnhandled;


        appConfig.ObserveProperty(nameof(Abstractions.Config.AppConfig.StartAtBoot))
            .Throttle(TimeSpan.FromMilliseconds(200))
            .Subscribe(_ =>
            {
                try
                {
                    if (appConfig.StartAtBoot)
                    {
                        ShortcutTools.AddToStartupFolder();
                    }
                    else
                    {
                        ShortcutTools.RemoveFromStartupFolder();
                    }
                }
                catch (Exception e)
                {
                    logger.Error(e);
                }
            });


        appConfig.ObserveProperty(nameof(Abstractions.Config.AppConfig.DesktopShortcut))
            .Throttle(TimeSpan.FromMilliseconds(200))
            .Subscribe(_ =>
            {
                try
                {
                    if (appConfig.DesktopShortcut)
                    {
                        CreateDesktopShortcut();
                    }
                    else
                    {
                        var fileNameWithoutExe = IOTools.GetFileName(
                            GetProcessFileName(),
                            false);

                        ShortcutTools.Delete($"{fileNameWithoutExe}.lnk");
                    }
                }
                catch (Exception e)
                {
                    logger.Error(e);
                }
            });



        appConfig.ObserveProperty(nameof(Abstractions.Config.AppConfig.AssociateUriScheme))
            .Throttle(TimeSpan.FromMilliseconds(200))
            .Subscribe(_ =>
            {
                try
                {
                    var executablePath = GetProcessFilePath();
                    if (appConfig.AssociateUriScheme)
                    {
                        UriSchemeAssociationTools.Associate(
                            ProductInfo.Scheme,
                            ProductInfo.ProductName,
                            executablePath);
                    }
                    else
                    {
                        UriSchemeAssociationTools.Remove(ProductInfo.Scheme);
                    }
                }
                catch (Exception e)
                {
                    logger.Error(e);
                }
            });
    }

    private AppState AppState { get; }

    private ILifetimeScope LifetimeScope { get; }

    private ModuleBase[] Modules { get; }

    private IAppLogger<AppContext> Logger { get; }

    private AppConfig AppConfig { get; }

    private static SynchronizationContext? UISynchronizationContext { get; set; }

    private static void CreateDesktopShortcut()
    {
        var iconPath = IconTools.OverrideIconPath;
        if (string.IsNullOrWhiteSpace(iconPath))
        {
            ShortcutTools.CreateFromCurrentProcess();
            return;
        }

        var exeFullName = ProcessTools.GetCurrentExeFullName();

        ShortcutTools.Create(
            IOTools.GetExecutingFolder(),
            IOTools.GetFileName(exeFullName, true),
            $"{IOTools.GetFileName(exeFullName, false)}.lnk",
            iconPath);
    }

    public void SaveAllConfig()
    {
        var settingsFolder = GetSettingsDirectory();

        var configs = LifetimeScope.Resolve<IConfig[]>();
        foreach (var config in configs)
        {
            SettingsTools.SetToFolderGeneric(settingsFolder, config);
        }
    }

    public void SaveAllState()
    {
        var settingsFolder = GetSettingsDirectory();

        var states = LifetimeScope.Resolve<IState[]>();
        foreach (var state in states)
        {
            SettingsTools.SetToFolderGeneric(settingsFolder, state);
        }
    }

    public void UpdateStartupVersion(string version)
    {
        AppState.StartupVersion = version;
        Logger.Warn($"Switch startup version -> {version}");

        SettingsTools.SetToFolderGeneric(GetSettingsDirectory(), AppState);
    }

    public SynchronizationContext GetUISynchronizationContext()
    {
        if (UISynchronizationContext != null)
        {
            return UISynchronizationContext;
        }

        InvokeOnUIThread(() =>
        {
            UISynchronizationContext = SynchronizationContext.Current
                                       ?? new DispatcherSynchronizationContext();
        });

        return UISynchronizationContext!;
    }

    public void InvokeOnUIThread(Action action)
    {
        Dispatcher.Invoke(action);
    }

    public async Task InvokeOnUIThreadAsync(Func<Task> func)
    {
        var taskCompletionSource = new TaskCompletionSource();

        Dispatcher.Invoke(() =>
        {
            func.Invoke().ContinueWith(_ =>
            {
                taskCompletionSource.SetResult();
            });
        });

        await taskCompletionSource.Task;
    }

    public async Task<T> InvokeOnUIThreadAsync<T>(Func<Task<T>> func)
    {
        var taskCompletionSource = new TaskCompletionSource<T>();

        Dispatcher.Invoke(() =>
        {
            func.Invoke().ContinueWith(t =>
            {
                taskCompletionSource.SetResult(t.Result);
            });
        });

        return await taskCompletionSource.Task;
    }

    string IAppContext.GetSettingsDirectory()
    {
        return GetSettingsDirectory();
    }

    public string GetDefaultWebView2UserDataFolder()
    {
        return Path.Combine(GetSettingsDirectory(), $"{GetProcessFileName()}.WebView2");
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
        InputManager.Current.PostProcessInput += OnFireworkInput;
        base.OnStartup(e);
    }

    private void OnFireworkInput(object sender, ProcessInputEventArgs e)
    {
        if (e.StagingItem.Input is not MouseButtonEventArgs { ChangedButton: MouseButton.Left } mouse
            || mouse.RoutedEvent != Mouse.PreviewMouseDownEvent
            || !AppConfig.EnableClickFireworks)
        {
            return;
        }

        try
        {
            var target = FireworkAdorner.FindTarget(mouse.OriginalSource as DependencyObject);
            if (target == null)
            {
                return;
            }

            var position = mouse.GetPosition(target);
            Dispatcher.BeginInvoke(DispatcherPriority.Background,
                new Action(() => ShowFirework(target, position)));
        }
        catch (Exception ex)
        {
            LifetimeScope.Resolve<IToastManager>().PromptException(ex, Logger);
        }
    }

    private void ShowFirework(UIElement target, Point position)
    {
        if (!AppConfig.EnableClickFireworks || Dispatcher.HasShutdownStarted || !target.IsVisible)
        {
            return;
        }

        try
        {
            FireworkAdorner.Show(target, position);
        }
        catch (Exception ex)
        {
            LifetimeScope.Resolve<IToastManager>().PromptException(ex, Logger);
        }
    }

    private Assembly? OnAssemblyResolve(object? sender, ResolveEventArgs args)
    {
        var message = $"Resolve <{args.Name}>";

        Logger.Info(message);


#if DEBUG
        Trace.WriteLine(message);
#endif


        return null;
    }
}