using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Codex.Accounts.Commands;

namespace ZYC.Framework.Modules.Codex.Accounts;

[RegisterSingleInstance]
internal class CodexLogoutMainMenuItem : CodexAccountMainMenuItemBase
{
    public CodexLogoutMainMenuItem(CodexLogoutCommand codexLogoutCommand)
        : base("Sign Out", codexLogoutCommand)
    {
    }
}
