using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Threads.Conversation;

internal record CodexFileChange(string Path, CodexFileChangeKind Kind, string Diff)
{
    public static CodexFileChange FromChange(FileUpdateChange change)
    {
        var kind = change.Kind switch
        {
            AddPatchChangeKind => CodexFileChangeKind.Add,
            DeletePatchChangeKind => CodexFileChangeKind.Delete,
            _ => CodexFileChangeKind.Update
        };

        return new CodexFileChange(change.Path, kind, change.Diff);
    }
}
