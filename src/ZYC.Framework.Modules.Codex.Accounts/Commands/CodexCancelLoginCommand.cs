using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;

namespace ZYC.Framework.Modules.Codex.Accounts.Commands;

[RegisterSingleInstance]
internal class CodexCancelLoginCommand : CodexAccountCommandBase
{
    public CodexCancelLoginCommand(ILifetimeScope lifetimeScope)
        : base(lifetimeScope)
    {
    }

    public override bool CanExecute(object? parameter)
    {
        return CodexAccountManager.Login != null;
    }

    protected override Task ExecuteCoreAsync()
    {
        return CodexAccountManager.CancelLoginAsync();
    }
}