using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Secrets.Abstractions;
using ZYC.Framework.Modules.Settings.Abstractions;

namespace ZYC.Framework.Modules.Secrets.UI;

[RegisterSingleInstanceAs(typeof(ISecretsManager), typeof(SecretsManagerView))]
internal sealed partial class SecretsManagerView
{
    private string? _filterText;

    public SecretsManagerView(
        ISecrets[] secrets,
        ISettingsManager settingsManager)
    {
        Secrets = secrets;
        SettingsManager = settingsManager;

        SecretGroupsCollectionViewSource.Source = SecretGroups;
        SecretGroupsCollectionViewSource.Filter += OnFilter;


        this.SubscribeFilterChanged(
                () => FilterText,
                () =>
                {
                    SecretGroupsCollectionView.Refresh();
                    OnPropertyChanged(nameof(CollectionViewCount));
                },
                nameof(FilterText))
            .DisposeWith(CompositeDisposable);
    }


    public string? FilterText
    {
        get => _filterText;
        set
        {
            if (_filterText == value)
            {
                return;
            }

            _filterText = value;
            OnPropertyChanged();
        }
    }

    private CollectionViewSource SecretGroupsCollectionViewSource { get; } = new();

    public ICollectionView SecretGroupsCollectionView => SecretGroupsCollectionViewSource.View;

    public int CollectionViewCount => SecretGroupsCollectionView.Cast<object>().Count();

    private ISettingsManager SettingsManager { get; }

    public ObservableCollection<SettingGroup> SecretGroups { get; set; } = [];

    private void OnFilter(object sender, FilterEventArgs e)
    {
        e.Accepted = e.Item is SettingGroup settingGroup && settingGroup.MatchesFilter(FilterText);
    }

    private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        var textBox = (TextBox)sender;
        var item = (SettingItem)textBox.Tag;

        item.ValueChangedCallbackAction.Invoke(item, textBox.Text);
        e.Handled = true;
    }

    private void OnTextBoxLostFocus(object sender, RoutedEventArgs e)
    {
        var textBox = (TextBox)sender;
        var item = (SettingItem)textBox.Tag;

        item.ValueChangedCallbackAction.Invoke(item, textBox.Text);
    }

    protected override void InternalOnLoaded()
    {
        base.InternalOnLoaded();

        var secretGroups = SettingsManager.CreateSettingGroups(GetSecretsConfigs());
        foreach (var secretGroup in secretGroups)
        {
            SecretGroups.Add(secretGroup);
        }

        LoadedTaskCompletionSource.SetResult();
        OnPropertyChanged(nameof(CollectionViewCount));
    }
}