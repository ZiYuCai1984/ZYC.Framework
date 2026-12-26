using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Threads.Conversation;

/// <summary>A consecutive run of work between messages that stay visible.</summary>
internal class CodexTurnActivityItem : CodexThreadItem
{
    private bool _isExpanded;

    private CodexTurnActivityItem(CodexThreadItem[] items, long? durationMs)
        : base($"activity:{items[0].Id}")
    {
        Items = items;
        DurationMs = durationMs;
    }

    public CodexThreadItem[] Items { get; }

    public long? DurationMs { get; }

    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetProperty(ref _isExpanded, value);
    }

    public static CodexThreadItem[] Group(CodexThreadItem[] items, long? startedAt, long? durationMs)
    {
        // Older turns can omit the phase on every message. Keep their last reply visible.
        var answer = items.OfType<CodexAgentMessageItem>().LastOrDefault(message =>
            message.Phase == MessagePhase.FinalAnswer);
        answer ??= items.OfType<CodexAgentMessageItem>().LastOrDefault(message => message.Phase == null);

        // Turn timestamps are in seconds. Stop the clock before the answer itself streamed.
        if (answer?.StartedAtMs is { } end && startedAt is { } start && end >= start * 1000)
        {
            durationMs = end - start * 1000;
        }

        bool IsActivity(CodexThreadItem item)
        {
            return item is CodexCommandItem or CodexFileChangeItem
                   || item is CodexAgentMessageItem { Phase: MessagePhase.Commentary or null } && item != answer;
        }

        var lastActivity = Array.FindLastIndex(items, IsActivity);
        if (lastActivity < 0)
        {
            return items;
        }

        var result = new List<CodexThreadItem>();
        var index = 0;
        while (index < items.Length)
        {
            // Keep follow-ups and partial answers in place.
            if (!IsActivity(items[index]))
            {
                result.Add(items[index++]);
                continue;
            }

            var first = index++;
            while (index < items.Length && IsActivity(items[index]))
            {
                index++;
            }

            // Only the last group shows the elapsed time for the whole turn.
            var duration = index - 1 == lastActivity ? durationMs : null;
            result.Add(new CodexTurnActivityItem(items[first..index], duration));
        }

        return result.ToArray();
    }
}
