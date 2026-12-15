using System.Windows;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Modules.WebBrowser.Abstractions;
using ZYC.Framework.Modules.WebBrowser.Commands;

namespace ZYC.Framework.Modules.WebBrowser;

[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class OpenInDefaultBrowserTabItemHeaderContextMenuItem
{
    public OpenInDefaultBrowserTabItemHeaderContextMenuItem(
        ITabItemInstance tabItemInstance,
        OpenInDefaultBrowserCommand command) : base(tabItemInstance)
    {
        InitializeComponent();

        //Visibility answers "can this kind of tab ever do it", IsEnabled (from the command's CanExecute) answers
        //"can it right now": a web tab showing about:blank or a local file keeps the item, disabled.
        Command = command;
        Visibility = tabItemInstance is IWebTabItemInstance || command.CanExecute(tabItemInstance)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    public override int Order { get; } = WebBrowserTabItemHeaderContextMenuItemOrder.OpenInDefaultBrowser;
}
