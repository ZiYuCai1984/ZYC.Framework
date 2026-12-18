using ZYC.CoreToolkit.Extensions.Autofac.Attributes;

namespace ZYC.Framework.Modules.Codex.Accounts.UI;

[RegisterSingleInstance]
internal partial class CodexUsageStatusBarItemView
{
    public CodexUsageStatusBarItemView(CodexRateLimitManager codexRateLimitManager)
    {
        InitializeComponent();
        DataContext = codexRateLimitManager;
    }
}
