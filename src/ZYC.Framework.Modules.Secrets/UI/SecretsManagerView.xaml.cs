using System.Reactive.Disposables.Fluent;
using System.Windows.Controls;
using System.Windows.Input;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Secrets.Abstractions;
using ZYC.Framework.Modules.Settings.Abstractions;

namespace ZYC.Framework.Modules.Secrets.UI;

[Register]
internal partial class SecretsManagerView
{
    public SecretsManagerView(
        SecretsManager secretsManager,
        ISettingsEditorFactory settingsEditorFactory,
        SecretsTabItem secretsTabItem)
    {
        SettingsEditorView = settingsEditorFactory
            // ReSharper disable once CoVariantArrayConversion
            .CreateView(secretsManager.GetSecretsConfigs(), SecretsModuleConstants.Uri, secretsTabItem.UpdateUriAsync)
            .DisposeWith(CompositeDisposable);
        BodyContent = SettingsEditorView.View;
        secretsManager.Attach(SettingsEditorView).DisposeWith(CompositeDisposable);
    }

    public ISettingsEditorView SettingsEditorView { get; }

    private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || e.OriginalSource is not TextBox { AcceptsReturn: false } textBox ||
            textBox.DataContext is not ISettingEditorItem item ||
            (item.ValueType != typeof(string) && item.ValueType != typeof(int)))
        {
            return;
        }

        textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        e.Handled = true;
    }
}
