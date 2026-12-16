using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Codex.Commands;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
internal class CodexLogoutMainMenuItem : CodexAccountMainMenuItemBase
{
    public CodexLogoutMainMenuItem(CodexLogoutCommand codexLogoutCommand)
        : base("Sign Out", codexLogoutCommand)
    {
    }
}
