using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Threads.Conversation;

internal class CodexUserMessageItem : CodexThreadItem
{
    private string _text = "";

    public CodexUserMessageItem(string id)
        : base(id)
    {
    }

    public string Text
    {
        get => _text;
        private set => SetProperty(ref _text, value);
    }

    public void Update(UserMessageThreadItem item)
    {
        // Only text input is shown; images and mentions are left out.
        Text = string.Join(Environment.NewLine, item.Content.OfType<TextUserInput>().Select(input => input.Text));
    }
}
