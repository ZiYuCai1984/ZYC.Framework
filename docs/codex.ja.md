<p align="center">
  <a href="./codex.md">English</a> |
  <a href="./codex.ja.md">日本語</a> |
  <a href="./codex.zh-CN.md">简体中文</a> |
  <a href="./codex.zh-TW.md">繁體中文</a> |
  <a href="./codex.ko.md">한국어</a> |
</p>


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
