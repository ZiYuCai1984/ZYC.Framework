using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Codex.Commands;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
internal class CodexCancelLoginMainMenuItem : CodexAccountMainMenuItemBase
{
    public CodexCancelLoginMainMenuItem(CodexCancelLoginCommand codexCancelLoginCommand)
        : base("Cancel Sign In", codexCancelLoginCommand)
    {
    }
}
