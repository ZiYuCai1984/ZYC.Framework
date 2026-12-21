using System.Text.Json;

namespace ZYC.Framework.Modules.Codex;

/// <summary>One JSON-RPC line exchanged with codex app-server, exactly as it was written or read.</summary>
/// <param name="Timestamp">When the line was recorded.</param>
/// <param name="Connection">The connection's sequence number; request ids start over on every connection.</param>
/// <param name="Direction">Whether the line was written or read.</param>
/// <param name="Kind">The message type.</param>
/// <param name="Id">The id as raw JSON, so that the number 1 and the string "1" stay distinct.</param>
/// <param name="Method">The method of a request or notification.</param>
/// <param name="ThreadId">The thread the message names, or null.</param>
/// <param name="Line">The line itself.</param>
internal record CodexRpcMessage(
    DateTime Timestamp,
    int Connection,
    CodexRpcDirection Direction,
    CodexRpcMessageKind Kind,
    string? Id,
    string? Method,
    string? ThreadId,
    string Line)
{
    /// <summary>
    ///     Reads the top-level members of a line. A line that is not valid JSON is kept as
    ///     <see cref="CodexRpcMessageKind.Invalid" />.
    /// </summary>
    public static CodexRpcMessage Parse(int connection, CodexRpcDirection direction, string line)
    {
        var timestamp = DateTime.Now;
        try
        {
            using var document = JsonDocument.Parse(line);
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                var id = root.TryGetProperty("id", out var idElement) ? idElement.GetRawText() : null;
                var method = root.TryGetProperty("method", out var methodElement) &&
                             methodElement.ValueKind == JsonValueKind.String
                    ? methodElement.GetString()
                    : null;

                var kind = (method, id) switch
                {
                    ({ }, { }) => CodexRpcMessageKind.Request,
                    ({ }, null) => CodexRpcMessageKind.Notification,
                    (null, { }) when root.TryGetProperty("error", out _) => CodexRpcMessageKind.Error,
                    (null, { }) when root.TryGetProperty("result", out _) => CodexRpcMessageKind.Response,
                    _ => CodexRpcMessageKind.Invalid
                };

                var body = root.TryGetProperty("params", out var parameters) ? parameters
                    : root.TryGetProperty("result", out var result) ? result
                    : default;

                return new CodexRpcMessage(timestamp, connection, direction, kind, id, method, FindThreadId(body),
                    line);
            }
        }
        catch (JsonException)
        {
        }

        return new CodexRpcMessage(timestamp, connection, direction, CodexRpcMessageKind.Invalid, null, null, null,
            line);
    }

    private static string? FindThreadId(JsonElement body)
    {
        if (body.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (body.TryGetProperty("threadId", out var threadId) && threadId.ValueKind == JsonValueKind.String)
        {
            return threadId.GetString();
        }

        // thread/started and the thread/start, thread/resume and thread/read responses name it in a thread object.
        return body.TryGetProperty("thread", out var thread) && thread.ValueKind == JsonValueKind.Object &&
               thread.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String
            ? id.GetString()
            : null;
    }
}
