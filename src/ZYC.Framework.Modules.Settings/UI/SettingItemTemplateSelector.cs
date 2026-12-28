using System.Windows;
using System.Windows.Controls;
using ZYC.Framework.Modules.Settings.Abstractions;

namespace ZYC.Framework.Modules.Settings.UI;

internal class SettingItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate? BooleanTemplate { get; set; }
    public DataTemplate? TextTemplate { get; set; }
    public DataTemplate? ArrayTemplate { get; set; }
    public DataTemplate? EnumTemplate { get; set; }
    public DataTemplate? MultilineTextTemplate { get; set; }

    public override DataTemplate? SelectTemplate(object? item, DependencyObject container)
    {
        if (item is not ISettingEditorItem setting)
        {
            return base.SelectTemplate(item, container);
        }

        if (setting.IsMultiline)
        {
            return MultilineTextTemplate;
        }

        if (setting.IsStringArray)
        {
            return ArrayTemplate;
        }

        if (setting.ValueType.IsEnum)
        {
            return EnumTemplate;
        }

        return Type.GetTypeCode(setting.ValueType) switch
        {
            TypeCode.Boolean => BooleanTemplate,
            TypeCode.String or TypeCode.Int32 or TypeCode.Double => TextTemplate,
            _ => base.SelectTemplate(item, container)
        };
    }
}
