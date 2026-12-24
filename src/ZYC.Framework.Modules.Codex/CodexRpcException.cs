using System.Text.Json;

namespace ZYC.Framework.Modules.Codex;

/// <summary>
///     A JSON-RPC error: an error response from codex app-server, or the error to reply to a server request.
/// </summary>
internal class CodexRpcException : Exception
{
    public const long MethodNotFound = -32601;

    public const long InternalError = -32603;

    public CodexRpcException(long code, string message, JsonElement? errorData = null)
        : base(message)
    {
        Code = code;
        ErrorData = errorData;
    }

    public long Code { get; }

    public JsonElement? ErrorData { get; }
}
