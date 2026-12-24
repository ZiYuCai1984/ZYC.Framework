using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Codex.Accounts.Commands;

namespace ZYC.Framework.Modules.Codex.Accounts;

[RegisterSingleInstance]
internal class CodexLoginMainMenuItem : CodexAccountMainMenuItemBase
{
    public CodexLoginMainMenuItem(CodexLoginCommand codexLoginCommand)
        : base("Sign In", codexLoginCommand)
    {
    }
}
