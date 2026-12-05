using System.IO;
using System.Reactive.Disposables;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ZYC.Framework.Core;

public static class FrameworkElementTools
{
    /// <summary>
    ///     Runs <paramref name="action" /> once, the first time <paramref name="element" /> is loaded.
    ///     Runs it immediately when the element is already loaded.
    /// </summary>
    /// <returns>
    ///     A subscription that cancels the pending call when disposed. It does nothing once the call has run.
    /// </returns>
    /// <remarks>
    ///     The handler removes itself after the first <see cref="FrameworkElement.Loaded" /> event and is referenced
    ///     only by <paramref name="element" />, so it never keeps the element alive. Dispose the result only when the
    ///     element may be discarded before it is ever loaded and <paramref name="action" /> must not run after that
    ///     (for example, in the element's own <c>Dispose</c>). Otherwise the result can be ignored.
    /// </remarks>
    public static IDisposable OnFirstLoaded(this FrameworkElement element, Action action)
    {
        if (element.IsLoaded)
        {
            action();
            return Disposable.Empty;
        }

        void OnLoaded(object sender, RoutedEventArgs e)
        {
            element.Loaded -= OnLoaded;
            action();
        }

        element.Loaded += OnLoaded;
        return Disposable.Create(() => element.Loaded -= OnLoaded);
    }

    public static void SaveToBmp(FrameworkElement visual, string fileName)
    {
        var encoder = new BmpBitmapEncoder();
        SaveUsingEncoder(visual, fileName, encoder);
    }

    public static void SaveToPng(FrameworkElement visual, string fileName)
    {
        var encoder = new PngBitmapEncoder();
        SaveUsingEncoder(visual, fileName, encoder);
    }

    public static void SaveToJpeg(FrameworkElement visual, string fileName)
    {
        var encoder = new JpegBitmapEncoder();
        SaveUsingEncoder(visual, fileName, encoder);
    }

    private static void SaveUsingEncoder(FrameworkElement visual, string fileName, BitmapEncoder encoder)
    {
        var bitmap = new RenderTargetBitmap((int)visual.ActualWidth, (int)visual.ActualHeight, 96, 96,
            PixelFormats.Pbgra32);
        var visualSize = new Size(visual.ActualWidth, visual.ActualHeight);
        visual.Measure(visualSize);
        visual.Arrange(new Rect(visualSize));
        bitmap.Render(visual);
        var frame = BitmapFrame.Create(bitmap);
        encoder.Frames.Add(frame);

        using var stream = File.Create(fileName);
        encoder.Save(stream);
    }
}