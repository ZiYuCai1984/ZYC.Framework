using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Threads.Conversation;

internal class CodexAgentMessageItem : CodexThreadItem
{
    private string _text = "";

    public CodexAgentMessageItem(string id)
        : base(id)
    {
    }

    public string Text
    {
        get => _text;
        private set => SetProperty(ref _text, value);
    }

    public MessagePhase? Phase { get; private set; }

    public long? StartedAtMs { get; private set; }

    public void Update(AgentMessageThreadItem item, long? startedAtMs)
    {
        Text = item.Text;
        if (item.Phase.IsSpecified && item.Phase.Value is { } phase)
        {
            Phase = phase;
        }

        // Live timestamps can be on item/started alone, while history carries them on the item.
        StartedAtMs ??= startedAtMs ?? (item.StartedAtMs.IsSpecified ? item.StartedAtMs.Value : null);
    }

    public void Append(string delta)
    {
        Text += delta;
    }
}
