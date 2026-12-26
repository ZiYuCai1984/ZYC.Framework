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


一個基於 <b>.NET 10</b> 與 <b>WPF</b> 構建的高效能、模組化、可擴充的桌面自動化框架。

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



## 📖  專案概覽



**ZYC.Framework** 是一個現代化的桌面自動化解決方案，結合了 **WPF** 的高表現力 UI 能力與 **.NET 10** 的最新技術特性。其核心目標是透過模組化架構，降低複雜自動化系統的開發與維護成本。




本專案深度整合 **.NET Aspire** 以實現分散式應用程式的協調與管理，同時支援 **Blazor** 與 **WebView2** 的混合架構，讓你可以依需求在 Web UI 與原生桌面體驗之間自由取捨。


<p align="center">
  <a href="./docs/images/overview.png">
    <img src="./docs/images/overview.png" alt="TalkingClockResource.cs alongside the file browser and Aspire console logs" width="100%" />
  </a><br />
  在同一視窗瀏覽檔案、檢視 C# 程式碼和 Aspire 即時記錄
</p>

---



## ✨  主要特性

- **模組化架構**：業務邏輯高度解耦，支援動態載入與獨立開發。
- **現代化 UI 體驗**：基於 WPF，支援 **多工作區** 與 **多分頁** 操作模式。
- **混合式開發**：
  - 整合 **WebView2**，可嵌入現代 Web 應用程式。
  - 整合 **Blazor**，在桌面應用中重用 Web 元件。
- **雲原生就緒**：內建 **.NET Aspire** 支援，簡化服務探索、治理與部署流程。
- **OpenAI Codex** 支援在原生 WPF 分頁中依專案管理對話、核准命令執行並檢閱檔案差異。
- **內建企業級能力（Batteries Included）**：
  - **任務管理**：任務排程與完整的生命週期管理。
  - **例外處理**：健全的全域錯誤捕捉與診斷機制。
  - **在地化支援**：內建多語系架構，支援全球化應用需求。

---



## 🤖 OpenAI Codex

Codex 是選用模組，需要本機的 Codex CLI。從 **Codex → Home** 選取專案目錄。例如，追查 Aspire 記錄的來源時，可以貼上一筆記錄，請 Codex 找出寫入這筆記錄的程式碼並附上連結。點選回覆中的連結即可開啟原始碼，在相鄰的工作區中對照程式碼與回覆。

[查看 Codex 整合指南](docs/codex.zh-TW.md)


---





## 🛠️  技術棧

- **Runtime**: .NET 10 SDK
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Hybrid UI**: WebView2 + Blazor
- **Orchestration**: .NET Aspire
- **Architecture**: Modular Monolith / Plugin-based

---



## 🚀  快速開始


請參閱完整指南：


👉 **[快速開始指南 (quick-start.zh-TW.md)](docs/quick-start.zh-TW.md)**


👉 **[下載 Demo 安裝程式](https://github.com/ZiYuCai1984/ZYC.Framework/releases/download/v1.6.9/ZYC.Framework.Setup.1.6.9.exe)**

### 建立專案


推薦的開始方式是全域 dotnet tool。先安裝或更新 CLI，然後透過 `zyc new` 建立 Host 專案：

```bash
dotnet tool install --global ZYC.Framework.CLI --version 1.6.9
dotnet tool update --global ZYC.Framework.CLI --version 1.6.9
zyc new MyCompany.Tools --template minimal
```


如果需要手動整合，仍然可以透過 NuGet 直接加入核心套件：

```bash
dotnet add package ZYC.Framework.Alpha --version 1.6.9
```

---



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



---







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





---



## 📸  UI 預覽

<table align="center">
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/move-tab.gif">
        <img src="./docs/images/move-tab.gif" alt="Moving the Hex Editor tab next to a PNG preview in another workspace" width="400" />
      </a><br />
      跨工作區移動分頁，比對 PNG 檔頭與原圖
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/blazor-host.png">
        <img src="./docs/images/blazor-host.png" alt="BlazorDemoView.xaml.cs alongside the embedded login page" width="400" />
      </a><br />
      在 WPF 分頁中嵌入 Blazor 頁面
    </td>
  </tr>
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/modules.png">
        <img src="./docs/images/modules.png" alt="Local Modules showing the Aspire dependencies of Mock and Translator" width="400" />
      </a><br />
      查看哪些模組相依於 Aspire
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/aspire-dashboard.gif">
        <img src="./docs/images/aspire-dashboard.gif" alt="Opening the TalkingClock console logs in the Aspire dashboard" width="400" />
      </a><br />
      從 Aspire 資源清單開啟即時記錄
    </td>
  </tr>
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/taskmanager.gif">
        <img src="./docs/images/taskmanager.gif" alt="One counting task pauses and resumes while others keep running" width="400" />
      </a><br />
      在工作管理員中暫停和繼續執行工作
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/mcp-inspector.png">
        <img src="./docs/images/mcp-inspector.png" alt="MCP Inspector showing the language resources returned by LanguageManager" width="400" />
      </a><br />
      使用 MCP Inspector 查詢語言資源
    </td>
  </tr>
</table>

---



## 📄  授權條款


本專案以 [MIT License](LICENSE) 授權並開源。

---



## 💖  致謝


本專案使用（或參考了部分實作）以下開源專案：

* [MahApps.Metro](https://github.com/MahApps/MahApps.Metro): UI 框架。
* [MdXaml](https://github.com/whistyun/MdXaml): Markdown 呈現。
* [titanium-web-proxy](https://github.com/justcoding121/titanium-web-proxy): 代理核心。
* [EasyWindowsTerminalControl](https://github.com/mitchcapper/EasyWindowsTerminalControl): 終端機整合。
* [WPFHexaEditor](https://github.com/abbaye/WpfHexEditorIDE): 十六進位編輯器控制項。
* [ZYC.Codex.Protocol](https://github.com/ZiYuCai1984/ZYC.Codex.Protocol): Codex app-server 通訊協定的 C# 型別定義。

> 授權與著作權歸各專案原作者所有。
> 本倉庫對其使用與引用皆遵循各自的授權條款。

---



## 🤝  參與貢獻


歡迎提交 Issue 與 Pull Request。如果你有任何建議或發現問題，請隨時提出。
