using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Threads.Conversation;

internal class CodexFileChangeItem : CodexThreadItem
{
    private CodexFileChange[] _changes = [];

    private bool _isExpanded;

    private PatchApplyStatus _status;

    public CodexFileChangeItem(string id)
        : base(id)
    {
    }

    public CodexFileChange[] Changes
    {
        get => _changes;
        private set => SetProperty(ref _changes, value);
    }

    public PatchApplyStatus Status
    {
        get => _status;
        private set => SetProperty(ref _status, value);
    }

    /// <summary>Kept here because the view discards entry containers that scroll out of view.</summary>
    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetProperty(ref _isExpanded, value);
    }

    public void Update(FileChangeThreadItem item)
    {
        Changes = item.Changes.Select(CodexFileChange.FromChange).ToArray();
        Status = item.Status;
    }
}
