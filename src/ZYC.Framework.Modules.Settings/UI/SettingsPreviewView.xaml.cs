using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;

namespace ZYC.Framework.Modules.Settings.UI;

[Register]
internal partial class SettingsPreviewView
{
    public SettingsPreviewView(
        SettingsPreviewManager settingsPreviewManager,
        SettingsPreviewTabItem settingsPreviewTabItem,
        IToastManager toastManager,
        ILogger<SettingsPreviewView> logger)
    {
        SettingsPreviewManager = settingsPreviewManager.DisposeWith(CompositeDisposable);
        SettingsPreviewTabItem = settingsPreviewTabItem;
        ToastManager = toastManager;
        Logger = logger;
        GroupNavigation = new SerialDisposable().DisposeWith(CompositeDisposable);

        GroupItems.ItemContainerGenerator.StatusChanged += OnGroupContainersChanged;
        this.ObservePropertyChanged()
            .Where(e => e.PropertyName == nameof(FilterText))
            .Select(_ => FilterText)
            .Throttle(TimeSpan.FromMilliseconds(250))
            .ObserveOnUI()
            .Subscribe(OnFilterChanged)
            .DisposeWith(CompositeDisposable);
    }

    private SettingsPreviewManager SettingsPreviewManager { get; }

    private SettingsPreviewTabItem SettingsPreviewTabItem { get; }

    private IToastManager ToastManager { get; }

    private ILogger<SettingsPreviewView> Logger { get; }

    private SerialDisposable GroupNavigation { get; }

    public ICollectionView SettingGroupsView => SettingsPreviewManager.SettingGroupsView;

    public string FilterText
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            OnPropertyChanged();
        }
    } = string.Empty;

    private string AppliedFilterText { get; set; } = string.Empty;

    private SettingGroupPreview? CurrentGroup { get; set; }

    private bool IsSyncingGroupSelection { get; set; }

    public Task NavigateAsync(string filterText, string groupName)
    {
        FilterText = filterText;
        return ApplyFilterAsync(filterText, groupName);
    }

    private async void OnFilterChanged(string text)
    {
        // An external navigation may have replaced or already applied the pending input.
        var filterText = text.Trim();
        if (text != FilterText || filterText == AppliedFilterText)
        {
            return;
        }

        try
        {
            await ApplyFilterAsync(filterText, string.Empty);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private Task ApplyFilterAsync(string filterText, string groupName)
    {
        if (filterText != AppliedFilterText)
        {
            SettingsPreviewManager.ApplyFilter(filterText);
            AppliedFilterText = filterText;
        }

        var groups = SettingGroupsView.Cast<SettingGroupPreview>();
        var first = groups.FirstOrDefault();
        var group = groupName.Length == 0
            ? first
            : groups.FirstOrDefault(g => string.Equals(g.Name, groupName, StringComparison.OrdinalIgnoreCase)) ?? first;

        CurrentGroup = group;
        GroupNavigation.Disposable = GroupItems.OnFirstLoaded(() => SyncGroupSelection(group, scrollToGroup: true));
        return SettingsPreviewTabItem.UpdateUriAsync(AppliedFilterText, group);
    }

    private void OnGroupContainersChanged(object? sender, EventArgs e)
    {
        // Give the last heading enough room to reach the top of the viewport.
        if (GroupItems.ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated && GroupItems.HasItems &&
            GroupItems.ItemContainerGenerator.ContainerFromIndex(GroupItems.Items.Count - 1) is FrameworkElement lastGroup)
        {
            lastGroup.SetBinding(MinHeightProperty, new Binding(nameof(ScrollViewer.ViewportHeight))
            {
                Source = SettingsScrollViewer
            });
        }
    }

    private void OnGroupSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || IsSyncingGroupSelection)
        {
            return;
        }

        if (GroupList.SelectedItem is SettingGroupPreview group)
        {
            ScrollToGroup(group);
        }
        else if (e.RemovedItems is [SettingGroupPreview previous] && GroupList.Items.Contains(previous))
        {
            // Restore a deselected group only while it is still visible in the filtered list.
            SyncGroupSelection(previous);
        }
    }

    private void OnGroupMouseDown(object sender, MouseButtonEventArgs e)
    {
        // Clicking the selected group again does not raise SelectionChanged.
        var list = (ListBox)sender;
        if (e.OriginalSource is DependencyObject source &&
            list.ContainerFromElement(source) is ListBoxItem { IsSelected: true, Content: SettingGroupPreview group })
        {
            ScrollToGroup(group);
        }
    }

    private void ScrollToGroup(SettingGroupPreview group)
    {
        if (GroupItems.ItemContainerGenerator.ContainerFromItem(group) is FrameworkElement container)
        {
            var offset = container.TranslatePoint(new Point(), GroupItems).Y;
            SettingsScrollViewer.ScrollToVerticalOffset(offset);
        }
    }

    private async void OnSettingsScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (!Equals(e.OriginalSource, SettingsScrollViewer) || !GroupItems.IsLoaded || IsSyncingGroupSelection)
        {
            return;
        }

        var group = GetCurrentGroup(e.VerticalOffset);
        if (group == null || group == CurrentGroup)
        {
            return;
        }

        CurrentGroup = group;
        if (GroupList.SelectedItem != group)
        {
            SyncGroupSelection(group);
        }

        try
        {
            await SettingsPreviewTabItem.UpdateUriAsync(AppliedFilterText, group);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void SyncGroupSelection(SettingGroupPreview? group, bool scrollToGroup = false)
    {
        IsSyncingGroupSelection = true;
        try
        {
            GroupList.SelectedItem = group;
            if (group != null)
            {
                GroupList.ScrollIntoView(group);
            }

            if (!scrollToGroup)
            {
                return;
            }

            if (group == null || GroupList.SelectedIndex == 0)
            {
                SettingsScrollViewer.ScrollToTop();
                return;
            }

            // Filtering rebuilds the containers before their new offsets are measured.
            GroupItems.UpdateLayout();
            ScrollToGroup(group);
        }
        finally
        {
            IsSyncingGroupSelection = false;
        }
    }

    private SettingGroupPreview? GetCurrentGroup(double offset)
    {
        const double alignmentTolerance = 0.5;
        for (var i = GroupItems.Items.Count - 1; i >= 0; i--)
        {
            if (GroupItems.ItemContainerGenerator.ContainerFromIndex(i) is FrameworkElement container &&
                container.TranslatePoint(new Point(), GroupItems).Y <= offset + alignmentTolerance)
            {
                return (SettingGroupPreview)GroupItems.Items[i];
            }
        }

        return null;
    }
}

// Select by value type while keeping the whole setting as the editor's data context.
internal class SettingItemTemplateSelector : SettingValueTemplateSelector
{
    public override DataTemplate? SelectTemplate(object? item, DependencyObject container)
    {
        if (item is not SettingItemPreview setting)
        {
            return base.SelectTemplate(item, container);
        }

        if (setting.IsMultiline)
        {
            return MultilineTextTemplate;
        }

        if (setting.IsStringArray)
        {
            return ArrayTemplate;
        }

        return setting.Property.PropertyType == typeof(string)
            ? StringTemplate
            : base.SelectTemplate(setting.Value, container);
    }
}
