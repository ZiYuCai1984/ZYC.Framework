using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using ZYC.Framework.Abstractions.Notification.Toast;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Settings.Abstractions;

namespace ZYC.Framework.Modules.Settings.UI;

internal partial class SettingsEditorView : ISettingsEditorView
{
    private const string FilterQueryKey = "q";

    public SettingsEditorView(
        ISettingsEditor settingsEditor,
        Uri baseUri,
        Func<Uri, Task> updateTabUriAsync,
        IToastManager toastManager,
        ILogger<SettingsEditorView> logger)
    {
        SettingsEditor = settingsEditor.DisposeWith(CompositeDisposable);
        SettingGroups = SettingsEditor.GetGroups();
        PageUri = baseUri;
        UpdateTabUriAsync = updateTabUriAsync;
        ToastManager = toastManager;
        Logger = logger;
        GroupNavigation = new SerialDisposable().DisposeWith(CompositeDisposable);

        InitializeComponent();
        EditorSplitView.DisposeWith(CompositeDisposable);

        GroupItems.ItemContainerGenerator.StatusChanged += OnGroupContainersChanged;
        Disposable.Create(() => GroupItems.ItemContainerGenerator.StatusChanged -= OnGroupContainersChanged)
            .DisposeWith(CompositeDisposable);

        this.ObservePropertyChanged()
            .Where(e => e.PropertyName == nameof(FilterText))
            .Select(_ => FilterText)
            .Throttle(TimeSpan.FromMilliseconds(250))
            .ObserveOnUI()
            .Subscribe(OnFilterChanged)
            .DisposeWith(CompositeDisposable);
    }

    private CompositeDisposable CompositeDisposable { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    object ISettingsEditorView.View => this;

    private ISettingsEditor SettingsEditor { get; }

    private Uri PageUri { get; }

    private Func<Uri, Task> UpdateTabUriAsync { get; }

    private IToastManager ToastManager { get; }

    private ILogger<SettingsEditorView> Logger { get; }

    private SerialDisposable GroupNavigation { get; }

    public SettingEditorGroup[] SettingGroups { get; private set; }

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
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FilterText)));
        }
    } = string.Empty;

    private string AppliedFilterText { get; set; } = string.Empty;

    private SettingEditorGroup? CurrentGroup { get; set; }

    private bool IsSyncingGroupSelection { get; set; }

    public Task NavigateAsync(Uri uri)
    {
        var query = QueryHelpers.ParseQuery(uri.Query);
        var filterText = query.GetValueOrDefault(FilterQueryKey).FirstOrDefault()?.Trim() ?? string.Empty;
        var groupName = Uri.UnescapeDataString(uri.Fragment.TrimStart('#'));
        FilterText = filterText;
        return ApplyFilterAsync(filterText, groupName.Length == 0
            ? null
            : group => string.Equals(group.Name, groupName, StringComparison.OrdinalIgnoreCase));
    }

    private Task UpdateUriAsync(SettingEditorGroup? group)
    {
        var uri = new UriBuilder(PageUri)
        {
            Query = AppliedFilterText.Length == 0
                ? string.Empty
                : $"{FilterQueryKey}={Uri.EscapeDataString(AppliedFilterText)}",
            Fragment = group == null ? string.Empty : Uri.EscapeDataString(group.Name)
        }.Uri;

        return UpdateTabUriAsync(uri);
    }

    async void ISettingsEditorView.BringIntoView(Type configType)
    {
        try
        {
            await Dispatcher.InvokeAsync(() =>
            {
                if (CompositeDisposable.IsDisposed)
                {
                    return Task.CompletedTask;
                }

                FilterText = string.Empty;
                return ApplyFilterAsync(string.Empty, group => group.Type == configType);
            }).Task.Unwrap();
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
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
            await ApplyFilterAsync(filterText);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private Task ApplyFilterAsync(string filterText, Func<SettingEditorGroup, bool>? matchGroup = null)
    {
        if (filterText != AppliedFilterText)
        {
            SettingGroups = SettingsEditor.GetGroups(filterText);
            AppliedFilterText = filterText;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SettingGroups)));
        }

        var first = SettingGroups.FirstOrDefault();
        var group = matchGroup == null ? first : SettingGroups.FirstOrDefault(matchGroup) ?? first;

        CurrentGroup = group;
        GroupNavigation.Disposable = GroupItems.OnFirstLoaded(() => SyncGroupSelection(group, scrollToGroup: true));
        return UpdateUriAsync(group);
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

        if (GroupList.SelectedItem is SettingEditorGroup group)
        {
            ScrollToGroup(group);
        }
        else if (e.RemovedItems is [SettingEditorGroup previous] && GroupList.Items.Contains(previous))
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
            list.ContainerFromElement(source) is ListBoxItem { IsSelected: true, Content: SettingEditorGroup group })
        {
            ScrollToGroup(group);
        }
    }

    private void ScrollToGroup(SettingEditorGroup group)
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
#pragma warning disable CS0252, CS0253
        if (GroupList.SelectedItem != group)
#pragma warning restore CS0252, CS0253
        {
            SyncGroupSelection(group);
        }

        try
        {
            await UpdateUriAsync(group);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ToastManager.PromptException(ex, Logger);
        }
    }

    private void SyncGroupSelection(SettingEditorGroup? group, bool scrollToGroup = false)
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

    private SettingEditorGroup? GetCurrentGroup(double offset)
    {
        const double alignmentTolerance = 0.5;
        for (var i = GroupItems.Items.Count - 1; i >= 0; i--)
        {
            if (GroupItems.ItemContainerGenerator.ContainerFromIndex(i) is FrameworkElement container &&
                container.TranslatePoint(new Point(), GroupItems).Y <= offset + alignmentTolerance)
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                return (SettingEditorGroup)GroupItems.Items[i];
            }
        }

        return null;
    }

    public void Dispose()
    {
        CompositeDisposable.Dispose();
    }
}
