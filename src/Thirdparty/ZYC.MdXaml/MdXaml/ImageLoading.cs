using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace ZYC.MdXaml;

internal class ImageLoading
{
    private readonly string? _tag;
    private readonly string _urlTxt;
    private readonly string? _tooltipTxt;
    private readonly InlineUIContainer _container;
    private readonly Action<InlineUIContainer, Image?, ImageSource?>? _onSuccess;

    private readonly Style? _imageStyle;
    private readonly bool _disabledContextMenu;

    public ImageLoading(
        Markdown owner,
        string? tag, string urlTxt, string? tooltipTxt,
        InlineUIContainer container,
        Action<InlineUIContainer, Image?, ImageSource?>? onSuccess)
    {
        _tag = tag;
        _urlTxt = urlTxt;
        _tooltipTxt = owner.DisabledTootip ? "" : tooltipTxt;
        _container = container;
        _onSuccess = onSuccess;

        _imageStyle = owner.ImageStyle;
        _disabledContextMenu = owner.DisabledContextMenu;
    }

    public void Treats(Task<ImageLoaderManager.Result<FrameworkElement>> task)
    {
        var dispatcher = Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
        dispatcher.Invoke(async () => Treats(await task));
    }

    public void Treats(ImageLoaderManager.Result<FrameworkElement> result)
    {
        var element = result.Value;

        if (element is null)
        {
            _container.Child = new Label()
            {
                Foreground = Brushes.Red,
                Content = "!" + _urlTxt + "\r\n" + result.ErrorMessage
            };
        }
        else
        {
            Setup(element);
        }
    }


    private void Setup(FrameworkElement element)
    {
        if (!string.IsNullOrWhiteSpace(_tag))
        {
            element.Tag = _tag;
        }

        if (!string.IsNullOrWhiteSpace(_tooltipTxt))
        {
            element.ToolTip = _tooltipTxt;
        }

        var image = element as Image;
        if (image is not null)
        {
            if (_imageStyle is null)
            {
                image.Margin = new Thickness(0);
            }
            else
            {
                image.Style = _imageStyle;
            }

            if (!_disabledContextMenu)
            {
                ImageContextMenu.Attach(image, _urlTxt);
            }

            if (image.Source is BitmapSource bs)
            {
                if (bs.IsDownloading)
                {
                    Binding binding = new(nameof(BitmapImage.Width));
                    binding.Source = bs;
                    binding.Mode = BindingMode.OneWay;

                    BindingExpressionBase bindingExpression = BindingOperations.SetBinding(image, Image.WidthProperty, binding);
                    bs.DownloadCompleted += downloadCompletedHandler;

                    void downloadCompletedHandler(object? sender, EventArgs e)
                    {
                        bs.DownloadCompleted -= downloadCompletedHandler;
                        bs.Freeze();
                        bindingExpression.UpdateTarget();
                    }
                }
                else
                {
                    image.Width = bs.Width;
                }

            }
        }

        _container.Child = element;
        _onSuccess?.Invoke(_container, image, image?.Source);
    }
}
