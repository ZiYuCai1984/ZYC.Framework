using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Modules.Settings.Abstractions;
using ZYC.Framework.Modules.Settings.UI;

namespace ZYC.Framework.Modules.Settings;

[RegisterSingleInstanceAs(typeof(ISettingsEditorFactory))]
internal class SettingsEditorFactory : ISettingsEditorFactory
{
    public SettingsEditorFactory(
        ISettingsManager settingsManager,
        IEventAggregator eventAggregator,
        IToastManager toastManager,
        ILoggerFactory loggerFactory)
    {
        SettingsManager = settingsManager;
        EventAggregator = eventAggregator;
        ToastManager = toastManager;
        LoggerFactory = loggerFactory;
    }

    private ISettingsManager SettingsManager { get; }

    private IEventAggregator EventAggregator { get; }

    private IToastManager ToastManager { get; }

    private ILoggerFactory LoggerFactory { get; }

    public ISettingsEditor Create(IConfig[] configs)
    {
        return new SettingsEditor(configs, SettingsManager, EventAggregator, ToastManager,
            LoggerFactory.CreateLogger<SettingEditorItem>());
    }

    public ISettingsEditorView CreateView(IConfig[] configs, Uri baseUri, Func<Uri, Task> updateUriAsync)
    {
        var editor = Create(configs);
        try
        {
            return new SettingsEditorView(editor, baseUri, updateUriAsync, ToastManager,
                LoggerFactory.CreateLogger<SettingsEditorView>());
        }
        catch
        {
            editor.Dispose();
            throw;
        }
    }
}
