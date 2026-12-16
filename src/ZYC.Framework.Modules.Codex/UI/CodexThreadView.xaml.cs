using System.Windows.Input;
using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.UI;

[Register]
internal partial class CodexThreadView
{
    public CodexThreadView(ILifetimeScope lifetimeScope, CodexThreadTabItem codexThreadTabItem)
    {
        CodexThreadTabItem = codexThreadTabItem;
        BackCommand = lifetimeScope.CreateNavigateCommand(CodexModuleConstants.Uri);

        InitializeComponent();
    }

    public CodexThreadTabItem CodexThreadTabItem { get; }

    public ICommand BackCommand { get; }
}