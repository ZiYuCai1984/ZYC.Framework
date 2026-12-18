using System.Text.Json;
using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex;

/// <summary>
///     A server notification with both its raw parameters and the strongly typed message.
/// </summary>
internal class CodexNotification
{
    public CodexNotification(string method, string? threadId, JsonElement @params, ServerNotification? message)
    {
        Method = method;
        ThreadId = threadId;
        Params = @params;
        Message = message;
    }

    public string Method { get; }

    /// <summary>
    ///     <c>params.threadId</c>, or null. The parameter types share no interface, so it is read once here for filtering.
    /// </summary>
    public string? ThreadId { get; }

    public JsonElement Params { get; }

    /// <summary>The typed notification; null when the method is unknown or does not match the schema.</summary>
    public ServerNotification? Message { get; }
}
