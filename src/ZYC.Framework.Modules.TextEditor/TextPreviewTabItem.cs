using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.TextEditor.Abstractions;
using ZYC.Framework.Modules.TextEditor.UI;

namespace ZYC.Framework.Modules.TextEditor;

[Register]
internal class TextPreviewTabItem : TabItemInstanceBase, IFileBackedTabItemInstance, INavigableTabItemInstance
{
    public TextPreviewTabItem(
        ILifetimeScope lifetimeScope,
        TabReference tabReference) : base(lifetimeScope, tabReference)
    {
    }

    public override string Host => TextEditorModuleConstants.PreviewHost;

    public override string Title => TextDocumentTools.GetDisplayName(TabReference.Uri.LocalPath);

    public override string Icon => TextEditorModuleConstants.PreviewIcon;

    public override bool Localization => false;

    public override object View => _view ??= LifetimeScope.Resolve<TextPreviewView>(
        new TypedParameter(typeof(Uri), TabReference.Uri));

    public bool CanNavigate(Uri uri)
    {
        return uri.IsAbsoluteUri && uri.IsFile &&
               string.Equals(TabReference.Uri.LocalPath, uri.LocalPath, StringComparison.OrdinalIgnoreCase);
    }

    public Task<bool> TryNavigateAsync(Uri uri)
    {
        if (!CanNavigate(uri))
        {
            return Task.FromResult(false);
        }

        ((TextPreviewView)View).NavigateToFragment(uri.Fragment);
        return Task.FromResult(true);
    }
}
