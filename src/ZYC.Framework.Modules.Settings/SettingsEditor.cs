using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Reflection;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit;
using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Config.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Settings.Abstractions;
using ZYC.Framework.Modules.Settings.Abstractions.Event;

namespace ZYC.Framework.Modules.Settings;

internal class SettingsEditor : ISettingsEditor
{
    public SettingsEditor(
        IConfig[] configs,
        ISettingsManager settingsManager,
        IEventAggregator eventAggregator,
        IToastManager toastManager,
        ILogger<SettingEditorItem> logger)
    {
        SettingsManager = settingsManager;
        EventAggregator = eventAggregator;

        try
        {
            SettingGroups = CreateGroups(configs, toastManager, logger);
        }
        catch
        {
            // An earlier configuration may already have registered change handlers.
            CompositeDisposable.Dispose();
            throw;
        }
    }

    private ISettingsManager SettingsManager { get; }

    private IEventAggregator EventAggregator { get; }

    private CompositeDisposable CompositeDisposable { get; } = new();

    private SettingEditorGroup[] SettingGroups { get; }

    private SettingEditorGroup[] CreateGroups(
        IConfig[] configs,
        IToastManager toastManager,
        ILogger<SettingEditorItem> logger)
    {
        var groups = new List<SettingEditorGroup>();
        var defaults = new Dictionary<Type, IConfig?>();
        foreach (var config in configs)
        {
            var type = config.GetType();
            if (!defaults.TryGetValue(type, out var defaultConfig))
            {
                defaultConfig = CreateDefaultConfig(type, logger);
                defaults.Add(type, defaultConfig);
            }

            var items = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.CanRead && property.CanWrite && property.GetIndexParameters().Length == 0)
                .Where(property => !property.ExistAttribute<HiddenAttribute>())
                .Select(property => new SettingEditorItem(config, defaultConfig, property, this, toastManager, logger))
                .ToArray();

            if (items.Length > 0)
            {
                groups.Add(new SettingEditorGroup(type, items));
                ObserveSettings(config, items);
            }
        }

        return groups.ToArray();
    }

    public SettingEditorGroup[] GetGroups(string filterText = "")
    {
        var matches = new List<SettingEditorGroup>();
        foreach (var group in SettingGroups)
        {
            var items = filterText.Length == 0 || group.Name.Contains(filterText, StringComparison.OrdinalIgnoreCase)
                ? group.SettingItems.ToArray()
                : group.SettingItems.Where(item => item.Name.Contains(filterText, StringComparison.OrdinalIgnoreCase))
                    .ToArray();

            if (items.Length > 0)
            {
                matches.Add(group with { SettingItems = items });
            }
        }

        return matches.ToArray();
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

    internal void SetValue(SettingEditorItem item, object? value)
    {
        if (Equals(item.Value, value))
        {
            return;
        }

        var config = item.Config;
        var previous = JsonTools.DeepCopyGeneric(config);
        item.Property.SetValue(config, value);
        SettingsManager.SaveConfig(config);
        EventAggregator.Publish(SettingChangedEvent.CreateSettingChangedEvent(config.GetType(), previous, config));
    }

    private void ObserveSettings(IConfig config, SettingEditorItem[] items)
    {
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
        var newValue = eventType.GetProperty(nameof(SettingChangedEvent<IConfig>.NewValue))!;
        EventAggregator.ObserveAll()
            .Where(e => e.GetType() == eventType && ReferenceEquals(newValue.GetValue(e), config))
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
