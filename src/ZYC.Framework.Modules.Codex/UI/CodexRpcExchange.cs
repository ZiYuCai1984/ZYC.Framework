using System.ComponentModel;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ZYC.Framework.Modules.Codex.UI;

/// <summary>
///     One row of the RPC log: a request and, once it arrives, its reply; a notification; or a reply whose request is
///     no longer recorded.
/// </summary>
internal class CodexRpcExchange : INotifyPropertyChanged
{
    private string? _detailText;

    public CodexRpcExchange(CodexRpcMessage message)
    {
        Message = message;
    }

    private static JsonSerializerOptions IndentedOptions { get; } = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public CodexRpcMessage Message { get; }

    public CodexRpcMessage? Reply { get; private set; }

    public string? Method => Message.Method;

    /// <summary>The thread the message names, or else the one its reply names, as for thread/start.</summary>
    public string? ThreadId => Message.ThreadId ?? Reply?.ThreadId;

    /// <summary>Streaming notifications such as item/agentMessage/delta, one per chunk of output.</summary>
    public bool IsDelta => Method?.EndsWith("delta", StringComparison.OrdinalIgnoreCase) == true;

    public bool IsError => (Reply ?? Message).Kind == CodexRpcMessageKind.Error;

    public double? DurationMilliseconds => Reply == null
        ? null
        : Math.Round((Reply.Timestamp - Message.Timestamp).TotalMilliseconds);

    /// <summary>The message and its reply as indented JSON. Formatted when first shown.</summary>
    public string DetailText => _detailText ??= Reply == null
        ? Format(Message.Line)
        : Format(Message.Line) + Environment.NewLine + Environment.NewLine + Format(Reply.Line);

    /// <summary>The message and its reply as they were sent, one line each.</summary>
    public string Lines => Reply == null ? Message.Line : Message.Line + Environment.NewLine + Reply.Line;

    public event PropertyChangedEventHandler? PropertyChanged;

    public void SetReply(CodexRpcMessage reply)
    {
        var threadId = ThreadId;
        Reply = reply;
        _detailText = null;

        OnPropertyChanged(nameof(Reply));
        OnPropertyChanged(nameof(IsError));
        OnPropertyChanged(nameof(DurationMilliseconds));
        OnPropertyChanged(nameof(DetailText));
        OnPropertyChanged(nameof(Lines));
        if (ThreadId != threadId)
        {
            OnPropertyChanged(nameof(ThreadId));
        }
    }

    private static string Format(string line)
    {
        try
        {
            using var document = JsonDocument.Parse(line);
            return JsonSerializer.Serialize(document.RootElement, IndentedOptions);
        }
        catch (JsonException)
        {
            return line;
        }
    }

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
