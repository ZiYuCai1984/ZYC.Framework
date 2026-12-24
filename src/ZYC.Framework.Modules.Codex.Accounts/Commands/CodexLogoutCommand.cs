using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;

namespace ZYC.Framework.Modules.Codex.Accounts.Commands;

[RegisterSingleInstance]
internal class CodexLogoutCommand : CodexAccountCommandBase
{
    public CodexLogoutCommand(ILifetimeScope lifetimeScope)
        : base(lifetimeScope)
    {
    }

    public override bool CanExecute(object? parameter)
    {
        return CodexAccountManager.Account != null;
    }

    protected override Task ExecuteCoreAsync()
    {
        return CodexAccountManager.LogoutAsync();
    }
}