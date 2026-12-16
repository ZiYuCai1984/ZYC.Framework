using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Codex.Commands;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
internal class CodexOpenBrowserMainMenuItem : CodexAccountMainMenuItemBase
{
    public CodexOpenBrowserMainMenuItem(CodexOpenBrowserCommand codexOpenBrowserCommand)
        : base("Open Browser", codexOpenBrowserCommand)
    {
    }
}
