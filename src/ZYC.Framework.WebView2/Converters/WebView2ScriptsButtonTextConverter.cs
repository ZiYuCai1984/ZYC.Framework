using ZYC.Framework.Abstractions.WebView2;
using ZYC.Framework.Core.Converters;
using ZYC.Framework.Core.Localizations;

namespace ZYC.Framework.WebView2.Converters;

internal class WebView2ScriptsButtonTextConverter : ValueConverterBase<IWebView2Script[], string>
{
    protected override string InternalConvert(IWebView2Script[] value)
    {
        return $"{L.T("Scripts")} ({value.Length})  ";
    }

    protected override IWebView2Script[] InternalConvertBack(string value)
    {
        throw new NotSupportedException();
    }
}
