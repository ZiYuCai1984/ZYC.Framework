namespace ZYC.Framework.Modules.Codex;

/// <summary>Whether a JSON-RPC line was written to codex app-server or read from it.</summary>
internal enum CodexRpcDirection
{
    Sent,
    Received
}
