<p align="center">
  <a href="./codex.md">English</a> |
  <a href="./codex.ja.md">日本語</a> |
  <a href="./codex.zh-CN.md">简体中文</a> |
  <a href="./codex.zh-TW.md">繁體中文</a> |
  <a href="./codex.ko.md">한국어</a> |
</p>

<!--doc-l10n:begin codex-content-->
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
<!--doc-l10n:locale ja-->
# OpenAI Codex 連携

ZYC.Framework では、Codex のスレッドごとに WPF のネイティブタブが開きます。一方のワークスペースに会話を表示したまま、もう一方でソースコードや Aspire のログを確認できます。

## ログから出力元のコードをたどる

1. Windows に [Codex CLI](https://learn.chatgpt.com/docs/codex/cli) をインストールします。ホストがローカルで `codex app-server` を自動的に起動します。
2. タイトルバーで現在のアカウントを確認します。サインインしていなければ **Codex → Account → Sign In** を選び、ブラウザーで ChatGPT にサインインします。途中でページを閉じた場合は、アカウントボタンの下にある **Open Browser** または **Copy Link** から再開できます。
3. **Codex → Home** を開き、**Open folder…** で作業するフォルダーを選びます。この例ではローカルの ZYC.Framework リポジトリのルートを選びます。送信前にモデルと推論の強度を変更できます。
4. 次の質問を入力して **Send** を選ぶと、新しいスレッドが別のタブで開きます。

> Aspire の Talking Clock の例では、`Tick` と `Tock` が 1 秒ごとに切り替わるのに、`The time is {time}` がログに出るのは約 2 秒ごとなのはなぜですか。ローカルファイルの該当行への Markdown リンクを付けて、ファイルを変更せずに説明してください。

回答のファイルリンクから [`TalkingClockResource.cs`](../src/ZYC.Framework.Modules.Aspire/ExtensionResources/TalkingClockResource.cs#L41-L57) を開きます。ループ内で時刻を記録する `LogInformation` の呼び出しは 1 回です。`Tick` の後と `Tock` の後にそれぞれ `Task.Delay` があり、両方の待機が終わってから次の時刻が記録されます。

回答に含まれる相対パスはスレッドの作業ディレクトリを基準に解決されます。リンクに `#L41` や `#L41-L57` が付いていると、テキストプレビューで該当行が選択されます。

## スレッドの開始と再開

- **Working Directories** には未アーカイブのスレッドがディレクトリ別に並びます。矢印で一覧を開閉できます。ディレクトリ名を選ぶと **Home** に戻り、そのディレクトリで新しいスレッドを始められます。スレッド名を選ぶと、履歴を読んで会話を続けられます。
- **Codex → Recent Threads** から、ディレクトリを問わず最近表示したスレッドを開けます。別のワークスペースですでに開いていれば、そのタブに移動します。
- **Home** は作業ディレクトリ、下書き、モデル、推論の強度を記憶します。**Send** の横のメニューで送信キーを `Enter` または `Ctrl+Enter` に設定すると、Home とスレッドの両方に適用されます。

## 実行内容と承認要求を確認する

回答とコマンド出力は届いた順に表示されます。**Stop** で進行中のターンを中断できます。回答が完了したら **Worked for …** を展開して実行したコマンドと出力を確認できます。ファイルの変更を展開すると差分が表示されます。

承認要求が入力欄の上に表示されたら、コマンド、作業ディレクトリ、ネットワークの接続先、ファイルの変更案を確認します。**Accept** は今回の要求だけを許可します。**Accept for session** は同じセッション内の以降の同種の要求も許可します。**Decline** は今回の要求を拒否します。

承認待ちのスレッドがどのワークスペースにも表示されていない場合は、ステータスバーの **Codex approvals** から **Open thread** を選んでそのスレッドに移動できます。

### CodexConfig

スレッドの開始時と再開時に、ホストは以下の設定を送信します。これらの値は `config.toml` の対応する設定より優先されます。

| フレームワークの設定 | 既定値 | 対応する CLI 設定 |
| --- | --- | --- |
| `CodexConfig.Sandbox` | `workspace-write` | `sandbox_mode` |
| `CodexConfig.ApprovalPolicy` | `on-request` | `approval_policy` |

## アカウントと利用枠の残量

**Codex → Account** の **Refresh** でアカウントを再取得し、**Sign Out** でサインアウトします。ChatGPT アカウントでは、ステータスバーの **Codex remaining** に、サーバーが返した 5 時間枠と週間枠の残量がパーセントで表示されます。

## RPC ログで問題を調べる

スレッド右上の JSON ボタンで、そのスレッドに絞り込んだログを開きます。**Method** に `turn/start` と入力して該当行を選び、送信したメッセージとサーバーの応答を照合します。続いて届くストリーミング通知を見るには、**Method** を空にして **Deltas** をオンにします。

サインインや接続の問題を調べるには、**Codex → RPC Log** で **Session** を選び、スレッド ID のないメッセージを表示します。**Pause** で表示の更新を止めても記録は続きます。ログはメモリ上にあり、**Clear** で全スレッドの記録が消えます。

`codex.exe` が見つからない場合、初期化がタイムアウトする場合、承認の動作が想定と異なる場合は、[トラブルシューティング](troubleshooting.ja.md#codex) を参照してください。

## 他のモジュールから Codex を利用する

### 組み込みタブを開く

`ZYC.Framework.Modules.Codex.Abstractions` を参照し、ホストの `ITabManager` で作業ディレクトリを選択した状態の Home を開きます。ユーザーが最初のメッセージを送信した時点でスレッドが作成されます。

```csharp
using ZYC.Framework.Modules.Codex.Abstractions;

await tabManager.NavigateAsync(
    CodexModuleConstants.CreateNewThreadUri(@"C:\Projects\MyApp"));
```

Home は最初のメッセージの送信後に [`CodexThreadStartedEvent`](../src/ZYC.Framework.Modules.Codex.Threads.Abstractions/Event/CodexThreadStartedEvent.cs) を発行します。`IEventAggregator` で購読すると、イベントの `ThreadId` からスレッド ID を取得できます。次の 2 行は、それぞれスレッドとそのスレッドに絞り込んだ RPC ログを開きます。

```csharp
await tabManager.NavigateAsync(CodexModuleConstants.CreateThreadUri(threadId));
await tabManager.NavigateAsync(CodexModuleConstants.CreateRpcLogUri(threadId));
```

### 独自のスレッドビューを作成する

[組み込みモジュール](built-in-modules.ja.md)の `Codex.Accounts` と `Codex.Threads` は、[`ICodexSession`](../src/ZYC.Framework.Modules.Codex.Abstractions/ICodexSession.cs) を介して `Codex` モジュールの接続を共有します。クライアントは [ZYC.Codex.Protocol](https://github.com/ZiYuCai1984/ZYC.Codex.Protocol) の C# 型を使い、ローカルの `codex app-server` と標準入出力を介して JSON-RPC メッセージをやり取りします。

ビューに `ICodexSession` を注入します。履歴とリアルタイムの通知を組み合わせる実装は [`CodexThreadConversation`](../src/ZYC.Framework.Modules.Codex.Threads/Conversation/CodexThreadConversation.cs) を参照してください。

1. `ListThreadsAsync(cancellationToken)` が返す各結果はスナップショットです。履歴が多い場合は先頭ページが先に届きます。完全な一覧が届いたら先頭ページを置き換えます。
2. `ReadThreadAsync(threadId)` を呼ぶ前に `ObserveThread(threadId)` を購読します。読み込み中の通知は一時的に保持し、履歴を表示した後に順番に適用します。画面の更新は UI スレッドで行い、ビューを閉じるときに購読を解除します。
3. 保存済みスレッドに送信する前に `ResumeThreadAsync(threadId)` で現在の接続にスレッドを読み込みます。`SendAsync` の成功はサーバーがターンを受け付けたことを示します。メソッドが戻る前に通知が届くことがあります。
4. `CodexSessionDisconnectedEvent` の後は次の要求で再接続します。購読は継続します。送信前に `ResumeThreadAsync` を再度呼びます。

`ObserveApprovals()` は応答待ちの要求を先に配信し、その後に新しい要求を配信します。各要求には最初の回答だけが適用されます。スレッドタブをすべて閉じても `Codex.Threads` は購読を維持します。購読者がいない場合、ホストは新しい承認要求を拒否します。
<!--doc-l10n:locale zh-CN-->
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
<!--doc-l10n:locale zh-TW-->
# OpenAI Codex 整合

在 ZYC.Framework 中，每個 Codex 對話都有獨立的 WPF 分頁。你可以在一個工作區保留對話，在另一個工作區查看原始碼或 Aspire 記錄。

## 從一筆記錄找到原始碼

1. 在 Windows 上安裝 [Codex CLI](https://learn.chatgpt.com/docs/codex/cli)。宿主會自動啟動本機的 `codex app-server`。
2. 在標題列確認目前的帳號。若尚未登入，選取 **Codex → Account → Sign In**，在瀏覽器中登入 ChatGPT。若不小心關閉登入頁面，可從帳號按鈕下方的快顯視窗選取 **Open Browser** 或 **Copy Link** 繼續登入。
3. 開啟 **Codex → Home**，點選 **Open folder…** 選取專案目錄。若要試用以下範例，請選取本機 ZYC.Framework 存放庫的根目錄。送出前可調整模型和推理強度。
4. 輸入以下問題，點選 **Send**。新對話會在獨立分頁中開啟。

> 在 Aspire 的 Talking Clock 範例中，`Tick` 和 `Tock` 每秒切換一次，為什麼 `The time is {time}` 這筆記錄大約每兩秒才出現一次？請附上指向相關程式碼行的本機 Markdown 連結，只解釋，不修改檔案。

點選回覆中的檔案連結，開啟 [`TalkingClockResource.cs`](../src/ZYC.Framework.Modules.Aspire/ExtensionResources/TalkingClockResource.cs#L41-L57)。迴圈中只有一次寫入時間記錄的 `LogInformation` 呼叫，`Tick` 和 `Tock` 之後各有一次 `Task.Delay`。兩次等待結束後，迴圈才會再次寫入時間。

回覆中的相對路徑以對話的工作目錄為基準。連結帶有 `#L41` 或 `#L41-L57` 這類行號時，文字預覽會選取對應的程式碼行。

## 新增或繼續對話

- **Working Directories** 依目錄列出尚未封存的對話。點選目錄旁的箭頭可展開或收合清單，點選目錄名稱可回到 **Home**，準備在該目錄下開始新對話。點選對話標題則能查看歷程記錄並繼續提問。
- **Codex → Recent Threads** 可跨目錄重新開啟最近檢視的對話。若對話已在其他工作區開啟，會直接切換到原分頁。
- **Home** 會保留工作目錄、草稿、模型和推理強度。在 **Send** 旁的選單中選取 `Enter` 或 `Ctrl+Enter`，此設定會同時套用到 Home 和對話分頁。

## 檢視執行過程與核准要求

回覆和命令輸出會即時顯示。點選 **Stop** 可中斷目前的回合。回覆完成後，展開 **Worked for …** 查看執行過的命令與輸出，展開檔案變更即可檢閱差異。

需要核准時，請在輸入框上方核對命令、工作目錄、網路存取目標或預計寫入的檔案。**Accept** 僅允許這次要求，**Accept for session** 在本次工作階段中也允許同類要求，**Decline** 則拒絕這次要求。

如果所有工作區都沒有顯示等待核准的對話，可從狀態列的 **Codex approvals** 選取 **Open thread**，回到對應的對話處理。

### CodexConfig

新增或恢復對話時，宿主會傳送以下設定，優先於 `config.toml` 中的對應值。

| 框架設定 | 預設值 | 對應的 CLI 設定 |
| --- | --- | --- |
| `CodexConfig.Sandbox` | `workspace-write` | `sandbox_mode` |
| `CodexConfig.ApprovalPolicy` | `on-request` | `approval_policy` |

## 帳號與剩餘額度

在 **Codex → Account** 中選取 **Refresh** 重新讀取帳號，或選取 **Sign Out** 登出。使用 ChatGPT 帳號時，狀態列的 **Codex remaining** 會依伺服器傳回的資料，顯示 5 小時和每週額度的剩餘百分比。

## 用 RPC 記錄排查問題

從對話右上角的 JSON 按鈕開啟該對話的記錄。在 **Method** 中輸入 `turn/start`，選取對應的記錄，核對送出的訊息和伺服器回應。若要查看後續串流通知，請清空 **Method** 並勾選 **Deltas**。

排查登入或連線問題時，開啟 **Codex → RPC Log**，選取 **Session** 查看不屬於特定對話的訊息。**Pause** 只會暫停畫面更新，背景仍會繼續記錄。記錄儲存在記憶體中，**Clear** 會清除所有對話的記錄。

找不到 `codex.exe`、初始化逾時或核准原則與預期不符時，請參閱[疑難排解](troubleshooting.zh-TW.md#codex)。

## 在其他模組中整合 Codex

### 開啟內建介面

參考 `ZYC.Framework.Modules.Codex.Abstractions`，透過宿主的 `ITabManager` 開啟 Home 並選取工作目錄。使用者送出第一則訊息時才會建立對話。

```csharp
using ZYC.Framework.Modules.Codex.Abstractions;

await tabManager.NavigateAsync(
    CodexModuleConstants.CreateNewThreadUri(@"C:\Projects\MyApp"));
```

Home 送出第一則訊息後會發佈 [`CodexThreadStartedEvent`](../src/ZYC.Framework.Modules.Codex.Threads.Abstractions/Event/CodexThreadStartedEvent.cs)。可透過 `IEventAggregator` 訂閱此事件，從 `ThreadId` 取得對話 ID。以下兩行分別開啟對話和該對話的 RPC 記錄。

```csharp
await tabManager.NavigateAsync(CodexModuleConstants.CreateThreadUri(threadId));
await tabManager.NavigateAsync(CodexModuleConstants.CreateRpcLogUri(threadId));
```

### 自訂對話檢視

[內建模組](built-in-modules.zh-TW.md)中的 `Codex.Accounts` 和 `Codex.Threads` 透過 [`ICodexSession`](../src/ZYC.Framework.Modules.Codex.Abstractions/ICodexSession.cs) 共用 `Codex` 模組的連線。用戶端使用 [ZYC.Codex.Protocol](https://github.com/ZiYuCai1984/ZYC.Codex.Protocol) 提供的 C# 型別，透過標準輸入與輸出和本機的 `codex app-server` 交換 JSON-RPC 訊息。

自訂檢視可以注入 `ICodexSession`，參考 [`CodexThreadConversation`](../src/ZYC.Framework.Modules.Codex.Threads/Conversation/CodexThreadConversation.cs) 處理歷程記錄和即時訊息。

1. `ListThreadsAsync(cancellationToken)` 每次都會傳回一份快照。歷程記錄較多時會先傳回第一頁，再傳回完整清單，後者應取代前者。
2. 先訂閱 `ObserveThread(threadId)`，再呼叫 `ReadThreadAsync(threadId)`。暫存讀取期間收到的通知，顯示歷程記錄後再依序處理。更新介面時切回 UI 執行緒，關閉檢視時釋放訂閱。
3. 向既有對話傳送訊息前，先用 `ResumeThreadAsync(threadId)` 在目前的連線上恢復對話。`SendAsync` 成功傳回只代表伺服器已接受要求，第一批通知可能更早抵達。
4. 收到 `CodexSessionDisconnectedEvent` 後，下一次要求會重新連線。原有訂閱仍然有效。再次傳送前需呼叫 `ResumeThreadAsync` 恢復對話。

`ObserveApprovals()` 先推送待處理的要求，再推送新要求。每個要求只採用第一次答覆。`Codex.Threads` 在對話分頁關閉後仍會保留核准訂閱。沒有訂閱者時，宿主會拒絕新的核准要求。
<!--doc-l10n:locale ko-->
# OpenAI Codex 통합

ZYC.Framework에서 Codex 스레드는 각각 독립된 WPF 네이티브 탭에 열립니다. 한 작업 영역에 대화를 열어 두고 다른 작업 영역에서 소스 코드나 Aspire 로그를 확인할 수 있습니다.

## 로그를 출력한 코드 찾기

1. Windows에 [Codex CLI](https://learn.chatgpt.com/docs/codex/cli)를 설치합니다. 호스트가 로컬에서 `codex app-server`를 자동으로 시작합니다.
2. 제목 표시줄에서 현재 계정을 확인합니다. 로그인하지 않았다면 **Codex → Account → Sign In**을 선택하고 브라우저에서 ChatGPT에 로그인합니다. 도중에 페이지를 닫았다면 계정 버튼 아래의 **Open Browser** 또는 **Copy Link**로 로그인을 계속할 수 있습니다.
3. **Codex → Home**을 열고 **Open folder…** 버튼으로 프로젝트 폴더를 선택합니다. 아래 예제에서는 로컬 ZYC.Framework 저장소의 루트 폴더를 선택합니다. 전송 전에 모델과 추론 강도를 변경할 수 있습니다.
4. 아래 질문을 입력하고 **Send**를 선택합니다. 새 스레드가 별도 탭에 열립니다.

> Aspire의 Talking Clock 예제에서 `Tick`과 `Tock`은 1초마다 바뀌는데, 왜 `The time is {time}` 로그는 약 2초마다 한 번씩 출력되나요? 로컬 파일의 해당 줄을 가리키는 Markdown 링크를 포함하고, 파일을 수정하지 않고 설명해 주세요.

답변의 파일 링크를 따라 [`TalkingClockResource.cs`](../src/ZYC.Framework.Modules.Aspire/ExtensionResources/TalkingClockResource.cs#L41-L57)를 엽니다. 반복문에서 시간을 기록하는 `LogInformation`은 한 번 호출됩니다. `Tick`과 `Tock` 뒤에 각각 `Task.Delay`가 있어 두 번의 대기가 모두 끝나야 다음 시간이 기록됩니다.

답변의 상대 경로는 스레드의 작업 디렉터리를 기준으로 해석됩니다. 링크에 `#L41` 또는 `#L41-L57`처럼 줄 번호가 포함되어 있으면 텍스트 미리 보기에서 해당 줄을 선택합니다.

## 새 스레드 시작 및 기존 대화 이어가기

- **Working Directories**에는 보관 처리하지 않은 스레드가 폴더별로 표시됩니다. 화살표로 목록을 펼치거나 접을 수 있습니다. 폴더 이름을 선택하면 **Home**에서 해당 폴더를 기준으로 새 스레드를 준비합니다. 스레드 제목을 선택하면 기록을 읽고 대화를 이어갈 수 있습니다.
- **Codex → Recent Threads**에서 폴더에 관계없이 최근에 본 스레드를 다시 열 수 있습니다. 다른 작업 영역에 이미 열려 있으면 해당 탭으로 이동합니다.
- **Home**은 작업 디렉터리, 초안, 모델, 추론 강도를 기억합니다. **Send** 옆 메뉴에서 전송 키를 `Enter` 또는 `Ctrl+Enter`로 설정하면 Home과 스레드 탭에 모두 적용됩니다.

## 실행 내역 및 승인 요청 검토

답변과 명령 출력은 실시간으로 표시됩니다. **Stop**을 선택하면 현재 턴을 중단합니다. 답변이 끝나면 **Worked for …** 항목을 펼쳐 실행한 명령과 출력을 확인할 수 있습니다. 파일 변경 항목을 펼치면 변경 전후의 차이가 표시됩니다.

입력란 위에 승인 요청이 나타나면 명령, 작업 디렉터리, 네트워크 연결 대상 또는 제안된 파일 변경 내용을 확인합니다. **Accept**는 이번 요청만 허용합니다. **Accept for session**은 현재 세션이 끝날 때까지 비슷한 요청도 허용합니다. **Decline**은 이번 요청을 거부합니다.

승인 대기 중인 스레드가 어느 작업 영역에도 보이지 않으면 상태 표시줄의 **Codex approvals**에서 **Open thread**를 선택해 해당 스레드로 이동합니다.

### CodexConfig

스레드를 시작하거나 재개할 때 호스트는 다음 설정을 전송합니다. 이 값은 `config.toml`의 해당 설정보다 우선합니다.

| 프레임워크 설정 | 기본값 | 해당 CLI 설정 |
| --- | --- | --- |
| `CodexConfig.Sandbox` | `workspace-write` | `sandbox_mode` |
| `CodexConfig.ApprovalPolicy` | `on-request` | `approval_policy` |

## 계정 및 남은 사용량

**Codex → Account**에서 **Refresh**를 선택하면 계정 정보를 다시 읽고 **Sign Out**을 선택하면 로그아웃합니다. ChatGPT 계정의 경우 상태 표시줄의 **Codex remaining**에 서버가 반환한 5시간 및 주간 한도별 잔여 비율이 표시됩니다.

## RPC 로그로 문제 진단하기

스레드 오른쪽 위의 JSON 버튼을 누르면 해당 스레드로 필터링된 로그가 열립니다. **Method**에 `turn/start`를 입력하고 해당 행을 선택해 보낸 메시지와 서버 응답을 비교합니다. 뒤이어 수신한 스트리밍 알림을 보려면 **Method**를 비우고 **Deltas**를 선택합니다.

로그인이나 연결 문제를 확인하려면 **Codex → RPC Log**에서 **Session**을 선택해 스레드 ID가 없는 메시지를 표시합니다. **Pause**로 화면 갱신을 멈춰도 기록은 계속됩니다. 로그는 메모리에 저장되며 **Clear**를 선택하면 모든 스레드의 기록이 지워집니다.

호스트가 `codex.exe`를 찾지 못하거나 초기화 시간이 초과되거나 승인 동작이 예상과 다르면 [문제 해결](troubleshooting.ko.md#codex)을 참조하세요.

## 다른 모듈에서 Codex 사용하기

### 내장 탭 열기

`ZYC.Framework.Modules.Codex.Abstractions`를 참조하고 호스트의 `ITabManager`를 사용해 작업 디렉터리가 선택된 상태로 Home을 엽니다. 사용자가 첫 메시지를 보내면 스레드가 생성됩니다.

```csharp
using ZYC.Framework.Modules.Codex.Abstractions;

await tabManager.NavigateAsync(
    CodexModuleConstants.CreateNewThreadUri(@"C:\Projects\MyApp"));
```

Home은 첫 메시지를 보낸 뒤 [`CodexThreadStartedEvent`](../src/ZYC.Framework.Modules.Codex.Threads.Abstractions/Event/CodexThreadStartedEvent.cs)를 게시합니다. `IEventAggregator`로 이벤트를 구독하면 `ThreadId`에서 스레드 ID를 얻을 수 있습니다. 다음 두 줄은 각각 스레드와 해당 스레드로 필터링된 RPC 로그를 엽니다.

```csharp
await tabManager.NavigateAsync(CodexModuleConstants.CreateThreadUri(threadId));
await tabManager.NavigateAsync(CodexModuleConstants.CreateRpcLogUri(threadId));
```

### 사용자 지정 스레드 뷰 만들기

[내장 모듈](built-in-modules.ko.md)인 `Codex.Accounts`와 `Codex.Threads`는 [`ICodexSession`](../src/ZYC.Framework.Modules.Codex.Abstractions/ICodexSession.cs)을 통해 `Codex` 모듈의 연결을 공유합니다. 클라이언트는 [ZYC.Codex.Protocol](https://github.com/ZiYuCai1984/ZYC.Codex.Protocol)의 C# 형식을 사용해 표준 입출력으로 로컬 `codex app-server`와 JSON-RPC 메시지를 주고받습니다.

뷰에 `ICodexSession`을 주입합니다. 저장된 기록과 실시간 업데이트를 함께 처리하는 구현은 [`CodexThreadConversation`](../src/ZYC.Framework.Modules.Codex.Threads/Conversation/CodexThreadConversation.cs)을 참조하세요.

1. `ListThreadsAsync(cancellationToken)`이 반환하는 각 결과는 스냅샷입니다. 기록이 많으면 첫 페이지가 먼저 도착합니다. 전체 목록이 도착하면 기존 목록을 교체합니다.
2. `ReadThreadAsync(threadId)`를 호출하기 전에 `ObserveThread(threadId)`를 구독합니다. 읽는 동안 받은 알림은 임시로 보관했다가 기록을 표시한 뒤 순서대로 적용합니다. UI 업데이트는 UI 스레드에서 처리하고 뷰를 닫을 때 구독을 해제합니다.
3. 저장된 스레드에 메시지를 보내기 전에 `ResumeThreadAsync(threadId)`로 현재 연결에서 스레드를 재개합니다. `SendAsync`가 성공하면 서버가 턴을 수락한 것입니다. 호출이 반환되기 전에 알림이 도착할 수 있습니다.
4. `CodexSessionDisconnectedEvent`가 발생하면 다음 요청에서 다시 연결합니다. 기존 구독은 유지됩니다. 메시지를 다시 보내기 전에 `ResumeThreadAsync`를 호출해 스레드를 재개합니다.

`ObserveApprovals()`는 대기 중인 요청부터 전달한 뒤 새 요청을 전달합니다. 각 요청은 첫 번째 응답만 반영합니다. 스레드 탭이 모두 닫혀 있어도 `Codex.Threads`는 구독을 유지합니다. 구독자가 없으면 호스트는 새 승인 요청을 거부합니다.
<!--doc-l10n:end-->
