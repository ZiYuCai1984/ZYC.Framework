using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Event;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Settings.Abstractions;
using ZYC.Framework.TaskbarMenu;

namespace ZYC.Framework;

[RegisterSingleInstanceAs(typeof(MainWindowView), typeof(IRootGrid), typeof(IRootAdornerLayer))]
internal partial class MainWindowView : IRootGrid, IRootAdornerLayer
{
    public MainWindowView(
        ILifetimeScope lifetimeScope,
        TaskbarContextMenu taskbarContextMenu)
    {
        LifetimeScope = lifetimeScope;
        TaskbarContextMenu = taskbarContextMenu;

        InitializeComponent();

        this.OnFirstLoaded(OnMainWindowViewFirstLoaded);
    }

    private ILifetimeScope LifetimeScope { get; }

    private TaskbarContextMenu TaskbarContextMenu { get; }

    public object GetRootAdornerLayer()
    {
        return AdornerDecorator.AdornerLayer;
    }

    public object GetRootGrid()
    {
        return RootGrid;
    }

    private void OnMainWindowViewFirstLoaded()
    {
        if (!LifetimeScope.TryResolve<ISettingsManager>(out _))
        {
            LifetimeScope.Resolve<IToastManager>().PromptMessage(
                ToastMessage.Warn("Missing Settings module,some features don't work properly !!"));
        }


        LifetimeScope.PublishEvent(new MainWindowLoadedEvent());
    }
}