using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Runtime.CompilerServices;
using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.CLI.Abstractions;

namespace ZYC.Framework.Modules.CLI;

[RegisterSingleInstance]
internal class CLIMainMenuItem : MainMenuItem, INotifyPropertyChanged, IDisposable
{
    public CLIMainMenuItem(
        ILifetimeScope lifetimeScope,
        CLIState cliState)
    {
        CLIState = cliState;

        Info = new MenuItemInfo
        {
            Title = CLIModuleConstants.DefaultTitle,
            Icon = CLIModuleConstants.Icon,
            Localization = false
        };

        Command = lifetimeScope.CreateNavigateCommand(CLIModuleConstants.Uri);

        cliState.ObserveProperty(nameof(CLIState.Icon))
            .Subscribe(_ => OnPropertyChanged(nameof(Icon)))
            .DisposeWith(CompositeDisposable);
    }

    private CompositeDisposable CompositeDisposable { get; } = new();

    private CLIState CLIState { get; }

    public override string Icon => CLIState.Icon;

    public void Dispose()
    {
        CompositeDisposable.Dispose();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}