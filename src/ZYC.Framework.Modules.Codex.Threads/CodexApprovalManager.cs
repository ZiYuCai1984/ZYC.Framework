using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Event;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Abstractions.Workspace;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads;

/// <summary>
///     Tracks the threads that wait for an approval while their page is not in view, for the status bar. Its
///     subscription also keeps the session from declining requests while no thread page is open. Use on the UI thread
///     only.
/// </summary>
[RegisterSingleInstance]
internal class CodexApprovalManager : INotifyPropertyChanged, IDisposable
{
    private bool _isPopupOpen;

    private CodexApprovalThread[] _threads = [];

    public CodexApprovalManager(
        ILifetimeScope lifetimeScope,
        ICodexSession codexSession,
        IAppContext appContext,
        IEventAggregator eventAggregator)
    {
        LifetimeScope = lifetimeScope;
        CodexSession = codexSession;

        // Created while modules load, when ObserveOnUI is not available yet.
        CodexSession.ObserveApprovals()
            .ObserveOn(appContext.GetUISynchronizationContext())
            .Subscribe(OnApprovalRequested)
            .DisposeWith(CompositeDisposable);
        eventAggregator.Subscribe<FocusedTabItemChangedEvent>(_ => Refresh(), true)
            .DisposeWith(CompositeDisposable);
    }

    /// <summary>The waiting threads whose page is not in view, oldest request first.</summary>
    public CodexApprovalThread[] Threads
    {
        get => _threads;
        private set => SetProperty(ref _threads, value);
    }

    /// <summary>Opens when a thread is added to <see cref="Threads" />; the user can close and reopen it.</summary>
    public bool IsPopupOpen
    {
        get => _isPopupOpen;
        set => SetProperty(ref _isPopupOpen, value);
    }

    private ILifetimeScope LifetimeScope { get; }

    private ICodexSession CodexSession { get; }

    private CompositeDisposable CompositeDisposable { get; } = new();

    private List<CodexApprovalRequest> Requests { get; } = [];

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Dispose()
    {
        CompositeDisposable.Dispose();
    }

    private async void OnApprovalRequested(CodexApprovalRequest request)
    {
        Requests.Add(request);
        Refresh();
        // Unlike the decision itself, WhenAny does not throw when the request expires.
        await Task.WhenAny(request.Decision);
        Requests.Remove(request);
        Refresh();
    }

    private void Refresh()
    {
        var threads = Requests.Count == 0 ? [] : GetThreadsOutOfView();
        if (threads.SequenceEqual(Threads))
        {
            return;
        }

        var hasNewThread = threads.Any(thread => Threads.All(known => known.ThreadId != thread.ThreadId));
        Threads = threads;

        // Left as it is when threads only drop out, so a popup the user closed stays closed.
        if (hasNewThread)
        {
            IsPopupOpen = true;
        }
        else if (threads.Length == 0)
        {
            IsPopupOpen = false;
        }
    }

    private CodexApprovalThread[] GetThreadsOutOfView()
    {
        // Resolved here because the workspace manager is a view, which must not be created while modules load.
        var tabManager = LifetimeScope.Resolve<ITabManager>();
        var threadIdsInView = LifetimeScope.Resolve<IParallelWorkspaceManager>().GetWorkspaceDictionary().Keys
            .Select(workspaceId => tabManager.GetFocusedTabItemInstance(workspaceId))
            .OfType<CodexThreadTabItem>()
            .Select(tabItem => tabItem.ThreadId)
            .ToArray();

        return Requests.Select(request => request.ThreadId)
            .Distinct()
            .Except(threadIdsInView)
            .Select(threadId => new CodexApprovalThread(threadId,
                CodexSession.FindThread(threadId)?.Title ?? threadId))
            .ToArray();
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
