using Autofac;
using Microsoft.AspNetCore.WebUtilities;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.Settings.Abstractions;
using ZYC.Framework.Modules.Settings.UI;

namespace ZYC.Framework.Modules.Settings;

[Register]
internal class SettingsPreviewTabItem : TabItemInstanceBase, INavigableTabItemInstance
{
    public const string DisplayTitle = "Settings Preview";

    private const string FilterQueryKey = "q";

    public static Uri BaseUri { get; } = UriTools.CreateAppUri("settings-preview");

    public SettingsPreviewTabItem(ILifetimeScope lifetimeScope, ITabManager tabManager)
        : base(lifetimeScope, new MutableTabReference(BaseUri))
    {
        TabManager = tabManager;
    }

    private ITabManager TabManager { get; }

    public override object View => _view ??= LifetimeScope.Resolve<SettingsPreviewView>(
        new TypedParameter(typeof(SettingsPreviewTabItem), this));

    public override string Host => BaseUri.Host;

    public override string Title => DisplayTitle;

    public override string Icon => SettingsModuleConstants.Icon;

    public override bool Localization => false;

    public bool TracksViewStateInUri => true;

    public bool TracksPositionInFragment => true;

    internal Task UpdateUriAsync(string filterText, SettingGroupPreview? group)
    {
        var uri = new UriBuilder(BaseUri)
        {
            Query = filterText.Length == 0 ? string.Empty : $"{FilterQueryKey}={Uri.EscapeDataString(filterText)}",
            Fragment = group == null ? string.Empty : Uri.EscapeDataString(group.Name)
        }.Uri;

        // The address bar may contain a submitted URI without the resolved group.
        ((MutableTabReference)TabReference).Uri = uri;
        return TabManager.NotifyUriChangedAsync(this);
    }

    internal static bool CanNavigate(Uri uri)
    {
        return uri.IsAbsoluteUri && uri.Scheme == BaseUri.Scheme && uri.Authority == BaseUri.Authority &&
               uri.AbsolutePath is "" or "/";
    }

    public async Task<bool> TryNavigateAsync(Uri uri)
    {
        if (!CanNavigate(uri))
        {
            return false;
        }

        var query = QueryHelpers.ParseQuery(uri.Query);
        var filterText = query.GetValueOrDefault(FilterQueryKey).FirstOrDefault()?.Trim() ?? string.Empty;
        var groupName = Uri.UnescapeDataString(uri.Fragment.TrimStart('#'));
        await ((SettingsPreviewView)View).NavigateAsync(filterText, groupName);
        return true;
    }
}
