using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using ZYC.CoreToolkit;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Event;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.State;

namespace ZYC.Framework.Core.Commands;

[RegisterSingleInstance]
public class RestartCommand : CommandBase, IDisposable
{
    private const int ErrorCancelled = 1223;

    public RestartCommand(
        IAppContext appContext,
        IEventAggregator eventAggregator,
        IAppLogger<RestartCommand> logger,
        DesktopWindowState desktopWindowState,
        IDataFileManager dataFileManager,
        IToastManager toastManager)
    {
        AppContext = appContext;
        Logger = logger;
        DesktopWindowState = desktopWindowState;
        DataFileManager = dataFileManager;
        ToastManager = toastManager;

        eventAggregator.Subscribe<SetPreventExitCommandExecutedEvent>(OnSetPreventExitCommandExecuted)
            .DisposeWith(CompositeDisposable);
    }


    private CompositeDisposable CompositeDisposable { get; } = new();

    protected virtual bool IsAdministrator => false;

    private IAppContext AppContext { get; }

    private IAppLogger<RestartCommand> Logger { get; }

    private DesktopWindowState DesktopWindowState { get; }

    private IDataFileManager DataFileManager { get; }

    private IToastManager ToastManager { get; }

    public void Dispose()
    {
        CompositeDisposable.Dispose();
    }

    private void OnSetPreventExitCommandExecuted(SetPreventExitCommandExecutedEvent obj)
    {
        RaiseCanExecuteChanged();
    }


    public override bool CanExecute(object? parameter)
    {
        return !DesktopWindowState.IsPreventExit;
    }

    protected override void InternalExecute(object? parameter)
    {
        try
        {
            //!WARNING Must save before starting the new instance: it reads the settings at startup and waits
            //!WARNING only 3 seconds on the single-instance mutex for this process to exit.
            //!WARNING FocusExitProcess skips the Exit event, so the data files are flushed here.
            DataFileManager.FlushAll();
            AppContext.SaveAllConfig();
            AppContext.SaveAllState();

            var filePath = AppContext.GetProcessFilePath();
            var argumentString = AppContext.GetArgumentString();

            ProcessTools.Start(filePath, argumentString, IsAdministrator);
        }
        catch (Win32Exception e) when (e.NativeErrorCode == ErrorCancelled)
        {
            //!WARNING The user declined the UAC prompt.
            return;
        }
        catch (Exception e)
        {
            ToastManager.PromptException(e, Logger);
            return;
        }

        AppContext.FocusExitProcess();
    }
}