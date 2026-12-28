using System.Reactive.Disposables;
using Autofac;
using ZYC.CoreToolkit;
using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.CoreToolkit.Extensions.Settings;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Config.Attributes;
using ZYC.Framework.Modules.Settings.Abstractions;

namespace ZYC.Framework.Modules.Settings;

[RegisterSingleInstanceAs(typeof(ISettingsManager), typeof(SettingsManager))]
public partial class SettingsManager : ISettingsManager
{
    public SettingsManager(
        IConfig[] configs,
        IAppContext appContext,
        ILifetimeScope lifetimeScope)
    {
        Configs = configs;
        AppContext = appContext;
        LifetimeScope = lifetimeScope;
    }

    private IConfig[] Configs { get; }

    private IAppContext AppContext { get; }

    private ILifetimeScope LifetimeScope { get; }

    private ISettingsEditorView? SettingsEditorView { get; set; }

    public void BringIntoView(Type configType)
    {
        SettingsEditorView?.BringIntoView(configType);
    }

    public void BringIntoView<T>()
    {
        BringIntoView(typeof(T));
    }

    internal IDisposable Attach(ISettingsEditorView settingsEditorView)
    {
        SettingsEditorView = settingsEditorView;
        return Disposable.Create(() =>
        {
            if (SettingsEditorView == settingsEditorView)
            {
                SettingsEditorView = null;
            }
        });
    }

    internal IConfig[] GetVisibleConfigs()
    {
        return Configs.Where(config => !config.GetType().ExistAttribute<HiddenAttribute>()).ToArray();
    }

    public void SaveConfig<T>() where T : IConfig
    {
        var targetConfig = Configs.FirstOrDefault(t => t is T);
        if (targetConfig == null)
        {
            throw new InvalidOperationException($"Can not find config <{typeof(T)}> !!");
        }

        SaveConfig(targetConfig);
    }

    public void SaveConfig(IConfig config)
    {
        if (config == null)
        {
            throw new ArgumentNullException(nameof(config));
        }

        SettingsTools.SetToFolderGeneric(
            AppContext.GetSettingsDirectory(),
            config);
    }

    public Uri GetPageUri()
    {
        return SettingsModuleConstants.Uri;
    }
}
