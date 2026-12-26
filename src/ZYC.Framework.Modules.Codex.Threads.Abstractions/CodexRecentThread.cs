namespace ZYC.Framework.Modules.Codex.Threads.Abstractions;

/// <summary>
///     A locally visited Codex thread.
/// </summary>
/// <param name="ThreadId">The thread id used to reopen the tab.</param>
/// <param name="Title">The last known tab title, or the thread id until a title is available.</param>
public record CodexRecentThread(string ThreadId, string Title);