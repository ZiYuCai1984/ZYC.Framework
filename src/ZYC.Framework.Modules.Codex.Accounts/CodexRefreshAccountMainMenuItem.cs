using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Codex.Accounts.Commands;

namespace ZYC.Framework.Modules.Codex.Accounts;

[RegisterSingleInstance]
internal class CodexRefreshAccountMainMenuItem : CodexAccountMainMenuItemBase
{
    public CodexRefreshAccountMainMenuItem(CodexRefreshAccountCommand codexRefreshAccountCommand)
        : base("Refresh", codexRefreshAccountCommand)
    {
    }
}
