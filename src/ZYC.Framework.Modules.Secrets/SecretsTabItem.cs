using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.Secrets.Abstractions;
using ZYC.Framework.Modules.Secrets.UI;

namespace ZYC.Framework.Modules.Secrets;

[Register]
[ConstantsSource(typeof(SecretsModuleConstants))]
internal class SecretsTabItem : TabItemInstanceBase, INavigableTabItemInstance
{
    private static Uri BaseUri { get; } = SecretsModuleConstants.Uri;

    public SecretsTabItem(ILifetimeScope lifetimeScope, ITabManager tabManager)
        : base(lifetimeScope, new MutableTabReference(BaseUri))
    {
        TabManager = tabManager;
    }

    private ITabManager TabManager { get; }

    public override object View => _view ??= LifetimeScope.Resolve<SecretsManagerView>(
        new TypedParameter(typeof(SecretsTabItem), this));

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

        await ((SecretsManagerView)View).SettingsEditorView.NavigateAsync(uri);
        return true;
    }
}
