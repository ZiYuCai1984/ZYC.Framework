using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;

namespace ZYC.Framework.Modules.Settings;

[RegisterSingleInstance]
internal class SettingsTabItemFactory : TabItemFactoryBase
{
    public override Task<bool> CheckUriMatchedAsync(Uri uri)
    {
        return Task.FromResult(SettingsTabItem.CanNavigate(uri));
    }

    public override async Task<ITabItemInstance> CreateTabItemInstanceAsync(TabItemCreationContext context)
    {
        var tabItem = context.Resolve<SettingsTabItem>();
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
