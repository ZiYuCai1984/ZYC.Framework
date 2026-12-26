<p align="center">
  <a href="./codex.md">English</a> |
  <a href="./codex.ja.md">日本語</a> |
  <a href="./codex.zh-CN.md">简体中文</a> |
  <a href="./codex.zh-TW.md">繁體中文</a> |
  <a href="./codex.ko.md">한국어</a> |
</p>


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
