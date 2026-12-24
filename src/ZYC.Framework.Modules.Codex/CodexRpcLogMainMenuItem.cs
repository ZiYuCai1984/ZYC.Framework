using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
internal class CodexRpcLogMainMenuItem : MainMenuItem
{
    public CodexRpcLogMainMenuItem(ILifetimeScope lifetimeScope)
    {
        Info = new MenuItemInfo
        {
            Title = "RPC Log",
            Localization = false
        };

        Command = lifetimeScope.CreateNavigateCommand(CodexModuleConstants.RpcLogUri);
    }
}
