using ZYC.Codex.Protocol;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core.Commands;

namespace ZYC.Framework.Modules.Codex;

[RegisterSingleInstance]
internal class CodexAboutMainMenuItem : MainMenuItem
{
    public CodexAboutMainMenuItem()
    {
        Info = new MenuItemInfo
        {
            Title = $"Protocol Version {ProductInfo.CodexVersion}",
            Localization = false
        };

        Command = new RelayCommand(_ => false, _ => { });
    }
}