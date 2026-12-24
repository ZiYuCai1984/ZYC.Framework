<p align="center">
  <a href="./project-templates.md">English</a> |
  <a href="./project-templates.ja.md">日本語</a> |
  <a href="./project-templates.zh-CN.md">简体中文</a> |
  <a href="./project-templates.zh-TW.md">繁體中文</a> |
  <a href="./project-templates.ko.md">한국어</a> |
</p>


# 项目模板

ZYC.Framework 通过 `dotnet tool` 命令支持两类常见脚手架任务：创建新的 Host 项目，以及向已有源码树添加新模块。本文说明模板类型、生成结构和命令选项。

## 命令入口

| 命令 | 目的 | 适用场景 |
| --- | --- | --- |
| `zyc new <ProjectName>` | 从项目模板创建一个外部 ZYC.Framework Host 项目。 | 在框架仓库之外启动新应用或示例。 |
| `zyc new-module <ModuleName> [--src-root <SourceRoot>]` | 在已有源码树中创建模块实现项目和对应的 `*.Abstractions` 项目。 | 扩展已有的 ZYC.Framework 风格仓库。 |

以 .NET tool 方式安装或更新 CLI：

```bash
dotnet tool install -g ZYC.Framework.CLI --version 1.6.8
dotnet tool update -g ZYC.Framework.CLI --version 1.6.8
```

然后确认命令可用：

```bash
zyc --help
zyc new --help
zyc new-module --help
```

## `minimal` 模板

`minimal` 是 `zyc new` 的默认模板。它会创建一个小型 WPF Host 项目，引用 `ZYC.Framework.Alpha`，并把一个 WPF View 注册为 simple tab。

```bash
zyc new MyCompany.Tools
```

等价的显式命令：

```bash
zyc new MyCompany.Tools --template minimal
```

生成结构：

```text
MyCompany.Tools/
  Directory.Build.props
  Directory.Build.targets
  MyCompany.Tools.csproj
  MyCompany.Tools.slnx
  Module.cs
  ModuleConfig.json
  mutex-id.override
  UI/
    ToolsView.xaml
    ToolsView.xaml.cs
```

`Directory.Build.props` 存放共享构建属性，并把构建输出放到 `_bin/app/`，因此 Host 的 `settings/`、`data/` 和 `logs/` 目录会生成在 `_bin/` 下。`Directory.Build.targets` 设置 `ZYC.Framework.Alpha` 的版本，并在包还原后导入它的依赖版本，之后添加的 `ZYC.CoreToolkit.*` 引用可以省略 `Version`。

`mutex-id.override` 写入项目名，构建时复制到 `_bin/settings/`。它让应用拥有自己的单实例 mutex，不会与其他基于 ZYC.Framework 的应用冲突（这些应用默认共用同一个 mutex）。不需要时传入 `--no-mutex-override`。

当你想用最短路径得到可运行 Host，并且功能表面只是一个简单 WPF View 时，使用这个模板。

## `react` 模板

`react` 会创建与 `minimal` 相同的单项目 Host，但它的 Tab 是一个 WebView2 View，显示用 Vite 和 TypeScript 构建的 React 前端。构建该项目需要 Node.js 20.19+ 或 22.12+。

```bash
zyc new MyCompany.Tools --template react
```

生成结构：

```text
MyCompany.Tools/
  Directory.Build.props
  Directory.Build.targets
  MyCompany.Tools.csproj
  MyCompany.Tools.slnx
  Module.cs
  ModuleConfig.json
  mutex-id.override
  README.md
  UI/
    ToolsView.cs
  Services/
    IGreetingService.cs
    GreetingService.cs
  ClientApp/
    index.html
    package.json
    tsconfig.json
    vite.config.ts
    src/
      App.tsx
      host-services.d.ts
      index.css
      main.tsx
      webview.ts
```

- `ToolsView` 继承 `WebViewHostBase`，通过虚拟主机 `https://<web-name>.example/` 提供构建好的前端，其中 `<web-name>` 是 `__PROJECT_WEB_NAME__` 的值，例如 `mycompany-tools`。
- 构建项目时，`ClientApp/package.json` 变化后会执行 `npm install`，前端源码变化后会执行 `npm run build`，然后把 `ClientApp/dist` 复制到输出目录下的 `ClientApp/`。传入 `-p:SkipClientAppBuild=true` 可跳过这一步。
- 在 Debug 构建中，只要 `npm run dev` 正在运行，View 就会加载 Vite 开发服务器 `http://localhost:5173`，前端改动无需重新构建即可生效。
- `ClientApp/src/webview.ts` 为页面提供对 C# 服务的类型化调用：`await hostService('GreetingService').greetAsync('React')`。`Services/IGreetingService.cs` 标记了 `[ExposeToWeb]`（以及 `[ExposeToMCP]`），View 中的 `WebBridge` 负责分发调用；每次构建都会运行 `ZYC.Framework.CLI.exe web-types`，根据 `[ExposeToWeb]` 接口重新生成 `ClientApp/src/host-services.d.ts`。

当你想用 React 而不是 XAML 编写 Tab 界面时，使用这个模板。

