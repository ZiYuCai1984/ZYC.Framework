using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ZYC.Framework.Modules.Codex.Threads.Conversation;

/// <summary>
///     One entry of a thread's conversation, keyed by its protocol item id (or turn id for turn results) so later
///     updates for the same id change it in place.
/// </summary>
internal abstract class CodexThreadItem : INotifyPropertyChanged
{
    private bool _isStreaming;

    protected CodexThreadItem(string id)
    {
        Id = id;
    }

    public string Id { get; }

    /// <summary>
    ///     The item was started live and has not completed, so deltas still apply to it. Items read from history never
    ///     stream: their text may already contain earlier deltas, so they wait for item/completed instead.
    /// </summary>
    public bool IsStreaming
    {
        get => _isStreaming;
        set => SetProperty(ref _isStreaming, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
