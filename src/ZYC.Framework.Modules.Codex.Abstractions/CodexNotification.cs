using System.Text.Json;
using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Abstractions;

/// <summary>
///     A server notification with both its raw parameters and the strongly typed message.
/// </summary>
public class CodexNotification
{
    /// <summary>
    ///     Creates a notification.
    /// </summary>
    /// <param name="method">The JSON-RPC method, such as <c>item/completed</c>.</param>
    /// <param name="threadId"><c>params.threadId</c>, or null when the notification has none.</param>
    /// <param name="params">The raw parameters.</param>
    /// <param name="message">The typed notification, or null when it could not be read.</param>
    public CodexNotification(string method, string? threadId, JsonElement @params, ServerNotification? message)
    {
        Method = method;
        ThreadId = threadId;
        Params = @params;
        Message = message;
    }

    /// <summary>The JSON-RPC method, such as <c>item/completed</c>.</summary>
    public string Method { get; }

    /// <summary>
    ///     <c>params.threadId</c>, or null. The parameter types share no interface, so it is read once here for filtering.
    /// </summary>
    public string? ThreadId { get; }

    /// <summary>The raw parameters, for notifications <see cref="Message" /> does not cover.</summary>
    public JsonElement Params { get; }

    /// <summary>The typed notification; null when the method is unknown or does not match the schema.</summary>
    public ServerNotification? Message { get; }
}
