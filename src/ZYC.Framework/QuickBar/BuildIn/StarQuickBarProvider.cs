using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Config;
using ZYC.Framework.Abstractions.Event;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Abstractions.QuickBar;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Settings.Abstractions;

namespace ZYC.Framework.QuickBar.BuildIn;

[RegisterSingleInstanceAs(typeof(IStarQuickBarItemsProvider))]
internal class StarQuickBarProvider : IStarQuickBarItemsProvider
{
    private ISettingsManager? _settingsManager;

    public StarQuickBarProvider(
        IToastManager toastManager,
        IEventAggregator eventAggregator,
        ITabManager tabManager,
        ILifetimeScope lifetimeScope,
        StarQuickBarConfig starQuickBarConfig)
    {
        ToastManager = toastManager;
        EventAggregator = eventAggregator;
        TabManager = tabManager;

        LifetimeScope = lifetimeScope;
        StarQuickBarConfig = starQuickBarConfig;

        QuickMenuTitleItems = LoadFromConfig();
    }

    private ISettingsManager? SettingsManager
    {
        get
        {
            if (_settingsManager != null)
            {
                return _settingsManager;
            }

            if (LifetimeScope.TryResolve<ISettingsManager>(out var settingsManager))
            {
                _settingsManager = settingsManager;
            }

            return _settingsManager;
        }
    }

    private IToastManager ToastManager { get; }
    private IEventAggregator EventAggregator { get; }

    private ITabManager TabManager { get; }

    private ILifetimeScope LifetimeScope { get; }

    private StarQuickBarConfig StarQuickBarConfig { get; }

    private StarQuickBarItem[] QuickMenuTitleItems { get; set; }

    public IQuickBarItem[] GetTitleMenuItems()
    {
        return [.. QuickMenuTitleItems];
    }

    public void AttachItem<T>() where T : IQuickBarItem
    {
        AttachItem(LifetimeScope.Resolve<T>());
    }

    public void AttachItem(IQuickBarItem item)
    {
        QuickMenuTitleItems = [.. QuickMenuTitleItems, (StarQuickBarItem)item];
        OnItemsChanged();
    }

    public void DetachItem<T>() where T : IQuickBarItem
    {
        DetachItems(item => item.GetType() == typeof(T));
    }

    public void DetachItem(IQuickBarItem item)
    {
        var index = Array.IndexOf<IQuickBarItem>(QuickMenuTitleItems, item);
        if (index < 0)
        {
            return;
        }

        var items = QuickMenuTitleItems.ToList();
        items.RemoveAt(index);
        QuickMenuTitleItems = items.ToArray();
        OnItemsChanged();
    }

    public bool CheckIsStarred(Uri uri)
    {
        return QuickMenuTitleItems.Any(item => UriTools.Equals(item.Uri, uri));
    }

    public void DetachMenuItem(Uri uri)
    {
        DetachItems(item => UriTools.Equals(item.Uri, uri));
    }

    private void DetachItems(Predicate<StarQuickBarItem> match)
    {
        var items = QuickMenuTitleItems.ToList();
        if (items.RemoveAll(match) > 0)
        {
            QuickMenuTitleItems = items.ToArray();
            OnItemsChanged();
        }
    }

    public void MoveUp(StarQuickBarItem item)
    {
        MoveItem(item, -1);
    }

    public void MoveDown(StarQuickBarItem item)
    {
        MoveItem(item, 1);
    }

    private void MoveItem(StarQuickBarItem item, int offset)
    {
        var items = QuickMenuTitleItems;
        var index = Array.IndexOf(items, item);
        var newIndex = index + offset;
        if (index < 0 || newIndex < 0 || newIndex >= items.Length)
        {
            return;
        }

        (items[index], items[newIndex]) = (items[newIndex], items[index]);
        OnItemsChanged();
    }

    public StarQuickBarItem CreateQuickMenuItem(Uri uri, string icon)
    {
        return new StarQuickBarItem(uri, icon, new RelayCommand(_ => true, _ =>
        {
            TabManager.NavigateAsync(uri);
        }),uri.ToString());
    }

    private void OnItemsChanged()
    {
        EventAggregator.Publish(new QuickMenuItemsChangedEvent());
        SaveToConfig();
    }

    private void SaveToConfig()
    {
        StarQuickBarConfig.Target = QuickMenuTitleItems
            .Select(item => $"{item.Uri}|{item.Icon}")
            .ToArray();

        if (SettingsManager == null)
        {
            ToastManager.PromptMessage(ToastMessage.Warn("Save failed, missing <Settings> module !!"));
        }
        else
        {
            SettingsManager.SaveConfig<StarQuickBarConfig>();
        }
    }

    private StarQuickBarItem[] LoadFromConfig()
    {
        var starQuickMenuItems = new List<StarQuickBarItem>();

        foreach (var target in StarQuickBarConfig.Target)
        {
            if (string.IsNullOrWhiteSpace(target))
            {
                continue;
            }

            var s = target.Split('|');
            if (s.Length != 2)
            {
                continue;
            }

            var uri = new Uri(s[0]);
            var icon = s[1];

            starQuickMenuItems.Add(CreateQuickMenuItem(uri, icon));
        }

        return starQuickMenuItems.ToArray();
    }
}