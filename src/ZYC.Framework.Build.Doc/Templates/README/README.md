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
<!--doc-meta: l10n intro-tagline -->
<!--doc-l10n:begin intro-tagline-->
A high-performance, modular, and extensible desktop automation framework built with <b>.NET 10</b> and <b>WPF</b>.
<!--doc-l10n:locale ja-->
<b>.NET 10</b> と <b>WPF</b> で構築した、高性能・モジュール型・拡張可能なデスクトップ自動化フレームワーク。
<!--doc-l10n:locale zh-CN-->
基于 <b>.NET 10</b> 和 <b>WPF</b> 构建的高性能、多模块、可扩展自动化开发框架。
<!--doc-l10n:locale zh-TW-->
一個基於 <b>.NET 10</b> 與 <b>WPF</b> 構建的高效能、模組化、可擴充的桌面自動化框架。
<!--doc-l10n:locale ko-->
<b>.NET 10</b>과 <b>WPF</b>를 기반으로 구축된 고성능, 모듈화, 확장 가능한 데스크톱 자동화 프레임워크입니다.
<!--doc-l10n:end-->
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/$(PackageId)">
    <img src="https://img.shields.io/nuget/v/$(PackageId)?include_prereleases=true&logo=nuget" alt="NuGet Version" />
  </a>
  <a href="https://www.nuget.org/packages/$(PackageId)">
    <img src="https://img.shields.io/nuget/dt/$(PackageId)?logo=nuget&label=Downloads" alt="NuGet Downloads" />
  </a>
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Platform-WPF-orange" alt="Platform" />
  <img src="https://img.shields.io/badge/License-MIT-green" alt="License" />
</p>

<p align="center">
  <a href="$(ProjectUrl)/actions/workflows/publish-nuget-manual.yml">
    <img src="https://img.shields.io/github/actions/workflow/status/ZiYuCai1984/ZYC.Framework/publish-nuget-manual.yml?branch=main&label=build&logo=github" alt="NuGet manual workflow" />
  </a>
  <a href="$(ProjectUrl)/actions/workflows/publish-nuget-nightly.yml">
    <img src="https://img.shields.io/github/actions/workflow/status/ZiYuCai1984/ZYC.Framework/build-nightly.yml?branch=main&label=nightly%20build&logo=github" alt="Build nightly workflow" />
  </a>
</p>

---


<!--doc-meta: section overview -->
## 📖 <!--doc-meta: l10n overview-title --> <!--doc-l10n:begin overview-title-->Overview<!--doc-l10n:locale ja-->概要<!--doc-l10n:locale zh-CN-->项目简介<!--doc-l10n:locale zh-TW-->專案概覽<!--doc-l10n:locale ko-->개요<!--doc-l10n:end-->

<!--doc-meta: l10n overview-p1 -->
<!--doc-l10n:begin overview-p1-->
**ZYC.Framework** is a modern desktop automation solution that combines the expressive UI capabilities of **WPF** with the latest features of **.NET 10**. It is designed to simplify the development of complex automation systems through a modular architecture.
<!--doc-l10n:locale ja-->
**ZYC.Framework** は、**WPF** の表現力と **.NET 10** の最新機能を活かした、モダンなデスクトップ自動化ソリューションです。モジュール指向のアーキテクチャにより、複雑な自動化システムの開発をシンプルにします。
<!--doc-l10n:locale zh-CN-->
**ZYC.Framework** 是一个现代化的桌面自动化解决方案。它结合了 WPF 的强大 UI 表现力和 .NET 10 的最新特性，旨在通过模块化架构简化复杂自动化系统的开发流程。
<!--doc-l10n:locale zh-TW-->
**ZYC.Framework** 是一個現代化的桌面自動化解決方案，結合了 **WPF** 的高表現力 UI 能力與 **.NET 10** 的最新技術特性。其核心目標是透過模組化架構，降低複雜自動化系統的開發與維護成本。
<!--doc-l10n:locale ko-->
**ZYC.Framework**은 **WPF**의 표현력 있는 UI 기능과 **.NET 10**의 최신 기능을 결합한 현대적인 데스크톱 자동화 솔루션입니다. 모듈화된 아키텍처를 통해 복잡한 자동화 시스템의 개발과 유지보수를 단순화하는 것을 목표로 합니다.
<!--doc-l10n:end-->

<!--doc-meta: l10n overview-p2 -->
<!--doc-l10n:begin overview-p2-->
The project deeply integrates **.NET Aspire** for distributed application orchestration, and supports a hybrid approach with **Blazor** and **WebView2**, so you can choose between a Web-based UI and a native desktop experience as needed.
<!--doc-l10n:locale ja-->
また、本プロジェクトは分散アプリケーションのオーケストレーションのために **.NET Aspire** を深く統合しています。さらに **Blazor** と **WebView2** を利用したハイブリッド構成にも対応しており、Web / ネイティブのどちらの技術スタックも柔軟に選択できます。
<!--doc-l10n:locale zh-CN-->
项目深度集成了 **.NET Aspire** 用于分布式应用编排，并支持 **Blazor** 与 **WebView2** 的混合开发模式，让你可以自由选择 Web 或原生技术栈。
<!--doc-l10n:locale zh-TW-->
本專案深度整合 **.NET Aspire** 以實現分散式應用程式的協調與管理，同時支援 **Blazor** 與 **WebView2** 的混合架構，讓你可以依需求在 Web UI 與原生桌面體驗之間自由取捨。
<!--doc-l10n:locale ko-->
본 프로젝트는 분산 애플리케이션 오케스트레이션을 위해 **.NET Aspire**를 깊이 통합하고 있으며, **Blazor** 및 **WebView2** 기반의 하이브리드 접근 방식을 지원하여 Web UI와 네이티브 데스크톱 경험 중 필요에 따라 선택할 수 있습니다.
<!--doc-l10n:end-->

