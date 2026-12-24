using System.Windows;
using System.Windows.Documents;

namespace ZYC.MdXaml;

public class CallbackHolder
{
    private HyperLinkClickCallback _callback;

    public CallbackHolder(HyperLinkClickCallback callback)
    {
        _callback = callback;
    }

    public void Clicked(object sender, RoutedEventArgs args)
    {
        var hyperlink = sender as Hyperlink;
        if (hyperlink is not null)
        {
            string? url = hyperlink.CommandParameter as string;
            _callback.Invoke(url!);
        }
    }
}
