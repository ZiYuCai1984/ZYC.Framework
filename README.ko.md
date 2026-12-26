<p align="center">
  <a href="./README.md">English</a> |
  <a href="./README.ja.md">日本語</a> |
  <a href="./README.zh-CN.md">简体中文</a> |
  <a href="./README.zh-TW.md">繁體中文</a> |
  <a href="./README.ko.md">한국어</a> |
</p>

<p align="center">
  <img src="./src/ZYC.Framework.Build.NuGet/app.png" alt="ZYC.Framework Logo" width="120" />
</p>

<h1 align="center">ZYC.Framework</h1>

<p align="center">


<b>.NET 10</b>과 <b>WPF</b>를 기반으로 구축된 고성능, 모듈화, 확장 가능한 데스크톱 자동화 프레임워크입니다.

</p>

<p align="center">
  <a href="https://www.nuget.org/packages/ZYC.Framework.Alpha">
    <img src="https://img.shields.io/nuget/v/ZYC.Framework.Alpha?include_prereleases=true&logo=nuget" alt="NuGet Version" />
  </a>
  <a href="https://www.nuget.org/packages/ZYC.Framework.Alpha">
    <img src="https://img.shields.io/nuget/dt/ZYC.Framework.Alpha?logo=nuget&label=Downloads" alt="NuGet Downloads" />
  </a>
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Platform-WPF-orange" alt="Platform" />
  <img src="https://img.shields.io/badge/License-MIT-green" alt="License" />
</p>

<p align="center">
  <a href="https://github.com/ZiYuCai1984/ZYC.Framework/actions/workflows/publish-nuget-manual.yml">
    <img src="https://img.shields.io/github/actions/workflow/status/ZiYuCai1984/ZYC.Framework/publish-nuget-manual.yml?branch=main&label=build&logo=github" alt="NuGet manual workflow" />
  </a>
  <a href="https://github.com/ZiYuCai1984/ZYC.Framework/actions/workflows/publish-nuget-nightly.yml">
    <img src="https://img.shields.io/github/actions/workflow/status/ZiYuCai1984/ZYC.Framework/build-nightly.yml?branch=main&label=nightly%20build&logo=github" alt="Build nightly workflow" />
  </a>
</p>

---



## 📖  개요



**ZYC.Framework**은 **WPF**의 표현력 있는 UI 기능과 **.NET 10**의 최신 기능을 결합한 현대적인 데스크톱 자동화 솔루션입니다. 모듈화된 아키텍처를 통해 복잡한 자동화 시스템의 개발과 유지보수를 단순화하는 것을 목표로 합니다.




본 프로젝트는 분산 애플리케이션 오케스트레이션을 위해 **.NET Aspire**를 깊이 통합하고 있으며, **Blazor** 및 **WebView2** 기반의 하이브리드 접근 방식을 지원하여 Web UI와 네이티브 데스크톱 경험 중 필요에 따라 선택할 수 있습니다.


<p align="center">
  <a href="./docs/images/overview.png">
    <img src="./docs/images/overview.png" alt="TalkingClockResource.cs alongside the file browser and Aspire console logs" width="100%" />
  </a><br />
  한 창에서 파일 목록, C# 코드, Aspire 실시간 로그 보기
</p>

---



## ✨  주요 기능

- **모듈화 아키텍처**: 비즈니스 로직을 분리하여 동적 로딩과 독립적인 개발을 지원합니다.
- **현대적인 UI 경험**: WPF 기반으로 **다중 워크스페이스** 및 **다중 탭** 인터랙션을 지원합니다.
- **하이브리드 개발**:
  - **WebView2**를 통한 최신 Web 애플리케이션 임베딩.
  - **Blazor**를 활용한 데스크톱 환경에서의 Web 컴포넌트 재사용.
- **클라우드 네이티브 대응**: **.NET Aspire** 내장 지원으로 서비스 탐색, 거버넌스 및 배포를 단순화합니다.
- **OpenAI Codex 통합**으로 프로젝트별 대화 관리, 명령 실행 승인, 파일 변경 내용 검토를 WPF 네이티브 탭에서 할 수 있습니다.
- **엔터프라이즈 지향 기능 내장 (Batteries Included)**:
  - **작업 관리**: 작업 스케줄링 및 전체 라이프사이클 관리.
  - **예외 처리**: 강력한 전역 오류 수집 및 진단 메커니즘.
  - **다국어 지원**: 글로벌 애플리케이션을 위한 내장 로컬라이제이션 기능.