<p align="center">
  <a href="./docs/images/overview.png">
    <img src="./docs/images/overview.png" alt="TalkingClockResource.cs alongside the file browser and Aspire console logs" width="100%" />
  </a><br />
  <!--doc-l10n:begin preview-overview-->Browse files, read C# code, and follow live Aspire logs in one window<!--doc-l10n:locale ja-->ファイル一覧、C# コード、Aspire のリアルタイムログを 1 つのウィンドウで表示<!--doc-l10n:locale zh-CN-->在同一窗口查看源文件、C# 代码和 Aspire 实时日志<!--doc-l10n:locale zh-TW-->在同一視窗瀏覽檔案、檢視 C# 程式碼和 Aspire 即時記錄<!--doc-l10n:locale ko-->한 창에서 파일 목록, C# 코드, Aspire 실시간 로그 보기<!--doc-l10n:end-->
</p>

---


<!--doc-meta: section features -->
## ✨ <!--doc-meta: l10n features-title --> <!--doc-l10n:begin features-title-->Key Features<!--doc-l10n:locale ja-->主な特長<!--doc-l10n:locale zh-CN-->核心特性<!--doc-l10n:locale zh-TW-->主要特性<!--doc-l10n:locale ko-->주요 기능<!--doc-l10n:end-->

- <!--doc-l10n:begin feature-modular-->**Modular Architecture**: Decoupled business logic with dynamic loading and independent development.<!--doc-l10n:locale ja-->**モジュール型アーキテクチャ**：ビジネスロジックを疎結合化し、動的ロードや独立開発を支援します。<!--doc-l10n:locale zh-CN-->**多模块架构**：解耦业务逻辑，支持动态加载与独立开发。<!--doc-l10n:locale zh-TW-->**模組化架構**：業務邏輯高度解耦，支援動態載入與獨立開發。<!--doc-l10n:locale ko-->**모듈화 아키텍처**: 비즈니스 로직을 분리하여 동적 로딩과 독립적인 개발을 지원합니다.<!--doc-l10n:end-->
- <!--doc-l10n:begin feature-ui-->**Modern UI Experience**: Built on WPF with support for **multi-workspace** and **multi-tab** interactions.<!--doc-l10n:locale ja-->**モダン UI**：WPF をベースに、**マルチワークスペース**（Multi-Workspace）および **マルチタブ**（Multi-Tab）をサポートします。<!--doc-l10n:locale zh-CN-->**现代化 UI 支持**：基于 WPF，支持多工作区（Multi-Workspace）与多标签页（Multi-Tab）交互。<!--doc-l10n:locale zh-TW-->**現代化 UI 體驗**：基於 WPF，支援 **多工作區** 與 **多分頁** 操作模式。<!--doc-l10n:locale ko-->**현대적인 UI 경험**: WPF 기반으로 **다중 워크스페이스** 및 **다중 탭** 인터랙션을 지원합니다.<!--doc-l10n:end-->
- <!--doc-l10n:begin feature-hybrid-title-->**Hybrid Development**:<!--doc-l10n:locale ja-->**ハイブリッド開発**：<!--doc-l10n:locale zh-CN-->**混合开发模式**：<!--doc-l10n:locale zh-TW-->**混合式開發**：<!--doc-l10n:locale ko-->**하이브리드 개발**:<!--doc-l10n:end-->
  - <!--doc-l10n:begin feature-webview2-->**WebView2** integration for embedding modern Web applications.<!--doc-l10n:locale ja-->**WebView2** を統合し、モダンな Web アプリをデスクトップに埋め込み可能。<!--doc-l10n:locale zh-CN-->集成 **WebView2**，轻松嵌入现代 Web 应用。<!--doc-l10n:locale zh-TW-->整合 **WebView2**，可嵌入現代 Web 應用程式。<!--doc-l10n:locale ko-->**WebView2**를 통한 최신 Web 애플리케이션 임베딩.<!--doc-l10n:end-->
  - <!--doc-l10n:begin feature-blazor-->**Blazor** integration to reuse Web components seamlessly in desktop scenarios.<!--doc-l10n:locale ja-->**Blazor** を統合し、Web コンポーネントとデスクトップ側ロジックをシームレスに再利用。<!--doc-l10n:locale zh-CN-->集成 **Blazor**，实现 Web 组件与桌面端逻辑的无缝复用。<!--doc-l10n:locale zh-TW-->整合 **Blazor**，在桌面應用中重用 Web 元件。<!--doc-l10n:locale ko-->**Blazor**를 활용한 데스크톱 환경에서의 Web 컴포넌트 재사용.<!--doc-l10n:end-->
