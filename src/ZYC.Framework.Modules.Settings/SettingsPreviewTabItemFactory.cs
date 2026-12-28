using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;

namespace ZYC.Framework.Modules.Settings;

[RegisterSingleInstance]
internal class SettingsPreviewTabItemFactory : TabItemFactoryBase
{
    public override Task<bool> CheckUriMatchedAsync(Uri uri)
    {
        return Task.FromResult(SettingsPreviewTabItem.CanNavigate(uri));
    }

    public override async Task<ITabItemInstance> CreateTabItemInstanceAsync(TabItemCreationContext context)
    {
        var tabItem = context.Resolve<SettingsPreviewTabItem>();
        try
        {
            await tabItem.TryNavigateAsync(context.Uri);
            return tabItem;
        }
        catch
        {
            tabItem.Dispose();
            throw;
        }
    }
}
