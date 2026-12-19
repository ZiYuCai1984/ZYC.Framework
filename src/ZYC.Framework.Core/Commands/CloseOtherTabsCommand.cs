using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.State;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Abstractions.Workspace;

namespace ZYC.Framework.Core.Commands;

[RegisterSingleInstance]
internal class CloseOtherTabsCommand : AsyncCommandBase<ITabItemInstance>
{
    public CloseOtherTabsCommand(
        ITabManager tabManager,
        TabItemLockState tabItemLockState,
        IParallelWorkspaceManager parallelWorkspaceManager)
    {
        TabManager = tabManager;
        TabItemLockState = tabItemLockState;
        ParallelWorkspaceManager = parallelWorkspaceManager;
    }

    private ITabManager TabManager { get; }

    private TabItemLockState TabItemLockState { get; }

    private IParallelWorkspaceManager ParallelWorkspaceManager { get; }

    protected override async Task InternalExecuteAsync(ITabItemInstance parameter)
    {
        var workspace = TabManager.GetTabItemInstanceWorkspace(parameter);
        var tabInstances = TabManager.GetTabItemInstances(workspace.Id);

        foreach (var tabInstance in tabInstances)
        {
            if (tabInstance == parameter)
            {
                continue;
            }

            await TabManager.CloseAsync(tabInstance);
        }
    }

    protected override bool InternalCanExecute(ITabItemInstance? parameter)
    {
        if (parameter == null)
        {
            return false;
        }

        //!WARNING parameter may be a tab that is already closed. Header context menu items are recreated every time
        // the menu opens and subscribe weakly to this singleton command's CanExecuteChanged, so items of closed tabs
        // are still queried until they are collected (e.g. by RaiseCanExecuteChanged when IsExecuting is reset after
        // this command closes them). Do not call TabManager.GetTabItemInstanceWorkspace here: it throws for a closed
        // tab, and the exception escapes AsyncCommandBase.Execute (async void) and terminates the process.
        foreach (var workspaceId in ParallelWorkspaceManager.GetWorkspaceDictionary().Keys)
        {
            var tabInstances = TabManager.GetTabItemInstances(workspaceId);
            if (!tabInstances.Contains(parameter))
            {
                continue;
            }

            return tabInstances.Any(t => t != parameter
                                         && !TabItemLockState.TabItems.Contains(t.TabReference));
        }

        return false;
    }
}