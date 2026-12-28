using System.Reactive.Disposables.Fluent;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Settings.Abstractions;

namespace ZYC.Framework.Modules.Settings.UI;

[Register]
internal partial class SettingsView
{
    public SettingsView(
        SettingsManager settingsManager,
        ISettingsEditorFactory settingsEditorFactory,
        SettingsTabItem settingsTabItem)
    {
        SettingsEditorView = settingsEditorFactory
            .CreateView(settingsManager.GetVisibleConfigs(), SettingsModuleConstants.Uri, settingsTabItem.UpdateUriAsync)
            .DisposeWith(CompositeDisposable);
        BodyContent = SettingsEditorView.View;
        settingsManager.Attach(SettingsEditorView).DisposeWith(CompositeDisposable);
    }

    public ISettingsEditorView SettingsEditorView { get; }
}
