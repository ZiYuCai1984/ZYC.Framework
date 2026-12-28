using System.Windows;
using System.Windows.Media.Effects;
using ZYC.Framework.Abstractions;

namespace ZYC.Framework.Core.Shaders;

public class FireworkEffect : ShaderEffect
{
    public static readonly DependencyProperty ProgressProperty =
        DependencyProperty.Register(
            nameof(Progress), typeof(double), typeof(FireworkEffect),
            new UIPropertyMetadata(0.0, PixelShaderConstantCallback(0)));

    public static readonly DependencyProperty SeedProperty =
        DependencyProperty.Register(
            nameof(Seed), typeof(double), typeof(FireworkEffect),
            new UIPropertyMetadata(0.0, PixelShaderConstantCallback(1)));

    private static readonly PixelShader SharedShader = new()
    {
        UriSource = UriTools.BuildShaderUri(typeof(FireworkEffect))
    };

    static FireworkEffect()
    {
        SharedShader.Freeze();
    }

    public FireworkEffect()
    {
        PixelShader = SharedShader;
        UpdateShaderValue(ProgressProperty);
        UpdateShaderValue(SeedProperty);
    }

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public double Seed
    {
        get => (double)GetValue(SeedProperty);
        set => SetValue(SeedProperty, value);
    }
}
