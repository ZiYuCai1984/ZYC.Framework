<p align="center">
  <a href="./codex.md">English</a> |
  <a href="./codex.ja.md">日本語</a> |
  <a href="./codex.zh-CN.md">简体中文</a> |
  <a href="./codex.zh-TW.md">繁體中文</a> |
  <a href="./codex.ko.md">한국어</a> |
</p>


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
