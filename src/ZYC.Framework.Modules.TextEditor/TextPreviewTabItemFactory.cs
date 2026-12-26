using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;

namespace ZYC.Framework.Modules.TextEditor;

[RegisterSingleInstance]
internal class TextPreviewTabItemFactory : ITabItemFactory
{
    public int Priority => 30;

    public bool IsSingle => false;

    public bool CanReuse(ITabItemInstance instance, Uri uri)
    {
        return instance is TextPreviewTabItem preview && preview.CanNavigate(uri);
    }

    public async Task<ITabItemInstance> CreateTabItemInstanceAsync(TabItemCreationContext context)
    {
        // Keep the location out of the tab URI so even a repeated link requests a new jump.
        var uri = context.Uri;
        var documentUri = uri.Fragment.Length == 0 ? uri : new Uri(uri.GetLeftPart(UriPartial.Query));
        var preview = context.Resolve<TextPreviewTabItem>(
            new TypedParameter(typeof(TabReference), new TabReference(documentUri)));
        if (uri.Fragment.Length > 0)
        {
            await preview.TryNavigateAsync(uri);
        }

        return preview;
    }

    public async Task<bool> CheckUriMatchedAsync(Uri uri)
    {
        await Task.CompletedTask;
        return TextDocumentTools.IsTextFile(uri);
    }
}
