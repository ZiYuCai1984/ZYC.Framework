using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;

namespace ZYC.Framework.Modules.Codex.Accounts.Commands;

[RegisterSingleInstance]
internal class CodexOpenBrowserCommand : CodexAccountCommandBase
{
    public CodexOpenBrowserCommand(ILifetimeScope lifetimeScope)
        : base(lifetimeScope)
    {
    }

    public override bool CanExecute(object? parameter)
    {
        return CodexAccountManager.Login != null;
    }

    protected override Task ExecuteCoreAsync()
    {
        CodexAccountManager.OpenBrowser();
        return Task.CompletedTask;
    }
}