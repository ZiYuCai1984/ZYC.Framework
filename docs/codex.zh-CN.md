<p align="center">
  <a href="./codex.md">English</a> |
  <a href="./codex.ja.md">日本語</a> |
  <a href="./codex.zh-CN.md">简体中文</a> |
  <a href="./codex.zh-TW.md">繁體中文</a> |
  <a href="./codex.ko.md">한국어</a> |
</p>


# OpenAI Codex 集成

在 ZYC.Framework 中，每个 Codex 会话都有独立的 WPF 标签页。可以把会话放在一个工作区，在另一个工作区查看源码或 Aspire 日志。

## 从一条日志找到源码

1. 在 Windows 上安装 [Codex CLI](https://learn.chatgpt.com/docs/codex/cli)。宿主会自动启动本机的 `codex app-server`。
2. 在标题栏确认当前账号。若尚未登录，选择 **Codex → Account → Sign In**，在浏览器中登录 ChatGPT。若误关登录页，可从账号按钮下方的弹窗选择 **Open Browser** 或 **Copy Link** 继续登录。
3. 打开 **Codex → Home**，点击 **Open folder…** 选择项目目录。要试用下面的例子，请选择本地 ZYC.Framework 仓库的根目录。发送前可以调整模型和推理强度。
4. 输入下面的问题，点击 **Send**。新会话会在独立标签页中打开。

> 在 Aspire 的 Talking Clock 示例中，`Tick` 和 `Tock` 每秒切换一次，为什么 `The time is {time}` 这条日志大约每两秒才出现一次？请给出指向相关代码行的本地 Markdown 链接，只解释，不修改文件。

点击回答中的文件链接，打开 [`TalkingClockResource.cs`](../src/ZYC.Framework.Modules.Aspire/ExtensionResources/TalkingClockResource.cs#L41-L57)。每轮循环只调用一次 `LogInformation` 记录时间。`Tick` 和 `Tock` 之后各有一次 `Task.Delay`，两次等待结束后才会记录下一个时间。

回复中的相对路径以会话的工作目录为基准。链接带有 `#L41` 或 `#L41-L57` 这样的行号时，文本预览会选中对应的代码行。

## 新建或继续会话

- **Working Directories** 按目录列出未归档的会话。点击目录旁的箭头展开或折叠列表，点击目录名回到 **Home**，在该目录下准备新会话。点击会话标题则打开历史记录，可以接着提问。
- **Codex → Recent Threads** 可跨目录重新打开最近查看的会话。若会话已在另一个工作区打开，会直接切换到原标签页。
- **Home** 会保留工作目录、草稿、模型和推理强度。在 **Send** 旁的菜单中选择 `Enter` 或 `Ctrl+Enter`，这一设置对 Home 和会话页同时生效。

## 查看执行过程与审批请求

回答和命令输出会实时显示。点击 **Stop** 可中断当前轮次。回答完成后，展开 **Worked for …** 查看执行过的命令和输出，展开文件变更查看差异。

需要审批时，请在输入框上方核对命令、工作目录、网络访问目标或拟写入的文件。**Accept** 仅允许本次请求，**Accept for session** 在本次会话期间也允许同类请求，**Decline** 拒绝本次请求。

如果等待审批的会话在所有工作区中都不可见，可从状态栏的 **Codex approvals** 选择 **Open thread**，回到对应会话处理。

### CodexConfig

新建或恢复会话时，宿主会发送以下设置，优先于 `config.toml` 中的对应值。

| 框架设置 | 默认值 | 对应的 CLI 设置 |
| --- | --- | --- |
| `CodexConfig.Sandbox` | `workspace-write` | `sandbox_mode` |
| `CodexConfig.ApprovalPolicy` | `on-request` | `approval_policy` |

## 账号与剩余额度

在 **Codex → Account** 中选择 **Refresh** 重新读取账号，或选择 **Sign Out** 退出登录。使用 ChatGPT 账号时，状态栏的 **Codex remaining** 会根据服务端返回的数据，显示 5 小时和每周额度的剩余百分比。

## 用 RPC 日志排查问题

从会话右上角的 JSON 按钮打开该会话的日志。在 **Method** 中输入 `turn/start`，选择对应记录，核对发出的消息和服务端响应。要查看后续流式通知，清空 **Method** 并勾选 **Deltas**。

排查登录或连接问题时，打开 **Codex → RPC Log**，选择 **Session** 查看不属于某个会话的消息。**Pause** 只暂停界面更新，后台仍会记录。日志保存在内存中，**Clear** 会清除所有会话的日志。

找不到 `codex.exe`、初始化超时或审批策略与预期不符时，参见[故障排查](troubleshooting.zh-CN.md#codex)。

## 在其他模块中接入 Codex

### 打开内置界面

引用 `ZYC.Framework.Modules.Codex.Abstractions`，通过宿主的 `ITabManager` 打开 Home 并选中工作目录。用户发送第一条消息时才会创建会话。

```csharp
using ZYC.Framework.Modules.Codex.Abstractions;

await tabManager.NavigateAsync(
    CodexModuleConstants.CreateNewThreadUri(@"C:\Projects\MyApp"));
```

Home 发出第一条消息后会发布 [`CodexThreadStartedEvent`](../src/ZYC.Framework.Modules.Codex.Threads.Abstractions/Event/CodexThreadStartedEvent.cs)。可通过 `IEventAggregator` 订阅该事件，从 `ThreadId` 取得会话 ID。以下两行分别打开会话和该会话的 RPC 日志。

```csharp
await tabManager.NavigateAsync(CodexModuleConstants.CreateThreadUri(threadId));
await tabManager.NavigateAsync(CodexModuleConstants.CreateRpcLogUri(threadId));
```

### 自定义会话视图

[内置模块](built-in-modules.zh-CN.md)中的 `Codex.Accounts` 和 `Codex.Threads` 通过 [`ICodexSession`](../src/ZYC.Framework.Modules.Codex.Abstractions/ICodexSession.cs) 共享 `Codex` 模块的连接。客户端使用 [ZYC.Codex.Protocol](https://github.com/ZiYuCai1984/ZYC.Codex.Protocol) 提供的 C# 类型，通过标准输入输出与本机的 `codex app-server` 交换 JSON-RPC 消息。

自定义视图可以注入 `ICodexSession`，参考 [`CodexThreadConversation`](../src/ZYC.Framework.Modules.Codex.Threads/Conversation/CodexThreadConversation.cs) 处理历史记录和实时消息。

1. `ListThreadsAsync(cancellationToken)` 每次返回一份快照。历史记录较多时会先返回首页，再返回完整列表，后者应替换前者。
2. 先订阅 `ObserveThread(threadId)`，再调用 `ReadThreadAsync(threadId)`。读取期间暂存收到的通知，显示历史记录后再按顺序处理。更新界面时切回 UI 线程，关闭视图时释放订阅。
3. 向已有会话发送消息前，先用 `ResumeThreadAsync(threadId)` 在当前连接上恢复会话。`SendAsync` 返回只代表服务端已接受请求，首批通知可能更早到达。
4. 收到 `CodexSessionDisconnectedEvent` 后，下一次请求会重新连接。原有订阅仍然有效。再次发送前需调用 `ResumeThreadAsync` 恢复会话。

`ObserveApprovals()` 先推送待处理的请求，再推送新请求。每个请求只采纳第一次答复。`Codex.Threads` 在会话页关闭后仍保留审批订阅。没有订阅者时，宿主会拒绝新的审批请求。
