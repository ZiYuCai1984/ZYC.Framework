using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.Settings.Abstractions;
using ZYC.Framework.Modules.Settings.UI;

namespace ZYC.Framework.Modules.Settings;

[Register]
[ConstantsSource(typeof(SettingsModuleConstants))]
internal class SettingsTabItem : TabItemInstanceBase, INavigableTabItemInstance
{
    private static Uri BaseUri { get; } = SettingsModuleConstants.Uri;

    public SettingsTabItem(ILifetimeScope lifetimeScope, ITabManager tabManager)
        : base(lifetimeScope, new MutableTabReference(BaseUri))
    {
        TabManager = tabManager;
    }

    private ITabManager TabManager { get; }

    public override object View => _view ??= LifetimeScope.Resolve<SettingsView>(
        new TypedParameter(typeof(SettingsTabItem), this));

    public bool TracksViewStateInUri => true;

    public bool TracksPositionInFragment => true;

    internal Task UpdateUriAsync(Uri uri)
    {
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

        await ((SettingsView)View).SettingsEditorView.NavigateAsync(uri);
        return true;
    }
}
