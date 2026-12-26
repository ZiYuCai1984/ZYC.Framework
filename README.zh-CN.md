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


基于 <b>.NET 10</b> 和 <b>WPF</b> 构建的高性能、多模块、可扩展自动化开发框架。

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



## 📖  项目简介



**ZYC.Framework** 是一个现代化的桌面自动化解决方案。它结合了 WPF 的强大 UI 表现力和 .NET 10 的最新特性，旨在通过模块化架构简化复杂自动化系统的开发流程。




项目深度集成了 **.NET Aspire** 用于分布式应用编排，并支持 **Blazor** 与 **WebView2** 的混合开发模式，让你可以自由选择 Web 或原生技术栈。


<p align="center">
  <a href="./docs/images/overview.png">
    <img src="./docs/images/overview.png" alt="TalkingClockResource.cs alongside the file browser and Aspire console logs" width="100%" />
  </a><br />
  在同一窗口查看源文件、C# 代码和 Aspire 实时日志
</p>

---



## ✨  核心特性

- **多模块架构**：解耦业务逻辑，支持动态加载与独立开发。
- **现代化 UI 支持**：基于 WPF，支持多工作区（Multi-Workspace）与多标签页（Multi-Tab）交互。
- **混合开发模式**：
  - 集成 **WebView2**，轻松嵌入现代 Web 应用。
  - 集成 **Blazor**，实现 Web 组件与桌面端逻辑的无缝复用。
- **云原生就绪**：内置对 **.NET Aspire** 的支持，简化服务发现、治理与部署。
- **OpenAI Codex** 支持在原生 WPF 标签页中按项目管理会话、审批命令执行和审阅文件差异。
- **企业级内置支持**：
  - **任务管理**：任务调度与生命周期管理。
  - **异常处理**：全局错误捕获与日志追溯机制。
  - **本地化框架**：内置多语言支持方案，适应全球化场景。

---



## 🤖 OpenAI Codex

Codex 是可选模块，依赖本机的 Codex CLI。比如排查 Aspire 日志时，在 **Codex → Home** 选择项目目录，贴出一条日志，让 Codex 找到写入这条日志的代码。点击回复中的文件链接打开源码，就可以把代码和回答放在相邻的工作区里对照查看。

[查看 Codex 集成指南](docs/codex.zh-CN.md)


---





## 🛠️  技术栈

- **Runtime**: .NET 10 SDK
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Hybrid UI**: WebView2 + Blazor
- **Orchestration**: .NET Aspire
- **Architecture**: Modular Monolith / Plugin-based

---



## 🚀  快速开始


请参阅我们准备好的详细指南：


👉 **[快速开始指南 (quick-start.zh-CN.md)](docs/quick-start.zh-CN.md)**


👉 **[下载 Demo 安装包](https://github.com/ZiYuCai1984/ZYC.Framework/releases/download/v1.6.9/ZYC.Framework.Setup.1.6.9.exe)**

### 创建项目


推荐的开始方式是全局 dotnet tool。先安装或更新 CLI，然后通过 `zyc new` 创建 Host 项目：

```bash
dotnet tool install --global ZYC.Framework.CLI --version 1.6.9
dotnet tool update --global ZYC.Framework.CLI --version 1.6.9
zyc new MyCompany.Tools --template minimal
```


如果需要手动集成，仍然可以通过 NuGet 直接添加核心包：

```bash
dotnet add package ZYC.Framework.Alpha --version 1.6.9
```

---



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



---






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





---



## 📸  界面预览

<table align="center">
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/move-tab.gif">
        <img src="./docs/images/move-tab.gif" alt="Moving the Hex Editor tab next to a PNG preview in another workspace" width="400" />
      </a><br />
      跨工作区移动标签，对照 PNG 文件头和原图
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/blazor-host.png">
        <img src="./docs/images/blazor-host.png" alt="BlazorDemoView.xaml.cs alongside the embedded login page" width="400" />
      </a><br />
      在 WPF 中托管 Blazor 页面
    </td>
  </tr>
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/modules.png">
        <img src="./docs/images/modules.png" alt="Local Modules showing the Aspire dependencies of Mock and Translator" width="400" />
      </a><br />
      查看哪些模块依赖 Aspire
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/aspire-dashboard.gif">
        <img src="./docs/images/aspire-dashboard.gif" alt="Opening the TalkingClock console logs in the Aspire dashboard" width="400" />
      </a><br />
      从 Aspire 资源列表打开实时日志
    </td>
  </tr>
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/taskmanager.gif">
        <img src="./docs/images/taskmanager.gif" alt="One counting task pauses and resumes while others keep running" width="400" />
      </a><br />
      暂停并恢复队列中的任务
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/mcp-inspector.png">
        <img src="./docs/images/mcp-inspector.png" alt="MCP Inspector showing the language resources returned by LanguageManager" width="400" />
      </a><br />
      用 MCP Inspector 查询语言资源
    </td>
  </tr>
</table>

---



## 📄  开源协议


本项目基于 [MIT License](LICENSE) 开源。

---



## 💖  鸣谢


本项目使用了以下开源库/参考了其部分实现：

* [MahApps.Metro](https://github.com/MahApps/MahApps.Metro): UI 框架支持。
* [MdXaml](https://github.com/whistyun/MdXaml): 文档预览支持。
* [titanium-web-proxy](https://github.com/justcoding121/titanium-web-proxy): 网络代理核心。
* [EasyWindowsTerminalControl](https://github.com/mitchcapper/EasyWindowsTerminalControl): 终端集成方案。
* [WPFHexaEditor](https://github.com/abbaye/WpfHexEditorIDE): 十六进制编辑器控件。
* [ZYC.Codex.Protocol](https://github.com/ZiYuCai1984/ZYC.Codex.Protocol): Codex app-server 协议的 C# 类型定义。

> 以上项目的许可证归其原作者所有；
> 本仓库在遵循对应许可证条款的前提下使用/参考其实现。

---



## 🤝  贡献


如果你有任何建议或发现了 Bug，欢迎提交 Issue 或 Pull Request。