- <!--doc-l10n:begin feature-cloud-->**Cloud-Native Ready**: Built-in **.NET Aspire** support to simplify service discovery, governance, and deployment.<!--doc-l10n:locale ja-->**クラウドネイティブ対応**：**.NET Aspire** を内蔵し、サービス発見・ガバナンス・デプロイを簡素化します。<!--doc-l10n:locale zh-CN-->**云原生就绪**：内置对 **.NET Aspire** 的支持，简化服务发现、治理与部署。<!--doc-l10n:locale zh-TW-->**雲原生就緒**：內建 **.NET Aspire** 支援，簡化服務探索、治理與部署流程。<!--doc-l10n:locale ko-->**클라우드 네이티브 대응**: **.NET Aspire** 내장 지원으로 서비스 탐색, 거버넌스 및 배포를 단순화합니다.<!--doc-l10n:end-->
- <!--doc-l10n:begin feature-codex-->**OpenAI Codex** lets you organize threads by project, approve commands, and review file diffs in native WPF tabs.<!--doc-l10n:locale ja-->**OpenAI Codex** のスレッドをプロジェクト別に管理し、WPF のネイティブタブでコマンド実行の承認やファイル差分の確認ができます。<!--doc-l10n:locale zh-CN-->**OpenAI Codex** 支持在原生 WPF 标签页中按项目管理会话、审批命令执行和审阅文件差异。<!--doc-l10n:locale zh-TW-->**OpenAI Codex** 支援在原生 WPF 分頁中依專案管理對話、核准命令執行並檢閱檔案差異。<!--doc-l10n:locale ko-->**OpenAI Codex 통합**으로 프로젝트별 대화 관리, 명령 실행 승인, 파일 변경 내용 검토를 WPF 네이티브 탭에서 할 수 있습니다.<!--doc-l10n:end-->
- <!--doc-l10n:begin feature-batteries-title-->**Batteries Included (Enterprise-Oriented)**:<!--doc-l10n:locale ja-->**エンタープライズ向け内蔵機能**：<!--doc-l10n:locale zh-CN-->**企业级内置支持**：<!--doc-l10n:locale zh-TW-->**內建企業級能力（Batteries Included）**：<!--doc-l10n:locale ko-->**엔터프라이즈 지향 기능 내장 (Batteries Included)**:<!--doc-l10n:end-->
  - <!--doc-l10n:begin feature-task-->**Task Management**: Task scheduling and lifecycle management.<!--doc-l10n:locale ja-->**タスク管理**：タスクのスケジューリングとライフサイクル管理。<!--doc-l10n:locale zh-CN-->**任务管理**：任务调度与生命周期管理。<!--doc-l10n:locale zh-TW-->**任務管理**：任務排程與完整的生命週期管理。<!--doc-l10n:locale ko-->**작업 관리**: 작업 스케줄링 및 전체 라이프사이클 관리.<!--doc-l10n:end-->
  - <!--doc-l10n:begin feature-exception-->**Exception Handling**: Robust global error capture and diagnostics.<!--doc-l10n:locale ja-->**例外処理**：グローバル例外の捕捉と診断のための仕組み。<!--doc-l10n:locale zh-CN-->**异常处理**：全局错误捕获与日志追溯机制。<!--doc-l10n:locale zh-TW-->**例外處理**：健全的全域錯誤捕捉與診斷機制。<!--doc-l10n:locale ko-->**예외 처리**: 강력한 전역 오류 수집 및 진단 메커니즘.<!--doc-l10n:end-->
  - <!--doc-l10n:begin feature-localization-->**Localization**: Built-in multi-language support for global-ready apps.<!--doc-l10n:locale ja-->**ローカライズ**：多言語対応のためのフレームワークを内蔵。<!--doc-l10n:locale zh-CN-->**本地化框架**：内置多语言支持方案，适应全球化场景。<!--doc-l10n:locale zh-TW-->**在地化支援**：內建多語系架構，支援全球化應用需求。<!--doc-l10n:locale ko-->**다국어 지원**: 글로벌 애플리케이션을 위한 내장 로컬라이제이션 기능.<!--doc-l10n:end-->

---


<!--doc-meta: section codex -->
## 🤖 OpenAI Codex
<!--doc-l10n:begin codex-overview-->
This optional integration uses the local Codex CLI. Choose your project folder in **Codex → Home**, paste a log entry from Aspire, and ask Codex to link to the line that wrote it. Follow the link and place the source code beside the conversation in another workspace.

[Codex integration guide](docs/codex.md)
<!--doc-l10n:locale ja-->
このオプション機能はローカルの Codex CLI を使用します。**Codex → Home** でプロジェクトのフォルダーを選びます。Aspire のログを 1 行貼り付けて、出力元のコードへのリンクを Codex に依頼してみてください。回答のリンクからソースを開き、隣り合うワークスペースで会話と見比べられます。

[Codex 連携ガイド](docs/codex.ja.md)
<!--doc-l10n:locale zh-CN-->
Codex 是可选模块，依赖本机的 Codex CLI。比如排查 Aspire 日志时，在 **Codex → Home** 选择项目目录，贴出一条日志，让 Codex 找到写入这条日志的代码。点击回复中的文件链接打开源码，就可以把代码和回答放在相邻的工作区里对照查看。

[查看 Codex 集成指南](docs/codex.zh-CN.md)
<!--doc-l10n:locale zh-TW-->
Codex 是選用模組，需要本機的 Codex CLI。從 **Codex → Home** 選取專案目錄。例如，追查 Aspire 記錄的來源時，可以貼上一筆記錄，請 Codex 找出寫入這筆記錄的程式碼並附上連結。點選回覆中的連結即可開啟原始碼，在相鄰的工作區中對照程式碼與回覆。

[查看 Codex 整合指南](docs/codex.zh-TW.md)
<!--doc-l10n:locale ko-->
이 선택 기능은 로컬 Codex CLI를 사용합니다. **Codex → Home**에서 프로젝트 폴더를 선택합니다. Aspire 로그 한 줄을 붙여 넣고 해당 로그를 출력하는 코드의 링크를 요청해 보세요. 답변의 링크를 열면 인접한 작업 영역에서 소스 코드와 대화를 나란히 비교할 수 있습니다.

[Codex 통합 가이드](docs/codex.ko.md)
<!--doc-l10n:end-->

---




<!--doc-meta: section tech-stack -->
## 🛠️ <!--doc-meta: l10n stack-title --> <!--doc-l10n:begin stack-title-->Tech Stack<!--doc-l10n:locale ja-->技術スタック<!--doc-l10n:locale zh-CN-->技术栈<!--doc-l10n:locale zh-TW-->技術棧<!--doc-l10n:locale ko-->기술 스택<!--doc-l10n:end-->

- **Runtime**: .NET 10 SDK
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Hybrid UI**: WebView2 + Blazor
- **Orchestration**: .NET Aspire
- **Architecture**: Modular Monolith / Plugin-based

---


