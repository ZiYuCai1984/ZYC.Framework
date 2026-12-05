using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Core.Commands;

namespace ZYC.Framework.Core.Page;

[RegisterAs(typeof(InnerErrorView), typeof(IInnerErrorView))]
public partial class InnerErrorView : IInnerErrorView
{
    public InnerErrorView(Exception exception, ErrorViewWrapSwitchCommand errorViewWrapSwitchCommand)
    {
        Exception = exception;
        ErrorViewWrapSwitchCommand = errorViewWrapSwitchCommand;

        InitializeComponent();

        this.OnFirstLoaded(() => TextEditor.Text = Exception.ToString());
    }

    public Exception Exception { get; }

    public ErrorViewWrapSwitchCommand ErrorViewWrapSwitchCommand { get; }
}