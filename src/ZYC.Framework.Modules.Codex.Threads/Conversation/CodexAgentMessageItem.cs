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

    public void Update(AgentMessageThreadItem item)
    {
        Text = item.Text;
    }

    public void Append(string delta)
    {
        Text += delta;
    }
}
