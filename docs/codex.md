<p align="center">
  <a href="./codex.md">English</a> |
  <a href="./codex.ja.md">日本語</a> |
  <a href="./codex.zh-CN.md">简体中文</a> |
  <a href="./codex.zh-TW.md">繁體中文</a> |
  <a href="./codex.ko.md">한국어</a> |
</p>


# OpenAI Codex integration

Each Codex thread opens in a native WPF tab in ZYC.Framework. Keep the conversation in one workspace and the source code or Aspire logs in another.

## Trace a log entry to its source

1. Install the [Codex CLI](https://learn.chatgpt.com/docs/codex/cli) on Windows. The host starts `codex app-server` locally for you.
2. Check the account in the title bar. If you are signed out, choose **Codex → Account → Sign In** and sign in to ChatGPT in your browser. If you close the sign-in page, use **Open Browser** or **Copy Link** below the account button to return to it.
3. Open **Codex → Home**, choose **Open folder…**, and select your project folder. For this example, use the root of a local ZYC.Framework checkout. You can change the model and reasoning effort before sending.
4. Enter the following prompt and select **Send**. The new thread opens in its own tab.

> In the Aspire Talking Clock example, `Tick` and `Tock` alternate every second. Why does `The time is {time}` appear in the log only about every two seconds? Include a local Markdown link to the relevant lines. Explain the code without editing any files.

Follow the file link in the reply to [`TalkingClockResource.cs`](../src/ZYC.Framework.Modules.Aspire/ExtensionResources/TalkingClockResource.cs#L41-L57). The loop calls `LogInformation` once to log the time. It then waits after `Tick` and again after `Tock`. Both `Task.Delay` calls finish before the loop logs the next timestamp.

The thread resolves relative links from its working directory. A fragment such as `#L41` or `#L41-L57` selects the corresponding lines in the text preview.

## Start or continue a thread

- **Working Directories** groups unarchived threads by folder. Use the arrow to expand or collapse a folder. Select its name to prepare a new thread in **Home**, or a thread title to read the history and continue the conversation.
- **Codex → Recent Threads** reopens recently viewed threads across folders. If the thread is already open in another workspace, the host focuses that tab.
- **Home** remembers the working directory, draft, model, and reasoning effort. The menu beside **Send** sets the send shortcut to `Enter` or `Ctrl+Enter` for both Home and thread tabs.

## Review activity and approvals

Replies and command output stream into the thread. Select **Stop** to interrupt the current turn. Once the reply is complete, expand **Worked for …** to inspect commands and their output. Expand a file change to review the diff.

When an approval request appears above the prompt, check the command, working directory, network destination, or proposed file changes. **Accept** allows this request once. **Accept for session** also allows similar requests for the rest of the session. **Decline** rejects the request.

If no workspace is showing the waiting thread, select **Open thread** under **Codex approvals** in the status bar to review the request.

### CodexConfig

When starting or resuming a thread, the host sends these settings. They take precedence over the corresponding entries in `config.toml`.

| Framework setting | Default | CLI setting |
| --- | --- | --- |
| `CodexConfig.Sandbox` | `workspace-write` | `sandbox_mode` |
| `CodexConfig.ApprovalPolicy` | `on-request` | `approval_policy` |

## Account and remaining usage

Under **Codex → Account**, choose **Refresh** to read the account again or **Sign Out** to sign out. For ChatGPT accounts, **Codex remaining** in the status bar shows the percentage left in each five-hour or weekly window the server reports.

## Diagnose a request with the RPC log

Select the JSON button in the upper-right corner of a thread to open its filtered log. Enter `turn/start` in **Method** and select the matching row to compare the outgoing message with the server response. Clear **Method** and enable **Deltas** to see the streamed notifications that follow.

For sign-in or connection issues, open **Codex → RPC Log** and select **Session** to show messages with no thread ID. **Pause** freezes the view while recording continues. The log lives in memory. **Clear** removes the recorded messages for all threads.

See [Troubleshooting](troubleshooting.md#codex) if the host cannot find `codex.exe`, initialization times out, or approvals differ from what you expect.

## Use Codex from another module

### Open the built-in tabs

Reference `ZYC.Framework.Modules.Codex.Abstractions` and use the host's `ITabManager` to open Home with a working directory selected. The thread starts when the user sends the first message.

```csharp
using ZYC.Framework.Modules.Codex.Abstractions;

await tabManager.NavigateAsync(
    CodexModuleConstants.CreateNewThreadUri(@"C:\Projects\MyApp"));
```

Home publishes [`CodexThreadStartedEvent`](../src/ZYC.Framework.Modules.Codex.Threads.Abstractions/Event/CodexThreadStartedEvent.cs) after sending the first message. Subscribe through `IEventAggregator` to get the event's `ThreadId`. The following calls open the thread and its filtered RPC log, respectively.

```csharp
await tabManager.NavigateAsync(CodexModuleConstants.CreateThreadUri(threadId));
await tabManager.NavigateAsync(CodexModuleConstants.CreateRpcLogUri(threadId));
```

### Build a custom thread view

The [built-in modules](built-in-modules.md) `Codex.Accounts` and `Codex.Threads` share the Codex module's connection through [`ICodexSession`](../src/ZYC.Framework.Modules.Codex.Abstractions/ICodexSession.cs). The client uses the C# types from [ZYC.Codex.Protocol](https://github.com/ZiYuCai1984/ZYC.Codex.Protocol) to exchange JSON-RPC messages over the standard streams of the local `codex app-server` process.

Inject `ICodexSession` into your view. See [`CodexThreadConversation`](../src/ZYC.Framework.Modules.Codex.Threads/Conversation/CodexThreadConversation.cs) for an implementation that combines saved history with live updates.

1. Each result from `ListThreadsAsync(cancellationToken)` is a snapshot. For a long history, the first page arrives early. Replace it with the full list when it arrives.
2. Subscribe to `ObserveThread(threadId)` before calling `ReadThreadAsync(threadId)`. Buffer notifications during the read and apply them in order after displaying the history. Dispatch UI updates to the UI thread and dispose the subscription when the view closes.
3. Before sending to a saved thread, call `ResumeThreadAsync(threadId)` to load it on the current connection. A successful `SendAsync` means the server accepted the turn. Notifications can arrive before the call returns.
4. After `CodexSessionDisconnectedEvent`, the next request reconnects. Existing subscriptions survive the reconnect. Call `ResumeThreadAsync` again before sending.

`ObserveApprovals()` delivers pending requests first, then new ones. Only the first decision counts. `Codex.Threads` keeps a subscription active even when no thread tab is open. With no subscribers, the host declines new approval requests.
