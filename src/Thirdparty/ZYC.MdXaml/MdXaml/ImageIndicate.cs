using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace ZYC.MdXaml;

internal class ImageIndicate
{
    public double Value { get; }
    public string Unit { get; }

    public ImageIndicate(double value, string unit)
    {
        Value = (Unit = unit) switch
        {
            "em" => value * 11,
            "ex" => value * 11 / 2,
            "Q" => value * 3.77952755905512 / 4,
            "mm" => value * 3.77952755905512,
            "cm" => value * 37.7952755905512,
            "in" => value * 96,
            "pt" => value * 1.33333333333333,
            "pc" => value * 16,
            "px" => value,
            _ => value
        };
    }

    public void ApplyToHeight(FrameworkElement image)
    {
        if (Unit == "%")
        {
            image.SetBinding(
                Image.HeightProperty,
                new Binding(nameof(Image.Width))
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.Self),
                    Converter = new MultiplyConverter(Value / 100)
                });
        }
        else
        {
            image.Height = Value;
        }
    }

    public void ApplyToWidth(FrameworkElement image)
    {
        if (Unit == "%")
        {
            var parent = image.Parent;

            for (; ; )
            {
                if (parent is FrameworkElement element)
                {
                    parent = element;
                    break;
                }
                else if (parent is FrameworkContentElement content)
                {
                    parent = content.Parent;
                }
                else break;
            }

            if (parent is FlowDocumentScrollViewer)
            {
                var binding = CreateMultiBindingForFlowDocumentScrollViewer();
                binding.Converter = new MultiMultiplyConverter2(Value / 100);
                image.SetBinding(Image.WidthProperty, binding);
            }
            else
            {
                var binding = CreateBinding(nameof(FrameworkElement.ActualWidth), typeof(FrameworkElement));
                binding.Converter = new MultiplyConverter(Value / 100);
                image.SetBinding(Image.WidthProperty, binding);
            }
        }
        else
        {
            image.Width = Value;
        }
    }

    private MultiBinding CreateMultiBindingForFlowDocumentScrollViewer()
    {
        var binding = new MultiBinding();

        var totalWidth = CreateBinding(nameof(FlowDocumentScrollViewer.ActualWidth), typeof(FlowDocumentScrollViewer));
        var verticalBarVis = CreateBinding(nameof(FlowDocumentScrollViewer.VerticalScrollBarVisibility), typeof(FlowDocumentScrollViewer));

        binding.Bindings.Add(totalWidth);
        binding.Bindings.Add(verticalBarVis);

        return binding;
    }

    private static Binding CreateBinding(string propName, Type ancestorType)
    {
        return new Binding(propName)
        {
            RelativeSource = new RelativeSource()
            {
                Mode = RelativeSourceMode.FindAncestor,
                AncestorType = ancestorType,
            }
        };
    }

    public static bool TryCreate(string valueText, string unit, out ImageIndicate indicate)
    {
        if (double.TryParse(valueText, out var value))
        {
            indicate = new ImageIndicate(value, unit);
            return true;
        }
        else
        {
            indicate = default;
            return false;
        }
    }

    class MultiplyConverter : IValueConverter
    {
        public double Value { get; }

        public MultiplyConverter(double v)
        {
            Value = v;
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Value * (Double)value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return ((Double)value) / Value;
        }
    }
    class MultiMultiplyConverter2 : IMultiValueConverter
    {
        public double Value { get; }

        public MultiMultiplyConverter2(double v)
        {
            Value = v;
        }

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var value = (double)values[0];
            var visibility = (ScrollBarVisibility)values[1];

            if (visibility == ScrollBarVisibility.Visible)
            {
                return Value * (value - SystemParameters.VerticalScrollBarWidth);
            }
            else
            {
                return Value * (Double)value;
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
