using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Windows.Input;
using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Event;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Menu;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads;

[RegisterSingleInstanceAs(typeof(CodexRecentThreadsMainMenuItemsProvider),
    typeof(ICodexRecentThreadsMainMenuItemsProvider))]
internal class CodexRecentThreadsMainMenuItemsProvider : MainMenuItemsProvider, ICodexRecentThreadsMainMenuItemsProvider,
    INotifyPropertyChanged, IDisposable
{
    private const int MaxCount = 10;

    private IMainMenuItem[] _subItems;

    public CodexRecentThreadsMainMenuItemsProvider(
        ILifetimeScope lifetimeScope,
        CodexRecentThreadsState codexRecentThreadsState,
        IEventAggregator eventAggregator) : base(lifetimeScope)
    {
        CodexRecentThreadsState = codexRecentThreadsState;
        Info = new MenuItemInfo
        {
            Title = "Recent Threads",
            Localization = false
        };

        _subItems = CreateSubItems();
        codexRecentThreadsState.ObserveProperty(nameof(CodexRecentThreadsState.Threads))
            .Subscribe(_ => RefreshSubItems())
            .DisposeWith(CompositeDisposable);

        // Preloading selects every restored tab once.
        eventAggregator.Subscribe<TabItemsPreloadCompletedEvent>(_ =>
        {
            eventAggregator.Subscribe<FocusedTabItemChangedEvent>(OnFocusedTabItemChanged, true)
                .DisposeWith(CompositeDisposable);
        }).DisposeWith(CompositeDisposable);
    }

    private CodexRecentThreadsState CodexRecentThreadsState { get; }

    private CompositeDisposable CompositeDisposable { get; } = new();

    public override MenuItemInfo Info { get; }

    public override IMainMenuItem[] SubItems => _subItems;

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Dispose()
    {
        CompositeDisposable.Dispose();
    }

    private void OnFocusedTabItemChanged(FocusedTabItemChangedEvent e)
    {
        if (CompositeDisposable.IsDisposed || e.TabItemInstance is not CodexThreadTabItem item)
        {
            return;
        }

        // Keep listening after focus moves away, without retaining closed tabs or subscribing twice.
        PropertyChangedEventManager.RemoveHandler(item, OnThreadTitleChanged, nameof(item.Title));
        PropertyChangedEventManager.AddHandler(item, OnThreadTitleChanged, nameof(item.Title));

        AddRecentThread(item);
    }

    private void AddRecentThread(CodexThreadTabItem item)
    {
        var threads = CodexRecentThreadsState.Threads;
        var title = item.Title == item.ThreadId
            ? threads.FirstOrDefault(thread => thread.ThreadId == item.ThreadId)?.Title ?? item.ThreadId
            : item.Title;
        var recent = new CodexRecentThread(item.ThreadId, title);
        if (threads.FirstOrDefault() == recent)
        {
            return;
        }

        CodexRecentThreadsState.Threads = threads
            .Where(thread => thread.ThreadId != item.ThreadId)
            .Prepend(recent)
            .Take(MaxCount)
            .ToArray();
    }

    private void OnThreadTitleChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!CompositeDisposable.IsDisposed && sender is CodexThreadTabItem item)
        {
            UpdateTitle(item);
        }
    }

    private void UpdateTitle(CodexThreadTabItem item)
    {
        var threads = CodexRecentThreadsState.Threads;
        var index = Array.FindIndex(threads, thread => thread.ThreadId == item.ThreadId);
        if (index < 0 || item.Title == item.ThreadId || threads[index].Title == item.Title)
        {
            return;
        }

        var updated = threads.ToArray();
        updated[index] = updated[index] with { Title = item.Title };
        CodexRecentThreadsState.Threads = updated;
    }

    private void RefreshSubItems()
    {
        var wasEmpty = _subItems.Length == 0;
        _subItems = CreateSubItems();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SubItems)));
        if (wasEmpty != (_subItems.Length == 0))
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }

    private IMainMenuItem[] CreateSubItems()
    {
        return CodexRecentThreadsState.Threads
            .Take(MaxCount)
            .Select((thread, index) => LifetimeScope.Resolve<CodexRecentThreadMainMenuItem>(
                new TypedParameter(typeof(int), index),
                new TypedParameter(typeof(CodexRecentThread), thread)))
            .ToArray<IMainMenuItem>();
    }
}
