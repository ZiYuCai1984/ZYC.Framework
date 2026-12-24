using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Runtime.CompilerServices;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Codex.Accounts.Commands;

namespace ZYC.Framework.Modules.Codex.Accounts;

/// <summary>
///     Hidden while its command cannot execute, so only the actions that apply to the current account state are shown.
/// </summary>
internal abstract class CodexAccountMainMenuItemBase : MainMenuItem, INotifyPropertyChanged, IDisposable
{
    protected CodexAccountMainMenuItemBase(string title, CodexAccountCommandBase command)
    {
        Info = new MenuItemInfo
        {
            Title = title,
            Localization = false
        };

        Command = command;
        command.ObserveCanExecuteChanged()
            .Subscribe(_ => OnPropertyChanged(nameof(IsHidden)))
            .DisposeWith(CompositeDisposable);
    }

    protected CompositeDisposable CompositeDisposable { get; } = new();

    public override bool IsHidden => !Command.CanExecute(null);

    public void Dispose()
    {
        CompositeDisposable.Dispose();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}