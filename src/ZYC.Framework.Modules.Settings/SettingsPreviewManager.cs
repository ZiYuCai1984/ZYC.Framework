using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Reflection;
using System.Windows.Data;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit;
using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.CoreToolkit.Extensions.Settings;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Config.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Settings.Abstractions.Event;
using ModuleNameTools = ZYC.Framework.Abstractions.ModuleNameTools;

namespace ZYC.Framework.Modules.Settings;

internal record SettingGroupPreview(string Name, SettingItemPreview[] SettingItems)
{
    public ICollectionView SettingItemsView { get; } = new ListCollectionView(SettingItems);
}

[Register]
internal class SettingsPreviewManager : IDisposable
{
    public SettingsPreviewManager(
        IConfig[] configs,
        IAppContext appContext,
        IEventAggregator eventAggregator,
        IToastManager toastManager,
        ILogger<SettingItemPreview> logger)
    {
        AppContext = appContext;
        EventAggregator = eventAggregator;

        var groups = new List<SettingGroupPreview>();
        var defaults = new Dictionary<Type, IConfig?>();
        foreach (var config in configs)
        {
            var type = config.GetType();
            if (type.ExistAttribute<HiddenAttribute>())
            {
                continue;
            }

            if (!defaults.TryGetValue(type, out var defaultConfig))
            {
                defaultConfig = CreateDefaultConfig(type, logger);
                defaults.Add(type, defaultConfig);
            }

            var items = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.CanRead && property.CanWrite && property.GetIndexParameters().Length == 0)
                .Where(property => !property.ExistAttribute<HiddenAttribute>())
                .Select(property => new SettingItemPreview(config, defaultConfig, property, this, toastManager, logger))
                .ToArray();

            groups.Add(new SettingGroupPreview(ModuleNameTools.GetTypeModuleName(type), items));
            ObserveSettings(config, items);
        }

        SettingGroups = groups.ToArray();
        SettingGroupsView = new ListCollectionView(SettingGroups)
        {
            Filter = item => !((SettingGroupPreview)item).SettingItemsView.IsEmpty
        };
    }

    private IAppContext AppContext { get; }

    private IEventAggregator EventAggregator { get; }

    private CompositeDisposable CompositeDisposable { get; } = new();

    private SettingGroupPreview[] SettingGroups { get; }

    public ICollectionView SettingGroupsView { get; }

    public void ApplyFilter(string filterText)
    {
        Predicate<object> matchesItem = item =>
            ((SettingItemPreview)item).Name.Contains(filterText, StringComparison.OrdinalIgnoreCase);

        foreach (var group in SettingGroups)
        {
            group.SettingItemsView.Filter = group.Name.Contains(filterText, StringComparison.OrdinalIgnoreCase)
                ? null
                : matchesItem;
        }

        SettingGroupsView.Refresh();
    }

    private static IConfig? CreateDefaultConfig(Type type, ILogger logger)
    {
        try
        {
            return (IConfig?)Activator.CreateInstance(type);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not create a default instance of {ConfigType}.", type);
            return null;
        }
    }

    internal void SetValue(SettingItemPreview item, object? value)
    {
        if (Equals(item.Value, value))
        {
            return;
        }

        var config = item.Config;
        var previous = JsonTools.DeepCopyGeneric(config);
        item.Property.SetValue(config, value);
        SettingsTools.SetToFolderGeneric(AppContext.GetSettingsDirectory(), config);
        EventAggregator.Publish(SettingChangedEvent.CreateSettingChangedEvent(config.GetType(), previous, config));
    }

    private void ObserveSettings(IConfig config, SettingItemPreview[] items)
    {
        if (items.Length == 0)
        {
            return;
        }

        // ReSharper disable once SuspiciousTypeConversion.Global
        if (config is INotifyPropertyChanged observable)
        {
            observable.ObservePropertyChanged()
                .ObserveOnUI()
                .Subscribe(e =>
                {
                    foreach (var item in items)
                    {
                        if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == item.Name)
                        {
                            item.RefreshValue();
                        }
                    }
                })
                .DisposeWith(CompositeDisposable);
            return;
        }

        // A config-wide notification must not overwrite edits in unrelated text boxes.
        var eventType = typeof(SettingChangedEvent<>).MakeGenericType(config.GetType());
        var oldValue = eventType.GetProperty(nameof(SettingChangedEvent<IConfig>.OldValue))!;
        EventAggregator.ObserveAll()
            .Where(e => e.GetType() == eventType)
            .ObserveOnUI()
            .Subscribe(e =>
            {
                var previous = oldValue.GetValue(e);
                foreach (var item in items)
                {
                    if (!Equals(item.Property.GetValue(previous), item.Value))
                    {
                        item.RefreshValue();
                    }
                }
            })
            .DisposeWith(CompositeDisposable);
    }

    public void Dispose()
    {
        CompositeDisposable.Dispose();
    }
}