<!--doc-meta: section quick-start -->
## 🚀 <!--doc-meta: l10n quickstart-title --> <!--doc-l10n:begin quickstart-title-->Quick Start<!--doc-l10n:locale ja-->クイックスタート<!--doc-l10n:locale zh-CN-->快速开始<!--doc-l10n:locale zh-TW-->快速開始<!--doc-l10n:locale ko-->빠른 시작<!--doc-l10n:end-->

<!--doc-meta: l10n quickstart-lead -->
<!--doc-l10n:begin quickstart-lead-->Please refer to the detailed guide:<!--doc-l10n:locale ja-->詳細な手順はこちら：<!--doc-l10n:locale zh-CN-->请参阅我们准备好的详细指南：<!--doc-l10n:locale zh-TW-->請參閱完整指南：<!--doc-l10n:locale ko-->자세한 내용은 다음 가이드를 참고하세요:<!--doc-l10n:end-->

<!--doc-l10n:begin quickstart-link-line-->
👉 **[Quick Start (quick-start.md)](docs/quick-start.md)**
<!--doc-l10n:locale ja-->
👉 **[クイックスタート (quick-start.ja.md)](docs/quick-start.ja.md)**
<!--doc-l10n:locale zh-CN-->
👉 **[快速开始指南 (quick-start.zh-CN.md)](docs/quick-start.zh-CN.md)**
<!--doc-l10n:locale zh-TW-->
👉 **[快速開始指南 (quick-start.zh-TW.md)](docs/quick-start.zh-TW.md)**
<!--doc-l10n:locale ko-->
👉 **[빠른 시작 가이드 (quick-start.ko.md)](docs/quick-start.ko.md)**
<!--doc-l10n:end-->

