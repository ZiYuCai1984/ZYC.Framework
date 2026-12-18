using System.ComponentModel;
using System.Runtime.CompilerServices;
using ZYC.Framework.Abstractions.MainMenu;
using ZYC.Framework.Modules.Codex.Accounts.Commands;

namespace ZYC.Framework.Modules.Codex.Accounts;

/// <summary>
///     Hidden while its command cannot execute, so only the actions that apply to the current account state are shown.
/// </summary>
internal abstract class CodexAccountMainMenuItemBase : MainMenuItem, INotifyPropertyChanged
{
    protected CodexAccountMainMenuItemBase(string title, CodexAccountCommandBase command)
    {
        Info = new MenuItemInfo
        {
            Title = title,
            Localization = false
        };

        Command = command;
        command.CanExecuteChanged += (_, _) => OnPropertyChanged(nameof(IsHidden));
    }

    public override bool IsHidden => !Command.CanExecute(null);

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
