using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;

namespace ZYC.Framework.Modules.Codex.Accounts.Commands;

[RegisterSingleInstance]
internal class CodexLoginCommand : CodexAccountCommandBase
{
    public CodexLoginCommand(ILifetimeScope lifetimeScope)
        : base(lifetimeScope)
    {
    }

    public override bool CanExecute(object? parameter)
    {
        return CodexAccountManager.CanLogin;
    }

    protected override Task ExecuteCoreAsync()
    {
        return CodexAccountManager.StartLoginAsync();
    }
}