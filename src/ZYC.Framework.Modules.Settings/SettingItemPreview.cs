using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Windows.Input;
using Microsoft.Extensions.Logging;
using Namotion.Reflection;
using ZYC.CoreToolkit;
using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.Framework.Abstractions.Config.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core.Commands;
using ZYC.Framework.Modules.Settings.Abstractions;

namespace ZYC.Framework.Modules.Settings;

internal class SettingItemPreview : INotifyPropertyChanged
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly ICommand? _resetCommand;
    private JsonElement? _defaultJson;
    private string? _jsonDraft;

    public SettingItemPreview(
        IConfig config,
        IConfig? defaultConfig,
        PropertyInfo property,
        SettingsPreviewManager settingsPreviewManager,
        IToastManager toastManager,
        ILogger<SettingItemPreview> logger)
    {
        Config = config;
        Property = property;
        SettingsPreviewManager = settingsPreviewManager;
        ToastManager = toastManager;
        Logger = logger;
        Description = ReadDescription();
        IsJson = property.ExistAttribute<JsonObjectAttribute>();
        IsMultiline = IsJson || property.ExistAttribute<MultilineTextAttribute>();
        if (defaultConfig != null)
        {
            try
            {
                DefaultValue = property.GetValue(defaultConfig);
                HasDefaultValue = true;
            }
            catch (TargetInvocationException ex)
            {
                Logger.LogWarning(ex, "Could not read the default value of {ConfigType}.{PropertyName}.",
                    config.GetType(), Name);
            }
        }

        if (HasDefaultValue &&
            !config.GetType().ExistAttribute<SkipResetAttribute>() &&
            !property.ExistAttribute<SkipResetAttribute>())
        {
            _resetCommand = new RelayCommand(_ => true, _ => Reset());
        }

        if (IsStringArray)
        {
            AddItemCommand = new RelayCommand(_ => !string.IsNullOrWhiteSpace(NewItem), _ => AddItem());
            RefreshArrayItems();
        }
    }

    private SettingsPreviewManager SettingsPreviewManager { get; }

    private IToastManager ToastManager { get; }

    private ILogger<SettingItemPreview> Logger { get; }

    internal IConfig Config { get; }

    internal PropertyInfo Property { get; }

    private bool IsJson { get; }

    private bool HasDefaultValue { get; }

    private JsonElement DefaultJson =>
        _defaultJson ??= JsonSerializer.SerializeToElement(DefaultValue, Property.PropertyType, JsonOptions);

    private string ConfigText => IsJson
        ? JsonSerializer.Serialize(Value, Property.PropertyType, JsonOptions)
        : Value?.ToString() ?? string.Empty;

    public bool IsMultiline { get; }

    public bool IsStringArray => Property.PropertyType == typeof(string[]) && !IsMultiline;

    public string Name => Property.Name;

    public string? Description { get; }

    public object? DefaultValue { get; }

    public bool IsModified
    {
        get
        {
            if (!HasDefaultValue)
            {
                return false;
            }

            var value = Value;
            if (IsJson)
            {
                var current = JsonSerializer.SerializeToElement(value, Property.PropertyType, JsonOptions);
                return !JsonElement.DeepEquals(current, DefaultJson);
            }

            if (value is string[] items && DefaultValue is string[] defaults)
            {
                return !items.SequenceEqual(defaults);
            }

            return !Equals(value, DefaultValue);
        }
    }

    public object? Value
    {
        get => Property.GetValue(Config);
        set => TrySetValue(value);
    }

    public string Text
    {
        get => _jsonDraft ?? ConfigText;
        set => TrySetValue(value);
    }

    public string NewItem { get; set; } = string.Empty;

    public ICommand? ResetCommand => _jsonDraft != null || IsModified ? _resetCommand : null;

    public ICommand? AddItemCommand { get; }

    public ArrayItem[] ArrayItems { get; private set; } = [];

    public event PropertyChangedEventHandler? PropertyChanged;

    private string? ReadDescription()
    {
        try
        {
            var summary = Property.GetXmlDocsSummary();
            if (string.IsNullOrWhiteSpace(summary))
            {
                return null;
            }

            var text = string.Join(' ', summary.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            var prefix = Regex.Match(text, @"^Gets(?: or sets)? (?:a value indicating )?");
            return prefix.Success && prefix.Length < text.Length
                ? char.ToUpperInvariant(text[prefix.Length]) + text[(prefix.Length + 1)..]
                : text;
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "Could not read XML documentation for {ConfigType}.{PropertyName}.",
                Config.GetType(), Name);
            return null;
        }
    }

    private void Reset()
    {
        TryUpdate(() =>
        {
            if (_jsonDraft != null && !IsModified)
            {
                return;
            }

            var value = DefaultValue;
            if (IsJson && value != null)
            {
                value = DefaultJson.Deserialize(Property.PropertyType, JsonOptions) ?? throw new JsonException();
            }
            else if (value is string[] items)
            {
                value = items.ToArray();
            }

            SettingsPreviewManager.SetValue(this, value);
        });
    }

    private bool TrySetValue(object? value)
    {
        var type = Property.PropertyType;
        if (value == null && type.IsEnum)
        {
            return false;
        }

        return TryUpdate(() =>
        {
            if (value is string text)
            {
                var current = ConfigText;
                if (text == current)
                {
                    return;
                }

                // WPF reads Text again after a lost-focus update, including when parsing fails.
                if (IsJson)
                {
                    _jsonDraft = text;
                }

                value = ParseText(text);
                if (IsJson && JsonSerializer.Serialize(value, type, JsonOptions) == current)
                {
                    return;
                }
            }

            SettingsPreviewManager.SetValue(this, value);
        });
    }

    private bool TryUpdate(Action update)
    {
        try
        {
            update();
            _jsonDraft = null;
            return true;
        }
        catch (Exception ex) when (ex is FormatException or OverflowException or JsonException)
        {
            ToastManager.PromptMessage(
                ToastMessage.Warn($"Invalid setting value for {Name}. Expected {Property.PropertyType.Name}.", false));
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
        finally
        {
            RefreshValue();
        }

        return false;
    }

    private object ParseText(string text)
    {
        var type = Property.PropertyType;
        if (IsJson)
        {
            return JsonSerializer.Deserialize(text, type, JsonOptions) ?? throw new JsonException();
        }

        return Type.GetTypeCode(type) switch
        {
            TypeCode.Int32 => int.Parse(text),
            TypeCode.Double => double.Parse(text),
            _ => text
        };
    }

    private void AddItem()
    {
        var values = Value as string[] ?? [];
        if (TrySetValue(values.Prepend(NewItem).ToArray()))
        {
            NewItem = string.Empty;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NewItem)));
        }
    }

    internal void RefreshValue()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsModified)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ResetCommand)));
        if (IsStringArray)
        {
            RefreshArrayItems();
            return;
        }

        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
    }

    private void RefreshArrayItems()
    {
        var values = Value as string[] ?? [];
        if (values.SequenceEqual(ArrayItems.Select(item => item.Text)))
        {
            return;
        }

        ArrayItems = values.Select(text => new ArrayItem(this, text)).ToArray();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ArrayItems)));
    }

    public class ArrayItem
    {
        private string _text;

        public ArrayItem(SettingItemPreview settingItemPreview, string text)
        {
            SettingItemPreview = settingItemPreview;
            _text = text;
            RemoveCommand = new RelayCommand(_ => true, _ => Update(null));
        }

        private SettingItemPreview SettingItemPreview { get; }

        public ICommand RemoveCommand { get; }

        public string Text
        {
            get => _text;
            set
            {
                if (_text != value)
                {
                    Update(value);
                }
            }
        }

        private void Update(string? text)
        {
            var index = Array.IndexOf(SettingItemPreview.ArrayItems, this);
            if (SettingItemPreview.Value is not string[] values || index < 0 || index >= values.Length)
            {
                return;
            }

            if (text == null)
            {
                // TODO-zyc: Commit pending edits in other rows before deletion rebuilds the array editors.
                SettingItemPreview.Value = values.Where((_, i) => i != index).ToArray();
                return;
            }

            var updated = values.ToArray();
            // Keep the current row alive when focus moves to another editor.
            _text = text;
            updated[index] = text;
            SettingItemPreview.Value = updated;
        }
    }
}
