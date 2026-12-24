using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;

namespace ZYC.Framework.Modules.Codex.Accounts.Commands;

[RegisterSingleInstance]
internal class CodexRefreshAccountCommand : CodexAccountCommandBase
{
    public CodexRefreshAccountCommand(ILifetimeScope lifetimeScope)
        : base(lifetimeScope)
    {
    }

    protected override Task ExecuteCoreAsync()
    {
        return CodexAccountManager.ReadAccountAsync();
    }
}