👉 **[<!--doc-l10n:begin quickstart-demo-installer-link-->Download Demo Installer<!--doc-l10n:locale ja-->デモ インストーラーをダウンロード<!--doc-l10n:locale zh-CN-->下载 Demo 安装包<!--doc-l10n:locale zh-TW-->下載 Demo 安裝程式<!--doc-l10n:locale ko-->데모 설치 프로그램 다운로드<!--doc-l10n:end-->](https://github.com/ZiYuCai1984/ZYC.Framework/releases/download/v$(Version)/ZYC.Framework.Setup.$(Version).exe)**

### <!--doc-l10n:begin create-project-title-->Create a Project<!--doc-l10n:locale ja-->プロジェクト作成<!--doc-l10n:locale zh-CN-->创建项目<!--doc-l10n:locale zh-TW-->建立專案<!--doc-l10n:locale ko-->프로젝트 생성<!--doc-l10n:end-->

<!--doc-meta: l10n cli-create-lead -->
<!--doc-l10n:begin cli-create-lead-->The recommended way to start is the global dotnet tool. Install or update the CLI, then create a host project with `zyc new`:<!--doc-l10n:locale ja-->推奨される開始方法はグローバル dotnet tool です。CLI をインストールまたは更新し、`zyc new` でホスト プロジェクトを作成します：<!--doc-l10n:locale zh-CN-->推荐的开始方式是全局 dotnet tool。先安装或更新 CLI，然后通过 `zyc new` 创建 Host 项目：<!--doc-l10n:locale zh-TW-->推薦的開始方式是全域 dotnet tool。先安裝或更新 CLI，然後透過 `zyc new` 建立 Host 專案：<!--doc-l10n:locale ko-->권장 시작 방식은 전역 dotnet tool입니다. CLI를 설치하거나 업데이트한 뒤 `zyc new`로 호스트 프로젝트를 만듭니다:<!--doc-l10n:end-->

```bash
dotnet tool install --global ZYC.Framework.CLI --version $(Version)
dotnet tool update --global ZYC.Framework.CLI --version $(Version)
zyc new MyCompany.Tools --template minimal
```

<!--doc-meta: l10n manual-package-lead -->
<!--doc-l10n:begin manual-package-lead-->For manual integration, the core package can still be added directly with NuGet:<!--doc-l10n:locale ja-->手動で統合する場合は、コア パッケージを NuGet から直接追加することもできます：<!--doc-l10n:locale zh-CN-->如果需要手动集成，仍然可以通过 NuGet 直接添加核心包：<!--doc-l10n:locale zh-TW-->如果需要手動整合，仍然可以透過 NuGet 直接加入核心套件：<!--doc-l10n:locale ko-->수동으로 통합해야 하는 경우 코어 패키지를 NuGet으로 직접 추가할 수 있습니다:<!--doc-l10n:end-->

```bash
dotnet add package $(PackageId) --version $(Version)
```

---

<!--doc-meta: section documentation -->
<!--doc-l10n:begin documentation-->
## Documentation

| Guide | Purpose |
| --- | --- |
| [Quick Start](docs/quick-start.md) | Create a project and understand the manual fallback setup. |
| [Architecture](docs/architecture.md) | Understand startup, module loading, configuration, navigation, and runtime services. |
| [Navigation and Workspace](docs/navigation-workspace.md) | Work with URI navigation, tabs, workspaces, and restore timing. |
| [Extension Points](docs/extension-points.md) | Find the public places where modules can extend the host. |
| [Built-in Modules](docs/built-in-modules.md) | Review the built-in modules and their main responsibilities. |
| [OpenAI Codex](docs/codex.md) | Start a thread, review changes, and open Codex from another module. |
| [Module Development](docs/module-development.md) | Build a runtime module with contracts, `ModuleBase`, menus, and tabs. |
| [Project Templates](docs/project-templates.md) | Choose and understand the `minimal` and `modular` CLI templates. |
| [Troubleshooting](docs/troubleshooting.md) | Diagnose CLI, module loading, routing, NuGet module, Aspire, and terminal issues. |

<!--doc-l10n:locale ja-->
## ドキュメント

| ガイド | 目的 |
| --- | --- |
| [クイックスタート](docs/quick-start.ja.md) | プロジェクト作成と手動セットアップの代替手順を確認します。 |
| [アーキテクチャ](docs/architecture.ja.md) | 起動、モジュール ロード、構成、ナビゲーション、ランタイム サービスを理解します。 |
| [ナビゲーションとワークスペース](docs/navigation-workspace.ja.md) | URI ナビゲーション、タブ、ワークスペース、復元タイミングを扱います。 |
| [拡張ポイント](docs/extension-points.ja.md) | モジュールがホストを拡張できる公開ポイントを確認します。 |
| [組み込みモジュール](docs/built-in-modules.ja.md) | 組み込みモジュールと主な責務を確認します。 |
| [OpenAI Codex](docs/codex.ja.md) | スレッドを開始し、変更内容を確認する方法と、他のモジュールから Codex を開く方法を紹介します。 |
| [モジュール開発](docs/module-development.ja.md) | 契約、`ModuleBase`、メニュー、タブを持つ runtime module を作成します。 |
| [プロジェクト テンプレート](docs/project-templates.ja.md) | `minimal` と `modular` の CLI テンプレートを選択・理解します。 |
| [トラブルシューティング](docs/troubleshooting.ja.md) | CLI、モジュール ロード、ルーティング、NuGet モジュール、Aspire、ターミナルの問題を診断します。 |

<!--doc-l10n:locale zh-CN-->
## 文档

| 指南 | 用途 |
| --- | --- |
| [快速开始](docs/quick-start.zh-CN.md) | 创建项目，并了解手动创建的备用流程。 |
| [架构](docs/architecture.zh-CN.md) | 理解启动、模块加载、配置、导航和运行时服务。 |
| [导航与 Workspace](docs/navigation-workspace.zh-CN.md) | 处理 URI 导航、Tab、Workspace 和恢复时机。 |
| [扩展点](docs/extension-points.zh-CN.md) | 查看模块可以扩展 Host 的公开位置。 |
| [内置模块](docs/built-in-modules.zh-CN.md) | 查看内置模块及其主要职责。 |
| [OpenAI Codex](docs/codex.zh-CN.md) | 学习如何发起会话、审阅变更，并从其他模块打开 Codex。 |
| [模块开发](docs/module-development.zh-CN.md) | 构建包含契约、`ModuleBase`、菜单和 Tab 的运行时模块。 |
| [项目模板](docs/project-templates.zh-CN.md) | 选择并理解 `minimal` 与 `modular` CLI 模板。 |
| [故障排查](docs/troubleshooting.zh-CN.md) | 诊断 CLI、模块加载、路由、NuGet 模块、Aspire 和终端问题。 |

<!--doc-l10n:locale zh-TW-->
## 說明文件

| 指南 | 用途 |
| --- | --- |
| [快速開始](docs/quick-start.zh-TW.md) | 建立專案，並了解手動建立的備用流程。 |
| [架構](docs/architecture.zh-TW.md) | 理解啟動、模組載入、設定、導航和執行時服務。 |
| [導航與 Workspace](docs/navigation-workspace.zh-TW.md) | 處理 URI 導航、Tab、Workspace 和還原時機。 |
| [擴充點](docs/extension-points.zh-TW.md) | 查看模組可以擴充 Host 的公開位置。 |
| [內建模組](docs/built-in-modules.zh-TW.md) | 查看內建模組及其主要職責。 |
| [OpenAI Codex](docs/codex.zh-TW.md) | 了解如何開始對話、檢閱變更，並從其他模組開啟 Codex。 |
| [模組開發](docs/module-development.zh-TW.md) | 建構包含契約、`ModuleBase`、選單和 Tab 的執行時模組。 |
| [專案模板](docs/project-templates.zh-TW.md) | 選擇並理解 `minimal` 與 `modular` CLI 模板。 |
| [故障排查](docs/troubleshooting.zh-TW.md) | 診斷 CLI、模組載入、路由、NuGet 模組、Aspire 和終端問題。 |

<!--doc-l10n:locale ko-->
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

<!--doc-l10n:end-->

---

<!--doc-meta: section features -->

<!--doc-l10n:begin features-->

## Features

### Core Framework

| Feature                | Description                                                                               |
| ---------------------- | ----------------------------------------------------------------------------------------- |
| Modular Architecture   | Organize features as modules with support for dynamic loading and extension.              |
| Multi-Workspace Layout | Split, merge, reorder, and change workspace layout directions.                            |
| Multi-Tab Navigation   | URI-based tab navigation with switching, restoration, and cross-workspace movement.       |
| Extensible Menu System | Extension points for main menu, hamburger menu, title bar, status bar, and taskbar menus. |
| Notification System    | Built-in Toast and Banner notifications for status and error feedback.                    |
| Interaction Utilities  | Desktop interaction helpers such as BusyWindow, overlays, and drag-and-drop.              |
| Hybrid UI Support      | Embed web content using `WebView2` and build hybrid UI with `Blazor`.                     |
| Configuration & State  | Local persistence for configuration, application state, and task history.                 |
| Single Instance        | Supports single-instance application startup control.                                     |
| MCP Exposure           | Automatically expose public framework and module capabilities as MCP tools.               |

### Built-in Modules

Built-in modules include text preview/editing and binary editing with `HexEditor`, alongside file browsing, web content, and terminal tools. Open binary files through **File → Open → Binary File**. See [Built-in Modules](docs/built-in-modules.md) for the complete module list, usage, and limitations.

### Development & Delivery

| Feature                  | Description                                                   |
| ------------------------ | ------------------------------------------------------------- |
| CLI Tools                | Standalone CLI entry with module command extension support.   |
| Module Scaffolding       | Generate new modules and abstraction projects from templates. |
| Documentation Generation | Generate README and documentation templates.                  |
| NuGet Packaging          | Build NuGet packages for framework and modules.               |
| Installer Build          | Build desktop installers for distribution.                    |

<!--doc-l10n:locale ja-->

## 主な機能

### コアフレームワーク

| 機能           | 説明                                     |
| ------------ | -------------------------------------- |
| モジュールアーキテクチャ | 機能をモジュール単位で構成し、動的ロードと拡張をサポート。          |
| マルチワークスペース   | ワークスペースの分割・結合・並び替え・方向変更に対応。            |
| マルチタブナビゲーション | URI ベースのタブナビゲーション、復元、ワークスペース間移動。       |
| 拡張可能メニュー     | メインメニュー、ハンバーガーメニュー、タイトルバーなどの拡張ポイント。    |
| 通知システム       | Toast / Banner による通知表示。                |
| UI インタラクション  | BusyWindow、Overlay、ドラッグ＆ドロップ処理などを提供。   |
| ハイブリッド UI    | `WebView2` と `Blazor` によるハイブリッド UI 構築。 |
| 設定・状態管理      | 設定や状態、タスク履歴のローカル保存。                    |
| シングルインスタンス   | アプリケーションの単一インスタンス起動制御。                 |
| MCP 公開       | フレームワーク機能を MCP ツールとして公開可能。             |

### 組み込みモジュール

テキストのプレビュー/編集、`HexEditor` によるバイナリ編集、ファイル参照、Web コンテンツ、ターミナルなどのモジュールを内蔵しています。バイナリ ファイルは **File → Open → Binary File** から開きます。モジュール一覧、使い方、制限事項は [組み込みモジュール](docs/built-in-modules.ja.md) を参照してください。

### 開発・配布

| 機能          | 説明                 |
| ----------- | ------------------ |
| CLI ツール     | コマンドラインインターフェース。   |
| モジュールテンプレート | 新規モジュール生成テンプレート。   |
| ドキュメント生成    | README / ドキュメント生成。 |
| NuGet パッケージ | NuGet パッケージ作成。     |
| インストーラ      | デスクトップインストーラ生成。    |


<!--doc-l10n:locale zh-CN-->


## 功能

### 核心框架

| 功能       | 说明                                              |
| -------- | ----------------------------------------------- |
| 模块化架构    | 支持按模块组织功能，并支持动态加载与扩展。                           |
| 多工作区布局   | 支持工作区分割、合并、方向切换和位置交换。                           |
| 多标签页导航   | 支持基于 URI 的标签页导航、恢复和跨工作区移动。                      |
| 可扩展菜单系统  | 提供主菜单、Hamburger 菜单、窗口标题栏、状态栏等扩展点。               |
| 通知系统     | 内置 Toast、Banner 等通知能力，用于状态和错误提示。                |
| 交互辅助能力   | 提供 BusyWindow、Overlay、拖放处理等桌面交互基础设施。            |
| 混合界面支持   | 支持通过 `WebView2` 嵌入 Web 内容，并可结合 `Blazor` 构建混合应用。 |
| 配置与状态持久化 | 支持配置、应用状态和任务记录的本地持久化。                           |
| 单实例运行    | 支持应用单实例启动控制。                                    |
| MCP 暴露机制 | 可将框架和模块中的公开能力自动暴露为 MCP 工具。                      |

### 内置模块

内置模块提供文本预览与编辑、`HexEditor` 二进制编辑、文件浏览、Web 内容和终端工具。通过 **File → Open → Binary File** 打开二进制文件。完整模块清单、用法和限制请查看 [内置模块](docs/built-in-modules.zh-CN.md)。

### 开发与交付

| 功能       | 说明                   |
| -------- | -------------------- |
| CLI 工具   | 提供命令行入口，支持模块级命令扩展。   |
| 模块脚手架    | 支持通过模板快速生成新模块及其抽象项目。 |
| 文档生成     | 支持生成 README 和文档模板内容。 |
| NuGet 打包 | 支持框架和模块的 NuGet 打包流程。 |
| 安装包构建    | 支持生成桌面安装包，方便分发与部署。   |


<!--doc-l10n:locale zh-TW-->



## 功能

### 核心框架

| 功能     | 說明                            |
| ------ | ----------------------------- |
| 模組化架構  | 支援模組化功能組織與動態載入。               |
| 多工作區佈局 | 支援工作區分割、合併與重新排列。              |
| 多分頁導航  | 基於 URI 的分頁導航與恢復。              |
| 可擴展選單  | 主選單、Hamburger 選單等擴展點。         |
| 通知系統   | 內建 Toast 與 Banner 通知。         |
| 互動輔助   | BusyWindow、Overlay、拖放處理。      |
| 混合 UI  | `WebView2` + `Blazor` 混合桌面應用。 |
| 設定與狀態  | 本地持久化設定與應用狀態。                 |
| 單例執行   | 支援單實例應用啟動。                    |
| MCP 暴露 | 可將功能暴露為 MCP 工具。               |

### 內建模組

內建模組提供文字預覽與編輯、`HexEditor` 二進位編輯、檔案瀏覽、Web 內容及終端工具。透過 **File → Open → Binary File** 開啟二進位檔案。完整模組清單、用法與限制請查看 [內建模組](docs/built-in-modules.zh-TW.md)。

### 開發與交付

| 功能       | 說明                |
| -------- | ----------------- |
| CLI 工具   | 命令列入口。            |
| 模組模板     | 快速建立新模組。          |
| 文件生成     | README / Docs 生成。 |
| NuGet 打包 | NuGet 套件生成。       |
| 安裝包      | 桌面安裝程式建構。         |


<!--doc-l10n:locale ko-->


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


<!--doc-l10n:end-->


---


<!--doc-meta: section preview -->
## 📸 <!--doc-meta: l10n preview-title --> <!--doc-l10n:begin preview-title-->UI Preview<!--doc-l10n:locale ja-->UI プレビュー<!--doc-l10n:locale zh-CN-->界面预览<!--doc-l10n:locale zh-TW-->UI 預覽<!--doc-l10n:locale ko-->UI 미리보기<!--doc-l10n:end-->

<table align="center">
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/move-tab.gif">
        <img src="./docs/images/move-tab.gif" alt="Moving the Hex Editor tab next to a PNG preview in another workspace" width="400" />
      </a><br />
      <!--doc-l10n:begin preview-move-tab-->Move a tab to compare a PNG with its header<!--doc-l10n:locale ja-->別のワークスペースにタブを移して PNG 画像とヘッダーを比較<!--doc-l10n:locale zh-CN-->跨工作区移动标签，对照 PNG 文件头和原图<!--doc-l10n:locale zh-TW-->跨工作區移動分頁，比對 PNG 檔頭與原圖<!--doc-l10n:locale ko-->다른 작업 영역으로 탭을 옮겨 PNG 원본과 헤더 비교<!--doc-l10n:end-->
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/blazor-host.png">
        <img src="./docs/images/blazor-host.png" alt="BlazorDemoView.xaml.cs alongside the embedded login page" width="400" />
      </a><br />
      <!--doc-l10n:begin preview-blazor-->Host a Blazor page in a WPF tab<!--doc-l10n:locale ja-->WPF のタブに Blazor ページを埋め込む<!--doc-l10n:locale zh-CN-->在 WPF 中托管 Blazor 页面<!--doc-l10n:locale zh-TW-->在 WPF 分頁中嵌入 Blazor 頁面<!--doc-l10n:locale ko-->WPF 탭에 Blazor 페이지 삽입<!--doc-l10n:end-->
    </td>
  </tr>
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/modules.png">
        <img src="./docs/images/modules.png" alt="Local Modules showing the Aspire dependencies of Mock and Translator" width="400" />
      </a><br />
      <!--doc-l10n:begin preview-modules-->See which modules depend on Aspire<!--doc-l10n:locale ja-->Aspire に依存するモジュールを確認<!--doc-l10n:locale zh-CN-->查看哪些模块依赖 Aspire<!--doc-l10n:locale zh-TW-->查看哪些模組相依於 Aspire<!--doc-l10n:locale ko-->Aspire에 의존하는 모듈 확인<!--doc-l10n:end-->
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/aspire-dashboard.gif">
        <img src="./docs/images/aspire-dashboard.gif" alt="Opening the TalkingClock console logs in the Aspire dashboard" width="400" />
      </a><br />
      <!--doc-l10n:begin preview-aspire-->Open live logs from the Aspire resource list<!--doc-l10n:locale ja-->Aspire のリソース一覧からリアルタイムログを開く<!--doc-l10n:locale zh-CN-->从 Aspire 资源列表打开实时日志<!--doc-l10n:locale zh-TW-->從 Aspire 資源清單開啟即時記錄<!--doc-l10n:locale ko-->Aspire 리소스 목록에서 실시간 로그 열기<!--doc-l10n:end-->
    </td>
  </tr>
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/taskmanager.gif">
        <img src="./docs/images/taskmanager.gif" alt="One counting task pauses and resumes while others keep running" width="400" />
      </a><br />
      <!--doc-l10n:begin preview-taskmanager-->Pause and resume a task in Task Manager<!--doc-l10n:locale ja-->タスクマネージャーでタスクを一時停止して再開<!--doc-l10n:locale zh-CN-->暂停并恢复队列中的任务<!--doc-l10n:locale zh-TW-->在工作管理員中暫停和繼續執行工作<!--doc-l10n:locale ko-->작업 관리자에서 작업 일시 중지 및 재개<!--doc-l10n:end-->
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/mcp-inspector.png">
        <img src="./docs/images/mcp-inspector.png" alt="MCP Inspector showing the language resources returned by LanguageManager" width="400" />
      </a><br />
      <!--doc-l10n:begin preview-mcp-inspector-->Query language resources in MCP Inspector<!--doc-l10n:locale ja-->MCP Inspector で言語リソースを取得<!--doc-l10n:locale zh-CN-->用 MCP Inspector 查询语言资源<!--doc-l10n:locale zh-TW-->使用 MCP Inspector 查詢語言資源<!--doc-l10n:locale ko-->MCP Inspector에서 언어 리소스 조회<!--doc-l10n:end-->
    </td>
  </tr>
</table>

---


<!--doc-meta: section license -->
## 📄 <!--doc-meta: l10n license-title --> <!--doc-l10n:begin license-title-->License<!--doc-l10n:locale ja-->ライセンス<!--doc-l10n:locale zh-CN-->开源协议<!--doc-l10n:locale zh-TW-->授權條款<!--doc-l10n:locale ko-->라이선스<!--doc-l10n:end-->

<!--doc-meta: l10n license-body -->
<!--doc-l10n:begin license-body-->This project is open-sourced under the [MIT License](LICENSE).<!--doc-l10n:locale ja-->本プロジェクトは [MIT License](LICENSE) のもとで公開されています。<!--doc-l10n:locale zh-CN-->本项目基于 [MIT License](LICENSE) 开源。<!--doc-l10n:locale zh-TW-->本專案以 [MIT License](LICENSE) 授權並開源。<!--doc-l10n:locale ko-->본 프로젝트는 [MIT License](LICENSE) 하에 오픈소스로 제공됩니다.<!--doc-l10n:end-->

---


<!--doc-meta: section acknowledgements -->
## 💖 <!--doc-meta: l10n thanks-title --> <!--doc-l10n:begin thanks-title-->Acknowledgements<!--doc-l10n:locale ja-->謝辞<!--doc-l10n:locale zh-CN-->鸣谢<!--doc-l10n:locale zh-TW-->致謝<!--doc-l10n:locale ko-->감사의 말<!--doc-l10n:end-->

<!--doc-meta: l10n thanks-lead -->
<!--doc-l10n:begin thanks-lead-->This project uses (and/or references parts of implementations from) the following open-source projects:<!--doc-l10n:locale ja-->本プロジェクトは以下の OSS を利用し、また一部実装を参考にしています：<!--doc-l10n:locale zh-CN-->本项目使用了以下开源库/参考了其部分实现：<!--doc-l10n:locale zh-TW-->本專案使用（或參考了部分實作）以下開源專案：<!--doc-l10n:locale ko-->본 프로젝트는 다음 오픈소스 프로젝트를 사용하거나(또는 일부 구현을 참고하였습니다):<!--doc-l10n:end-->

* [MahApps.Metro](https://github.com/MahApps/MahApps.Metro): <!--doc-l10n:begin thanks-mahapps-->UI framework.<!--doc-l10n:locale ja-->UI フレームワーク。<!--doc-l10n:locale zh-CN-->UI 框架支持。<!--doc-l10n:locale zh-TW-->UI 框架。<!--doc-l10n:locale ko-->UI 프레임워크.<!--doc-l10n:end-->
* [MdXaml](https://github.com/whistyun/MdXaml): <!--doc-l10n:begin thanks-mdxaml-->Markdown rendering.<!--doc-l10n:locale ja-->Markdown 表示。<!--doc-l10n:locale zh-CN-->文档预览支持。<!--doc-l10n:locale zh-TW-->Markdown 呈現。<!--doc-l10n:locale ko-->Markdown 렌더링.<!--doc-l10n:end-->
* [titanium-web-proxy](https://github.com/justcoding121/titanium-web-proxy): <!--doc-l10n:begin thanks-proxy-->Proxy core.<!--doc-l10n:locale ja-->プロキシのコア。<!--doc-l10n:locale zh-CN-->网络代理核心。<!--doc-l10n:locale zh-TW-->代理核心。<!--doc-l10n:locale ko-->프록시 코어.<!--doc-l10n:end-->
* [EasyWindowsTerminalControl](https://github.com/mitchcapper/EasyWindowsTerminalControl): <!--doc-l10n:begin thanks-terminal-->Terminal integration.<!--doc-l10n:locale ja-->ターミナル統合。<!--doc-l10n:locale zh-CN-->终端集成方案。<!--doc-l10n:locale zh-TW-->終端機整合。<!--doc-l10n:locale ko-->터미널 통합.<!--doc-l10n:end-->
* [WPFHexaEditor](https://github.com/abbaye/WpfHexEditorIDE): <!--doc-l10n:begin thanks-hexeditor-->Hex editor control.<!--doc-l10n:locale ja-->16 進エディター コントロール。<!--doc-l10n:locale zh-CN-->十六进制编辑器控件。<!--doc-l10n:locale zh-TW-->十六進位編輯器控制項。<!--doc-l10n:locale ko-->16진수 편집기 컨트롤.<!--doc-l10n:end-->
* [ZYC.Codex.Protocol](https://github.com/ZiYuCai1984/ZYC.Codex.Protocol): <!--doc-l10n:begin thanks-codex-protocol-->C# types for the Codex app-server protocol.<!--doc-l10n:locale ja-->Codex app-server プロトコルの C# 型定義。<!--doc-l10n:locale zh-CN-->Codex app-server 协议的 C# 类型定义。<!--doc-l10n:locale zh-TW-->Codex app-server 通訊協定的 C# 型別定義。<!--doc-l10n:locale ko-->Codex app-server 프로토콜의 C# 형식 정의.<!--doc-l10n:end-->

> <!--doc-l10n:begin thanks-note-1-->Licenses and copyrights belong to their respective authors.<!--doc-l10n:locale ja-->ライセンスおよび著作権は各プロジェクトの作者に帰属します。<!--doc-l10n:locale zh-CN-->以上项目的许可证归其原作者所有；<!--doc-l10n:locale zh-TW-->授權與著作權歸各專案原作者所有。<!--doc-l10n:locale ko-->라이선스 및 저작권은 각 프로젝트의 원저작자에게 귀속됩니다.<!--doc-l10n:end-->
> <!--doc-l10n:begin thanks-note-2-->This repository uses or references them in compliance with each project's license terms.<!--doc-l10n:locale ja-->本リポジトリは各ライセンス条項に従って利用・参照しています。<!--doc-l10n:locale zh-CN-->本仓库在遵循对应许可证条款的前提下使用/参考其实现。<!--doc-l10n:locale zh-TW-->本倉庫對其使用與引用皆遵循各自的授權條款。<!--doc-l10n:locale ko-->본 저장소는 각 프로젝트의 라이선스 조건을 준수하여 사용 및 참조합니다.<!--doc-l10n:end-->

---


<!--doc-meta: section contributing -->
## 🤝 <!--doc-meta: l10n contributing-title --> <!--doc-l10n:begin contributing-title-->Contributing<!--doc-l10n:locale ja-->コントリビューション<!--doc-l10n:locale zh-CN-->贡献<!--doc-l10n:locale zh-TW-->參與貢獻<!--doc-l10n:locale ko-->기여하기<!--doc-l10n:end-->

<!--doc-meta: l10n contributing-body -->
<!--doc-l10n:begin contributing-body-->Issues and pull requests are welcome. If you have suggestions or found a bug, please open an issue or submit a PR.<!--doc-l10n:locale ja-->Issue / Pull Request は歓迎です。改善提案やバグ報告があれば、お気軽に Issue を立ててください。<!--doc-l10n:locale zh-CN-->如果你有任何建议或发现了 Bug，欢迎提交 Issue 或 Pull Request。<!--doc-l10n:locale zh-TW-->歡迎提交 Issue 與 Pull Request。如果你有任何建議或發現問題，請隨時提出。<!--doc-l10n:locale ko-->Issue 및 Pull Request를 환영합니다. 제안 사항이나 버그를 발견하셨다면 언제든지 Issue를 열거나 PR을 제출해 주세요.<!--doc-l10n:end-->