## `vue` 模板

`vue` 会创建与 `react` 相同的项目，但前端是使用单文件组件的 Vue 3 应用，用 Vite 和 TypeScript 构建。构建该项目需要 Node.js 20.19+ 或 22.12+。

```bash
zyc new MyCompany.Tools --template vue
```

生成结构：

```text
MyCompany.Tools/
  Directory.Build.props
  Directory.Build.targets
  MyCompany.Tools.csproj
  MyCompany.Tools.slnx
  Module.cs
  ModuleConfig.json
  mutex-id.override
  README.md
  UI/
    ToolsView.cs
  Services/
    IGreetingService.cs
    GreetingService.cs
  ClientApp/
    index.html
    package.json
    tsconfig.json
    vite.config.ts
    src/
      App.vue
      host-services.d.ts
      index.css
      main.ts
      vue-shims.d.ts
      webview.ts
```

- C# Host、前端构建步骤、Debug 构建下的开发服务器 `http://localhost:5173`，以及类型化的 `hostService()` 调用，都与 `react` 相同。`npm run build` 会先用 `vue-tsc` 做类型检查，再执行 `vite build`。由于 `vue-tsc` 还不能在 TypeScript 7 上运行，这个模板使用 TypeScript 6.x。
- `ClientApp/src/vue-shims.d.ts` 让使用普通 TypeScript 语言服务的编辑器（例如 Visual Studio）能够解析 `.vue` 导入。构建本身不需要它。
- `hostService()` 返回的对象请保存在普通常量中，不要放进 `ref()` 或 `reactive()`。

当你想用 Vue 而不是 XAML 编写 Tab 界面时，使用这个模板。

## `console` 模板

`console` 会创建一个 `net10.0` 控制台解决方案，其中包含共享构建属性，以及一个引用 `ZYC.CoreToolkit` 4.0.0 的控制台项目。

```bash
zyc new MyCompany.Tools --template console
```

生成结构：

```text
MyCompany.Tools/
  .editorconfig
  .gitignore
  Directory.Build.props
  Directory.Build.targets
  MyCompany.Tools.slnx
  MyCompany.Tools/
    MyCompany.Tools.csproj
    Program.cs
```

当你需要一个保留源模板根级共享构建配置的小型控制台应用时，使用这个模板。

## `build` 模板

`build` 会创建独立的 `<ProjectName>.Build` 项目，负责版本生成、编译和 NuGet 打包，并附带一个简单的主项目。

在 Windows 上使用 .NET 10 SDK 运行：

```powershell
zyc new MyCompany.Tools --template build
cd MyCompany.Tools
dotnet run --project MyCompany.Tools.Build/MyCompany.Tools.Build.csproj -c Release
```

在 `MyCompany.Tools.Build/BuildEnvironment.cs` 中设置包版本。Build 项目会生成 `version.props`，编译参与发布的项目并将 NuGet 包输出到 `_bin/`，自身输出放在 `_bin_build/`。生成的 README 说明了手动发布工作流和仓库变量 `NUGET_USER` 的配置方法。

## `wpf` 模板

`wpf` 会创建一个 `net10.0-windows` WPF 解决方案，其中包含基于 Autofac 的应用启动、配置注册、Fody 属性织入，以及对 `ZYC.CoreToolkit` 4.0.0 的引用。

```bash
zyc new MyCompany.Desktop --template wpf
```

生成结构：

```text
MyCompany.Desktop/
  .editorconfig
  .gitignore
  Directory.Build.props
  Directory.Build.targets
  FodyWeavers.xml
  MyCompany.Desktop.slnx
  MyCompany.Desktop/
    App.xaml
    App.xaml.cs
    MainWindow.xaml
    MainWindow.xaml.cs
    Program.cs
    MyCompany.Desktop.csproj
```

当你需要一个保留源模板现有 Autofac 和配置启动逻辑的小型 WPF 应用时，使用这个模板。

## `modular` 模板

`modular` 会创建一个小型解决方案，包含 Entry 项目、模块实现项目和模块 Abstractions 项目。

```bash
zyc new MyCompany.Tools --template modular
```

生成结构：

```text
MyCompany.Tools/
  Directory.Build.props
  Directory.Build.targets
  version.props
  MyCompany.Tools.slnx
  Entry/
    Entry.csproj
    mutex-id.override
  ZYC.Framework.Modules.MyCompany.Tools/
    ZYC.Framework.Modules.MyCompany.Tools.csproj
    Module.cs
    ToolsMainMenuItem.cs
    ToolsTabItem.cs
    ToolsTabItemFactory.cs
    UI/
      ToolsView.xaml
      ToolsView.xaml.cs
  ZYC.Framework.Modules.MyCompany.Tools.Abstractions/
    ToolsModuleConstants.cs
    ZYC.Framework.Modules.MyCompany.Tools.Abstractions.csproj
```

当功能应该像真实框架模块一样组织时使用它：公开常量在 Abstractions，模块提供带路由的 Tab 工厂、主菜单项和模块入口。

## `zyc new` 选项

