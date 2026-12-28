using System.Reactive.Disposables;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Secrets.Abstractions;
using ZYC.Framework.Modules.Settings.Abstractions;

namespace ZYC.Framework.Modules.Secrets;

[RegisterSingleInstanceAs(typeof(ISecretsManager), typeof(SecretsManager))]
internal class SecretsManager : ISecretsManager
{
    public SecretsManager(ISecrets[] secrets)
    {
        Secrets = secrets;
    }

    private ISecrets[] Secrets { get; }

    private ISettingsEditorView? SettingsEditorView { get; set; }

    private Type? PendingConfigType { get; set; }

    public ISecrets[] GetSecretsConfigs()
    {
        return Secrets.ToArray();
    }

    public Uri GetPageUri()
    {
        return SecretsModuleConstants.Uri;
    }

    public void BringIntoView<T>()
    {
        BringIntoView(typeof(T));
    }

    public void BringIntoView(Type configType)
    {
        if (SettingsEditorView == null)
        {
            PendingConfigType = configType;
            return;
        }

        SettingsEditorView.BringIntoView(configType);
    }

    internal IDisposable Attach(ISettingsEditorView settingsEditorView)
    {
        SettingsEditorView = settingsEditorView;
        if (PendingConfigType != null)
        {
            settingsEditorView.BringIntoView(PendingConfigType);
            PendingConfigType = null;
        }

        return Disposable.Create(() =>
        {
            if (SettingsEditorView == settingsEditorView)
            {
                SettingsEditorView = null;
            }
        });
    }
}