---



## 🤖 OpenAI Codex

이 선택 기능은 로컬 Codex CLI를 사용합니다. **Codex → Home**에서 프로젝트 폴더를 선택합니다. Aspire 로그 한 줄을 붙여 넣고 해당 로그를 출력하는 코드의 링크를 요청해 보세요. 답변의 링크를 열면 인접한 작업 영역에서 소스 코드와 대화를 나란히 비교할 수 있습니다.

[Codex 통합 가이드](docs/codex.ko.md)


---





## 🛠️  기술 스택

- **Runtime**: .NET 10 SDK
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Hybrid UI**: WebView2 + Blazor
- **Orchestration**: .NET Aspire
- **Architecture**: Modular Monolith / Plugin-based

---



## 🚀  빠른 시작


자세한 내용은 다음 가이드를 참고하세요:


👉 **[빠른 시작 가이드 (quick-start.ko.md)](docs/quick-start.ko.md)**


👉 **[데모 설치 프로그램 다운로드](https://github.com/ZiYuCai1984/ZYC.Framework/releases/download/v1.6.9/ZYC.Framework.Setup.1.6.9.exe)**

### 프로젝트 생성


권장 시작 방식은 전역 dotnet tool입니다. CLI를 설치하거나 업데이트한 뒤 `zyc new`로 호스트 프로젝트를 만듭니다:

```bash
dotnet tool install --global ZYC.Framework.CLI --version 1.6.9
dotnet tool update --global ZYC.Framework.CLI --version 1.6.9
zyc new MyCompany.Tools --template minimal
```


수동으로 통합해야 하는 경우 코어 패키지를 NuGet으로 직접 추가할 수 있습니다:

```bash
dotnet add package ZYC.Framework.Alpha --version 1.6.9
```

---



## 문서

| 가이드 | 목적 |
| --- | --- |
| [빠른 시작](docs/quick-start.ko.md) | 프로젝트를 만들고 수동 생성 대체 흐름을 이해합니다. |
| [아키텍처](docs/architecture.ko.md) | 시작, 모듈 로딩, 구성, 탐색, 런타임 서비스를 이해합니다. |
| [탐색과 워크스페이스](docs/navigation-workspace.ko.md) | URI 탐색, 탭, 워크스페이스, 복원 타이밍을 다룹니다. |
| [확장 지점](docs/extension-points.ko.md) | 모듈이 호스트를 확장할 수 있는 공개 지점을 확인합니다. |
| [내장 모듈](docs/built-in-modules.ko.md) | 내장 모듈과 주요 책임을 확인합니다. |
| [OpenAI Codex](docs/codex.ko.md) | 스레드를 시작하고 변경 내용을 검토하는 방법과 다른 모듈에서 Codex를 여는 방법을 알아봅니다. |
| [모듈 개발](docs/module-development.ko.md) | 계약, `ModuleBase`, 메뉴, 탭을 포함한 런타임 모듈을 만듭니다. |
| [프로젝트 템플릿](docs/project-templates.ko.md) | `minimal` 및 `modular` CLI 템플릿을 선택하고 이해합니다. |
| [문제 해결](docs/troubleshooting.ko.md) | CLI, 모듈 로딩, 라우팅, NuGet 모듈, Aspire, 터미널 문제를 진단합니다. |



---






## 기능

### 핵심 프레임워크

| 기능        | 설명                                   |
| --------- | ------------------------------------ |
| 모듈 아키텍처   | 기능을 모듈 단위로 구성하고 동적 확장을 지원합니다.        |
| 멀티 워크스페이스 | 워크스페이스 분할, 병합, 재배치 지원.               |
| 멀티 탭 탐색   | URI 기반 탭 탐색 및 복원.                    |
| 확장 가능한 메뉴 | 메인 메뉴 및 다양한 UI 확장 지점 제공.             |
| 알림 시스템    | Toast 및 Banner 알림 제공.                |
| UI 인터랙션   | BusyWindow, Overlay, Drag & Drop 지원. |
| 하이브리드 UI  | `WebView2` + `Blazor` 기반 UI.         |
| 설정 및 상태   | 설정과 상태 로컬 저장.                        |
| 단일 인스턴스   | 단일 인스턴스 실행 지원.                       |
| MCP 노출    | MCP 도구로 기능 노출 가능.                    |

### 내장 모듈

내장 모듈은 텍스트 미리 보기 및 편집, `HexEditor` 바이너리 편집, 파일 탐색, Web 콘텐츠 및 터미널 도구를 제공합니다. **File → Open → Binary File**에서 바이너리 파일을 열 수 있습니다. 전체 모듈 목록, 사용법 및 제한 사항은 [내장 모듈](docs/built-in-modules.ko.md)을 참고하세요.

### 개발 및 배포

| 기능        | 설명               |
| --------- | ---------------- |
| CLI 도구    | 명령줄 인터페이스.       |
| 모듈 템플릿    | 새 모듈 생성 템플릿.     |
| 문서 생성     | README / 문서 생성.  |
| NuGet 패키징 | NuGet 패키지 빌드.    |
| 설치 프로그램   | 데스크톱 설치 프로그램 빌드. |





---



## 📸  UI 미리보기

<table align="center">
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/move-tab.gif">
        <img src="./docs/images/move-tab.gif" alt="Moving the Hex Editor tab next to a PNG preview in another workspace" width="400" />
      </a><br />
      다른 작업 영역으로 탭을 옮겨 PNG 원본과 헤더 비교
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/blazor-host.png">
        <img src="./docs/images/blazor-host.png" alt="BlazorDemoView.xaml.cs alongside the embedded login page" width="400" />
      </a><br />
      WPF 탭에 Blazor 페이지 삽입
    </td>
  </tr>
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/modules.png">
        <img src="./docs/images/modules.png" alt="Local Modules showing the Aspire dependencies of Mock and Translator" width="400" />
      </a><br />
      Aspire에 의존하는 모듈 확인
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/aspire-dashboard.gif">
        <img src="./docs/images/aspire-dashboard.gif" alt="Opening the TalkingClock console logs in the Aspire dashboard" width="400" />
      </a><br />
      Aspire 리소스 목록에서 실시간 로그 열기
    </td>
  </tr>
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/taskmanager.gif">
        <img src="./docs/images/taskmanager.gif" alt="One counting task pauses and resumes while others keep running" width="400" />
      </a><br />
      작업 관리자에서 작업 일시 중지 및 재개
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/mcp-inspector.png">
        <img src="./docs/images/mcp-inspector.png" alt="MCP Inspector showing the language resources returned by LanguageManager" width="400" />
      </a><br />
      MCP Inspector에서 언어 리소스 조회
    </td>
  </tr>
</table>

---



## 📄  라이선스


본 프로젝트는 [MIT License](LICENSE) 하에 오픈소스로 제공됩니다.

---



## 💖  감사의 말


본 프로젝트는 다음 오픈소스 프로젝트를 사용하거나(또는 일부 구현을 참고하였습니다):

* [MahApps.Metro](https://github.com/MahApps/MahApps.Metro): UI 프레임워크.
* [MdXaml](https://github.com/whistyun/MdXaml): Markdown 렌더링.
* [titanium-web-proxy](https://github.com/justcoding121/titanium-web-proxy): 프록시 코어.
* [EasyWindowsTerminalControl](https://github.com/mitchcapper/EasyWindowsTerminalControl): 터미널 통합.
* [WPFHexaEditor](https://github.com/abbaye/WpfHexEditorIDE): 16진수 편집기 컨트롤.
* [ZYC.Codex.Protocol](https://github.com/ZiYuCai1984/ZYC.Codex.Protocol): Codex app-server 프로토콜의 C# 형식 정의.

> 라이선스 및 저작권은 각 프로젝트의 원저작자에게 귀속됩니다.
> 본 저장소는 각 프로젝트의 라이선스 조건을 준수하여 사용 및 참조합니다.

---



## 🤝  기여하기


Issue 및 Pull Request를 환영합니다. 제안 사항이나 버그를 발견하셨다면 언제든지 Issue를 열거나 PR을 제출해 주세요.
