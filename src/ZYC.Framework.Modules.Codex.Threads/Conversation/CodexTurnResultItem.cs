using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Threads.Conversation;

/// <summary>The end of a turn that failed or was interrupted. Turns that complete normally add no entry.</summary>
internal class CodexTurnResultItem : CodexThreadItem
{
    private string? _errorMessage;

    private TurnStatus _status;

    public CodexTurnResultItem(string turnId)
        : base(turnId)
    {
    }

    public TurnStatus Status
    {
        get => _status;
        private set => SetProperty(ref _status, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public void Update(Turn turn)
    {
        Status = turn.Status;
        ErrorMessage = turn.Error.IsSpecified ? turn.Error.Value?.Message : null;
    }
}
