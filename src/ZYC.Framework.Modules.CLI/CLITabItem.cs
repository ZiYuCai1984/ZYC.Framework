using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Runtime.CompilerServices;
using Autofac;
using ZYC.CoreToolkit.Common;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.CLI.Abstractions;
using ZYC.Framework.Modules.CLI.UI;

namespace ZYC.Framework.Modules.CLI;

[Register]
[ConstantsSource(typeof(CLIModuleConstants))]
internal class CLITabItem : TabItemInstanceBase, INotifyPropertyChanged
{
    public CLITabItem(
        ILifetimeScope lifetimeScope,
        TabReference tabReference,
        CLITabItemIndexPool indexPool,
        CLIState cliState) : base(lifetimeScope, tabReference)
    {
        CLIUriOptions = UriBinder.Bind<CLIUriOptions>(TabReference.Uri);
        CLIState = cliState;
        IndexPool = indexPool;
        Lease = IndexPool.AcquireLease()
            .DisposeWith(CompositeDisposable);

        cliState.ObserveProperty(nameof(CLIState.Icon))
            .Subscribe(_ => OnPropertyChanged(nameof(Icon)))
            .DisposeWith(CompositeDisposable);
    }

    private CompositeDisposable CompositeDisposable { get; } = new();

    public override object View => _view ??= LifetimeScope.Resolve<CLIView>(
        new TypedParameter(typeof(CLIUriOptions), CLIUriOptions));

    private CLIUriOptions CLIUriOptions { get; }

    private CLIState CLIState { get; }

    private CLITabItemIndexPool IndexPool { get; }

    private IndexPool.Lease Lease { get; }

    public override string Title => $"{CLIModuleConstants.DefaultTitle} - {Lease.Index}";

    /// <summary>
    ///     The icon of <see cref="CLIConfig.StartupCommandLine" /> cached in <see cref="CLIState" />;
    ///     a tab started with its own command line keeps the default icon.
    /// </summary>
    public new string Icon => string.IsNullOrWhiteSpace(CLIUriOptions.StartupCommandLineOverride)
        ? CLIState.Icon
        : CLIModuleConstants.Icon;

    public override bool Localization => false;

    public event PropertyChangedEventHandler? PropertyChanged;

    public override void Dispose()
    {
        base.Dispose();

        CompositeDisposable.Dispose();
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}