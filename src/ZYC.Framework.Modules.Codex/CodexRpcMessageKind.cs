namespace ZYC.Framework.Modules.Codex;

/// <summary>The JSON-RPC message type of a line, read from its top-level members.</summary>
internal enum CodexRpcMessageKind
{
    Request,
    Notification,
    Response,
    Error,

    /// <summary>The line is not a JSON object, or has none of the members that identify a message.</summary>
    Invalid
}