| 选项 | 说明 |
| --- | --- |
| `<ProjectName>` | 必填项目名。必须是有效的点分隔 C# 标识符，例如 `Acme.Tools`。 |
| `--template`, `-t` | 项目模板。支持 `minimal`、`modular`、`console`、`build`、`wpf`、`react` 和 `vue`，默认 `minimal`。 |
| `--output`, `-o` | 输出目录。默认 `./<ProjectName>`。 |
| `--package-version` | `ZYC.Framework.Alpha` 包版本。默认使用 CLI 产品版本。 |
| `--overwrite`, `-f` | 覆盖已有文件。不指定时，如果目标文件已存在，生成会失败。 |
| `--no-mutex-override` | 不写入 `mutex-id.override`。默认情况下，`minimal`、`modular`、`react`、`vue` 会写入项目名，让应用使用自己的单实例 mutex。其他模板没有这个文件。 |

包含常用选项的示例：

```bash
zyc new Acme.Tools --template modular --output ./Acme.Tools --package-version 1.6.8
```

## 面向已有源码树的 `new-module`

当仓库已经有 `src` 树，并且你想添加一组模块项目时，使用 `new-module`。

```bash
zyc new-module Reports --src-root ./src --slnx ./ZYC.Framework.slnx
```

该命令会创建：

```text
src/
  ZYC.Framework.Modules.Reports/
    ZYC.Framework.Modules.Reports.csproj
    Module.cs
    ReportsMainMenuItem.cs
    ReportsTabItem.cs
    ReportsTabItemFactory.cs
    UI/
      ReportsView.xaml
      ReportsView.xaml.cs
  ZYC.Framework.Modules.Reports.Abstractions/
    ReportsModuleConstants.cs
    ZYC.Framework.Modules.Reports.Abstractions.csproj
```

`--slnx` 是可选项。提供它时，生成的项目会被加入解决方案文件的 `/Modules/` 文件夹。相对 `--slnx` 路径会从 `--src-root` 解析。

`new-module` 会规范化目标名。下面这些输入都会生成同一个模块目标：

```bash
zyc new-module Reports --src-root ./src
zyc new-module ZYC.Framework.Modules.Reports --src-root ./src
zyc new-module ZYC.Framework.Modules.Reports.Abstractions --src-root ./src
```

## `new-module` 选项

| 选项 | 说明 |
| --- | --- |
| `<ModuleName>` | 位置参数形式的目标模块名。 |
| `--target`, `-t` | 目标模块名。请使用位置参数或此选项之一，不要提供冲突值。 |
| `--src-root`, `-s` | 可选源码根目录，模块项目会创建在这里；省略时默认为当前目录。 |
| `--slnx` | 可选的 solution XML 文件路径。无需更新解决方案时省略。 |
| `--overwrite`, `-f` | 覆盖已有文件或模块目录。不指定时，如果目标目录已存在，生成会失败。 |

## 模板 Token

项目模板会替换路径和文本文件中的这些 Token：

| Token | 值 |
| --- | --- |
| `__PROJECT_NAME__` | 完整项目名，例如 `MyCompany.Tools`。 |
| `__PROJECT_SHORT_NAME__` | 最后一个点分隔片段，例如 `Tools`。 |
| `__PROJECT_HOST__` | 用作 URI Host 的小写短名称，例如 `tools`。 |
| `__PROJECT_WEB_NAME__` | 小写、以连字符分隔的完整名称，用作 npm 包名和 WebView2 虚拟主机，例如 `mycompany-tools`。 |
| `__V_ZYC_FRAMEWORK_ALPHA__` | 由 `--package-version` 或 CLI 产品版本决定的包版本。 |

文本模板文件会统一为 CRLF 换行，并以 UTF-8 with BOM 写入。前端文件（`package.json`、`tsconfig.json`、`.ts`、`.tsx`、`.vue`、`.html`、`.css`）由 Node.js 工具读取，因此写入时不带 BOM。`mutex-id.override` 也和 Host 保存时一样，写入时不带 BOM。

## 如何选择模板

| 情况 | 推荐命令 |
| --- | --- |
| 你想最快得到一个只有一个 View 的 Host。 | `zyc new MyCompany.Tools` |
| 你想用 React 编写 Tab 界面。 | `zyc new MyCompany.Tools --template react` |
| 你想用 Vue 编写 Tab 界面。 | `zyc new MyCompany.Tools --template vue` |
| 你想创建一个引用 `ZYC.CoreToolkit` 的控制台应用。 | `zyc new MyCompany.Tools --template console` |
| 你需要独立的编译项目来管理版本、编译和打包。 | `zyc new MyCompany.Tools --template build` |
| 你想创建一个带 Autofac 和配置启动逻辑的 WPF 应用。 | `zyc new MyCompany.Desktop --template wpf` |
| 你想为新应用创建模块化解决方案。 | `zyc new MyCompany.Tools --template modular` |
| 你正在向已有仓库添加模块。 | `zyc new-module Reports --src-root ./src` |
| 你需要把模块项目加入已有 `.slnx`。 | `zyc new-module Reports --src-root ./src --slnx ./ZYC.Framework.slnx` |
