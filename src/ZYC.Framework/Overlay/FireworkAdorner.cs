using System.Windows;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using ZYC.Framework.Core.Shaders;

namespace ZYC.Framework.Overlay;

internal class FireworkAdorner : Adorner
{
    private const int MaxBursts = 6;

    private FireworkAdorner(UIElement target, Point position) : base(target)
    {
        IsHitTestVisible = false;
        var size = Random.Shared.Next(280, 361);
        Bounds = new Rect(position.X - size / 2.0, position.Y - size / 2.0, size, size);
    }

    private Rect Bounds { get; }

    private static bool IsShaderUnavailable { get; set; }

    public static void Show(UIElement target, Point position)
    {
        if (IsShaderUnavailable
            || !RenderCapability.IsPixelShaderVersionSupported(3, 0)
            || AdornerLayer.GetAdornerLayer(target) is not { } layer)
        {
            return;
        }

        FireworkEffect effect;
        try
        {
            effect = new FireworkEffect { Seed = Random.Shared.NextDouble() };
        }
        catch
        {
            IsShaderUnavailable = true;
            throw;
        }

        var bursts = layer.GetAdorners(target)?.OfType<FireworkAdorner>().ToArray();
        if (bursts is { Length: >= MaxBursts })
        {
            bursts[0].Effect?.BeginAnimation(FireworkEffect.ProgressProperty, null);
            layer.Remove(bursts[0]);
        }

        var burst = new FireworkAdorner(target, position) { Effect = effect };
        var animation = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(1.05));
        animation.Completed += (_, _) => layer.Remove(burst);
        effect.BeginAnimation(FireworkEffect.ProgressProperty, animation);
        layer.Add(burst);
    }

    public static UIElement? FindTarget(DependencyObject? current)
    {
        if (IsShaderUnavailable)
        {
            return null;
        }

        // Use the outermost layer so scrolling and switching tabs do not move the burst.
        AdornerDecorator? root = null;
        while (current != null)
        {
            if (current is HwndHost)
            {
                return null;
            }

            if (current is AdornerDecorator decorator)
            {
                root = decorator;
            }

            current = current is ContentElement content
                ? ContentOperations.GetParent(content) ?? LogicalTreeHelper.GetParent(content)
                : VisualTreeHelper.GetParent(current);
        }

        return root?.Child;
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        drawingContext.DrawRectangle(Brushes.Transparent, null, Bounds);
    }
}
