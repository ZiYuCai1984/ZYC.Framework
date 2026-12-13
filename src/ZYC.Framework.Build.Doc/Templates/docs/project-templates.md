<p align="center">
  <a href="./project-templates.md">English</a> |
  <a href="./project-templates.ja.md">日本語</a> |
  <a href="./project-templates.zh-CN.md">简体中文</a> |
  <a href="./project-templates.zh-TW.md">繁體中文</a> |
  <a href="./project-templates.ko.md">한국어</a> |
</p>

<!--doc-l10n:begin project-templates-content-->
# Project Templates

ZYC.Framework provides `dotnet tool` commands for two common scaffolding tasks: creating a new host project and adding a new module to an existing source tree. This page documents the templates, generated structure, and command options.

## Command Surface

| Command | Purpose | Best for |
| --- | --- | --- |
| `zyc new <ProjectName>` | Creates a new external ZYC.Framework Host project from a project template. | Starting a new app or sample outside the framework repository. |
| `zyc new-module <ModuleName> [--src-root <SourceRoot>]` | Creates a module implementation project and matching `*.Abstractions` project inside an existing source tree. | Extending an existing ZYC.Framework-style repository. |

Install or update the CLI as a .NET tool:

```bash
dotnet tool install -g ZYC.Framework.CLI --version $(Version)
dotnet tool update -g ZYC.Framework.CLI --version $(Version)
```

Then verify the command:

```bash
zyc --help
zyc new --help
zyc new-module --help
```

## `minimal` Template

`minimal` is the default template for `zyc new`. It creates a small WPF host project that references `ZYC.Framework.Alpha` and registers one WPF view as a simple tab.

```bash
zyc new MyCompany.Tools
```

Equivalent explicit command:

```bash
zyc new MyCompany.Tools --template minimal
```

Generated structure:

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

`Directory.Build.props` holds the shared build properties and sends build output to `_bin/app/`, so the host's `settings/`, `data/`, and `logs/` folders are created in `_bin/`. `Directory.Build.targets` sets the `ZYC.Framework.Alpha` version and, once the package is restored, imports its dependency versions, so `ZYC.CoreToolkit.*` references you add later can omit `Version`.

`mutex-id.override` contains the project name and is copied to `_bin/settings/`. It gives the app its own single-instance mutex, so it does not clash with other apps built on ZYC.Framework, which share one by default. Pass `--no-mutex-override` to leave it out.

Use this template when you want the shortest path to a runnable host and the feature surface is one simple WPF view.

## `react` Template

`react` creates the same single-project host as `minimal`, but its tab is a WebView2 view that shows a React front end built with Vite and TypeScript. Building the project requires Node.js 20.19+ or 22.12+.

```bash
zyc new MyCompany.Tools --template react
```

Generated structure:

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

- `ToolsView` derives from `WebViewHostBase` and serves the built front end from the virtual host `https://<web-name>.example/`, where `<web-name>` is the `__PROJECT_WEB_NAME__` value, for example `mycompany-tools`.
- Building the project runs `npm install` when `ClientApp/package.json` changes and `npm run build` when front-end sources change, then copies `ClientApp/dist` to `ClientApp/` in the output directory. Pass `-p:SkipClientAppBuild=true` to skip this step.
- In Debug builds, the view loads the Vite dev server at `http://localhost:5173` while `npm run dev` is running, so front-end changes appear without rebuilding.
- `ClientApp/src/webview.ts` gives the page typed calls to C# services: `await hostService('GreetingService').greetAsync('React')`. `Services/IGreetingService.cs` is marked with `[ExposeToWeb]` (and `[ExposeToMCP]`), `WebBridge` in the view dispatches the calls, and every build runs `ZYC.Framework.CLI.exe web-types` to regenerate `ClientApp/src/host-services.d.ts` from the `[ExposeToWeb]` interfaces.

Use this template when you want to build the tab UI with React instead of XAML.

## `vue` Template

`vue` creates the same project as `react`, but the front end is a Vue 3 app with single-file components, built with Vite and TypeScript. Building the project requires Node.js 20.19+ or 22.12+.

```bash
zyc new MyCompany.Tools --template vue
```

Generated structure:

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

- The C# host, the front-end build steps, the Debug dev server at `http://localhost:5173`, and the typed `hostService()` calls work the same way as in `react`. `npm run build` type-checks with `vue-tsc` before `vite build`, so the template keeps TypeScript on 6.x: `vue-tsc` does not run on TypeScript 7 yet.
- `ClientApp/src/vue-shims.d.ts` lets editors that run the plain TypeScript language service, such as Visual Studio, resolve `.vue` imports. The build does not need it.
- Keep the object that `hostService()` returns in a plain constant, not in `ref()` or `reactive()`.

Use this template when you want to build the tab UI with Vue instead of XAML.

## `console` Template

`console` creates a `net10.0` console solution with shared build properties and a console project that references `ZYC.CoreToolkit` 4.0.0.

```bash
zyc new MyCompany.Tools --template console
```

Generated structure:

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

Use this template when you want a small console application that preserves the source template's root-level shared build configuration.

## `build` Template

`build` creates an independent `<ProjectName>.Build` project for versioning, compilation, and NuGet packaging, together with a small application project.

On Windows with the .NET 10 SDK:

```powershell
zyc new MyCompany.Tools --template build
cd MyCompany.Tools
dotnet run --project MyCompany.Tools.Build/MyCompany.Tools.Build.csproj -c Release
```

Set the package version in `MyCompany.Tools.Build/BuildEnvironment.cs`. The build project writes `version.props`, builds and packs publishable projects into `_bin/`, and keeps its own output in `_bin_build/`. The generated README explains the manual publishing workflow and the `NUGET_USER` repository variable.

## `wpf` Template

`wpf` creates a `net10.0-windows` WPF solution with Autofac-based application startup, settings registration, Fody property weaving, and `ZYC.CoreToolkit` 4.0.0 references.

```bash
zyc new MyCompany.Desktop --template wpf
```

Generated structure:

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

Use this template when you want a small WPF application with the source template's existing Autofac and settings bootstrap.

## `modular` Template

`modular` creates a small solution with an Entry project, a module implementation project, and a module abstractions project.

```bash
zyc new MyCompany.Tools --template modular
```

Generated structure:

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

Use this template when the feature should look like a real framework module: public constants in Abstractions, a routed tab factory, a main menu item, and a module entrypoint.

## `zyc new` Options

| Option | Description |
| --- | --- |
| `<ProjectName>` | Required project name. It must be a valid dotted C# identifier, for example `Acme.Tools`. |
| `--template`, `-t` | Project template. Supported values are `minimal`, `modular`, `console`, `build`, `wpf`, `react`, and `vue`. Defaults to `minimal`. |
| `--output`, `-o` | Output directory. Defaults to `./<ProjectName>`. |
| `--package-version` | `ZYC.Framework.Alpha` package version. Defaults to the CLI product version. |
| `--overwrite`, `-f` | Overwrite existing files. Without this flag, existing target files fail the generation. |
| `--no-mutex-override` | Do not write `mutex-id.override`. By default, `minimal`, `modular`, `react`, and `vue` write it with the project name so the app gets its own single-instance mutex. Other templates do not have this file. |

Example with all common options:

```bash
zyc new Acme.Tools --template modular --output ./Acme.Tools --package-version $(Version)
```

## `new-module` for Existing Source Trees

Use `new-module` when the repository already has a `src` tree and you want to add one module pair.

```bash
zyc new-module Reports --src-root ./src --slnx ./ZYC.Framework.slnx
```

The command creates:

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

`--slnx` is optional. When provided, the generated projects are added under the `/Modules/` folder in the solution file. Relative `--slnx` paths are resolved from `--src-root`.

`new-module` normalizes the target name. These inputs all generate the same module target:

```bash
zyc new-module Reports --src-root ./src
zyc new-module ZYC.Framework.Modules.Reports --src-root ./src
zyc new-module ZYC.Framework.Modules.Reports.Abstractions --src-root ./src
```

## `new-module` Options

| Option | Description |
| --- | --- |
| `<ModuleName>` | Positional target module name. |
| `--target`, `-t` | Target module name. Use either the positional value or this option, not conflicting values. |
| `--src-root`, `-s` | Optional source root where the module projects will be created. Defaults to the current directory. |
| `--slnx` | Optional solution XML file to update. Omit it when you do not want solution updates. |
| `--overwrite`, `-f` | Overwrite existing files or module directories. Without this flag, existing target directories fail the generation. |

## Template Tokens

Project templates replace these tokens in paths and text files:

| Token | Value |
| --- | --- |
| `__PROJECT_NAME__` | Full project name, for example `MyCompany.Tools`. |
| `__PROJECT_SHORT_NAME__` | Last dotted segment, for example `Tools`. |
| `__PROJECT_HOST__` | Lowercase short name used as the URI host, for example `tools`. |
| `__PROJECT_WEB_NAME__` | Lowercase, hyphen-separated full name used as the npm package name and the WebView2 virtual host, for example `mycompany-tools`. |
| `__V_ZYC_FRAMEWORK_ALPHA__` | Package version selected by `--package-version` or the CLI product version. |

Text template files are normalized to CRLF line endings and written as UTF-8 with BOM. Front-end files (`package.json`, `tsconfig.json`, `.ts`, `.tsx`, `.vue`, `.html`, `.css`) are written without a BOM because Node.js tooling reads them. `mutex-id.override` is also written without a BOM, the same way the host saves it.

## Choosing a Template

| Situation | Recommended command |
| --- | --- |
| You want the fastest possible host with one view. | `zyc new MyCompany.Tools` |
| You want the tab UI written in React. | `zyc new MyCompany.Tools --template react` |
| You want the tab UI written in Vue. | `zyc new MyCompany.Tools --template vue` |
| You want a console application that references `ZYC.CoreToolkit`. | `zyc new MyCompany.Tools --template console` |
| You want an independent build project for versioning, compilation, and packaging. | `zyc new MyCompany.Tools --template build` |
| You want a WPF application with Autofac and settings bootstrap. | `zyc new MyCompany.Desktop --template wpf` |
| You want a module-style solution for a new app. | `zyc new MyCompany.Tools --template modular` |
| You are adding a module to an existing repository. | `zyc new-module Reports --src-root ./src` |
| You need the module projects added to an existing `.slnx`. | `zyc new-module Reports --src-root ./src --slnx ./ZYC.Framework.slnx` |

<!--doc-l10n:locale ja-->
# プロジェクト テンプレート

ZYC.Framework は、よく使う 2 つのスキャフォールド作業のために `dotnet tool` コマンドを提供します。新しい Host プロジェクトの作成と、既存ソース ツリーへの新しいモジュール追加です。このページではテンプレート、生成される構成、コマンド オプションを説明します。

## コマンドの範囲

| コマンド | 目的 | 向いている用途 |
| --- | --- | --- |
| `zyc new <ProjectName>` | プロジェクト テンプレートから外部 ZYC.Framework Host プロジェクトを作成する。 | フレームワーク リポジトリ外で新しいアプリやサンプルを始める。 |
| `zyc new-module <ModuleName> [--src-root <SourceRoot>]` | 既存ソース ツリー内にモジュール実装プロジェクトと対応する `*.Abstractions` プロジェクトを作成する。 | 既存の ZYC.Framework 形式のリポジトリを拡張する。 |

CLI を .NET tool としてインストールまたは更新します。

```bash
dotnet tool install -g ZYC.Framework.CLI --version $(Version)
dotnet tool update -g ZYC.Framework.CLI --version $(Version)
```

コマンドを確認します。

```bash
zyc --help
zyc new --help
zyc new-module --help
```

## `minimal` テンプレート

`minimal` は `zyc new` の既定テンプレートです。`ZYC.Framework.Alpha` を参照する小さな WPF Host プロジェクトを作成し、1 つの WPF ビューを simple tab として登録します。

```bash
zyc new MyCompany.Tools
```

明示的に指定すると次のコマンドと同じです。

```bash
zyc new MyCompany.Tools --template minimal
```

生成される構成:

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

`Directory.Build.props` は共通のビルドプロパティを定義し、ビルド出力を `_bin/app/` に置きます。そのため Host の `settings/`、`data/`、`logs/` フォルダーは `_bin/` に作成されます。`Directory.Build.targets` は `ZYC.Framework.Alpha` のバージョンを指定し、パッケージの復元後はその依存関係のバージョンをインポートするため、後から追加する `ZYC.CoreToolkit.*` の参照では `Version` を省略できます。

`mutex-id.override` にはプロジェクト名が入り、`_bin/settings/` にコピーされます。これによりアプリは専用の単一インスタンス用 mutex を持ち、既定では同じ mutex を共有する ZYC.Framework ベースの他のアプリと衝突しません。生成しない場合は `--no-mutex-override` を指定します。

最短で実行可能な Host を作り、機能面が 1 つの単純な WPF ビューで足りる場合に使います。

## `react` テンプレート

`react` は `minimal` と同じ単一プロジェクトの Host を作成しますが、タブは Vite と TypeScript でビルドした React フロントエンドを表示する WebView2 ビューになります。プロジェクトのビルドには Node.js 20.19 以上または 22.12 以上が必要です。

```bash
zyc new MyCompany.Tools --template react
```

生成される構成:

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

- `ToolsView` は `WebViewHostBase` を継承し、ビルド済みのフロントエンドを仮想ホスト `https://<web-name>.example/` から提供します。`<web-name>` は `__PROJECT_WEB_NAME__` の値です。例: `mycompany-tools`。
- プロジェクトをビルドすると、`ClientApp/package.json` が変わったときは `npm install`、フロントエンドのソースが変わったときは `npm run build` を実行し、`ClientApp/dist` を出力ディレクトリの `ClientApp/` にコピーします。この手順を省くには `-p:SkipClientAppBuild=true` を渡します。
- Debug ビルドでは、`npm run dev` の実行中はビューが Vite 開発サーバー `http://localhost:5173` を読み込むため、再ビルドせずにフロントエンドの変更が反映されます。
- `ClientApp/src/webview.ts` は C# サービスへの型付き呼び出しを提供します（`await hostService('GreetingService').greetAsync('React')`）。`Services/IGreetingService.cs` には `[ExposeToWeb]`（と `[ExposeToMCP]`）が付いており、ビューの `WebBridge` が呼び出しを処理します。ビルドのたびに `ZYC.Framework.CLI.exe web-types` が実行され、`[ExposeToWeb]` インターフェイスから `ClientApp/src/host-services.d.ts` を再生成します。

タブの UI を XAML ではなく React で作りたい場合に使います。

## `vue` テンプレート

`vue` は `react` と同じプロジェクトを作成しますが、フロントエンドは単一ファイル コンポーネントを使う Vue 3 アプリで、Vite と TypeScript でビルドします。プロジェクトのビルドには Node.js 20.19 以上または 22.12 以上が必要です。

```bash
zyc new MyCompany.Tools --template vue
```

生成される構成:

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

- C# の Host、フロントエンドのビルド手順、Debug ビルドでの開発サーバー `http://localhost:5173`、型付きの `hostService()` 呼び出しは `react` と同じように動作します。`npm run build` は `vite build` の前に `vue-tsc` で型チェックを行います。`vue-tsc` はまだ TypeScript 7 で動作しないため、このテンプレートは TypeScript 6.x を使います。
- `ClientApp/src/vue-shims.d.ts` は、Visual Studio など標準の TypeScript 言語サービスを使うエディターが `.vue` のインポートを解決できるようにします。ビルドには不要です。
- `hostService()` が返すオブジェクトは `ref()` や `reactive()` に入れず、通常の定数として保持してください。

タブの UI を XAML ではなく Vue で作りたい場合に使います。

## `console` テンプレート

`console` は、共有ビルド プロパティと `ZYC.CoreToolkit` 4.0.0 を参照するコンソール プロジェクトを含む `net10.0` コンソール ソリューションを作成します。

```bash
zyc new MyCompany.Tools --template console
```

生成される構成:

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

ソース テンプレートのルート レベル共有ビルド構成を保持した小さなコンソール アプリケーションが必要な場合に使います。

## `build` テンプレート

`build` は、バージョン管理、コンパイル、NuGet パッケージ作成を行う独立した `<ProjectName>.Build` プロジェクトと、小さなアプリケーション プロジェクトを作成します。

Windows と .NET 10 SDK で実行します:

```powershell
zyc new MyCompany.Tools --template build
cd MyCompany.Tools
dotnet run --project MyCompany.Tools.Build/MyCompany.Tools.Build.csproj -c Release
```

パッケージ バージョンは `MyCompany.Tools.Build/BuildEnvironment.cs` で設定します。ビルド プロジェクトは `version.props` を生成し、公開対象プロジェクトをビルドして `_bin/` にパッケージを作成します。ビルド プロジェクト自身の出力先は `_bin_build/` です。手動公開ワークフローとリポジトリ変数 `NUGET_USER` の設定は、生成された README を参照してください。

## `wpf` テンプレート

`wpf` は、Autofac ベースのアプリケーション起動、設定登録、Fody プロパティ ウィービング、および `ZYC.CoreToolkit` 4.0.0 への参照を備えた `net10.0-windows` WPF ソリューションを作成します。

```bash
zyc new MyCompany.Desktop --template wpf
```

生成される構成:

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

ソース テンプレート既存の Autofac と設定のブートストラップを備えた小さな WPF アプリケーションが必要な場合に使います。

## `modular` テンプレート

`modular` は Entry プロジェクト、モジュール実装プロジェクト、モジュール Abstractions プロジェクトを持つ小さなソリューションを作成します。

```bash
zyc new MyCompany.Tools --template modular
```

生成される構成:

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

公開定数を Abstractions に置き、ルーティング付きタブ ファクトリ、メインメニュー項目、モジュール入口を持つ、実際のフレームワーク モジュールに近い構成が必要な場合に使います。

## `zyc new` オプション

| オプション | 説明 |
| --- | --- |
| `<ProjectName>` | 必須のプロジェクト名。`Acme.Tools` のような有効なドット区切り C# 識別子である必要があります。 |
| `--template`, `-t` | プロジェクト テンプレート。対応値は `minimal`、`modular`、`console`、`build`、`wpf`、`react`、`vue`。既定は `minimal`。 |
| `--output`, `-o` | 出力ディレクトリ。既定は `./<ProjectName>`。 |
| `--package-version` | `ZYC.Framework.Alpha` のパッケージ バージョン。既定は CLI の製品バージョン。 |
| `--overwrite`, `-f` | 既存ファイルを上書きする。この指定がない場合、対象ファイルが存在すると生成は失敗します。 |
| `--no-mutex-override` | `mutex-id.override` を書き込まない。既定では `minimal`、`modular`、`react`、`vue` がプロジェクト名を書き込み、アプリ専用の単一インスタンス mutex にします。他のテンプレートにはこのファイルはありません。 |

よく使うオプションをすべて指定する例:

```bash
zyc new Acme.Tools --template modular --output ./Acme.Tools --package-version $(Version)
```

## 既存ソース ツリー向けの `new-module`

既に `src` ツリーがあるリポジトリへモジュール ペアを追加する場合は `new-module` を使います。

```bash
zyc new-module Reports --src-root ./src --slnx ./ZYC.Framework.slnx
```

このコマンドは次を作成します。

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

`--slnx` は任意です。指定すると、生成されたプロジェクトはソリューション ファイルの `/Modules/` フォルダーへ追加されます。相対 `--slnx` パスは `--src-root` から解決されます。

`new-module` はターゲット名を正規化します。次の入力はすべて同じモジュール ターゲットを生成します。

```bash
zyc new-module Reports --src-root ./src
zyc new-module ZYC.Framework.Modules.Reports --src-root ./src
zyc new-module ZYC.Framework.Modules.Reports.Abstractions --src-root ./src
```

## `new-module` オプション

| オプション | 説明 |
| --- | --- |
| `<ModuleName>` | 位置引数のターゲット モジュール名。 |
| `--target`, `-t` | ターゲット モジュール名。位置引数またはこのオプションのどちらかを使い、矛盾する値を指定しないでください。 |
| `--src-root`, `-s` | モジュール プロジェクトを作成する任意のソース ルート。省略時は現在のディレクトリを使用します。 |
| `--slnx` | 更新する任意の solution XML ファイル。ソリューション更新が不要な場合は省略します。 |
| `--overwrite`, `-f` | 既存ファイルまたはモジュール ディレクトリを上書きする。この指定がない場合、対象ディレクトリが存在すると生成は失敗します。 |

## テンプレート トークン

プロジェクト テンプレートは、パスとテキスト ファイル内の次のトークンを置換します。

| トークン | 値 |
| --- | --- |
| `__PROJECT_NAME__` | 完全なプロジェクト名。例: `MyCompany.Tools`。 |
| `__PROJECT_SHORT_NAME__` | 最後のドット区切りセグメント。例: `Tools`。 |
| `__PROJECT_HOST__` | URI host として使う小文字の短い名前。例: `tools`。 |
| `__PROJECT_WEB_NAME__` | npm パッケージ名と WebView2 仮想ホストに使う、小文字でハイフン区切りの完全な名前。例: `mycompany-tools`。 |
| `__V_ZYC_FRAMEWORK_ALPHA__` | `--package-version` または CLI 製品バージョンで選択されたパッケージ バージョン。 |

テキスト テンプレート ファイルは CRLF 改行に正規化され、UTF-8 with BOM で書き込まれます。フロントエンド ファイル (`package.json`、`tsconfig.json`、`.ts`、`.tsx`、`.vue`、`.html`、`.css`) は Node.js のツールが読み込むため、BOM なしで書き込まれます。`mutex-id.override` も Host が保存するときと同じく BOM なしで書き込まれます。

## テンプレートの選び方

| 状況 | 推奨コマンド |
| --- | --- |
| 1 つのビューを持つ最速の Host が欲しい。 | `zyc new MyCompany.Tools` |
| タブの UI を React で作りたい。 | `zyc new MyCompany.Tools --template react` |
| タブの UI を Vue で作りたい。 | `zyc new MyCompany.Tools --template vue` |
| `ZYC.CoreToolkit` を参照するコンソール アプリケーションが欲しい。 | `zyc new MyCompany.Tools --template console` |
| バージョン管理、コンパイル、パッケージ作成用の独立したビルド プロジェクトが欲しい。 | `zyc new MyCompany.Tools --template build` |
| Autofac と設定のブートストラップを備えた WPF アプリケーションが欲しい。 | `zyc new MyCompany.Desktop --template wpf` |
| 新しいアプリでモジュール形式のソリューションが欲しい。 | `zyc new MyCompany.Tools --template modular` |
| 既存リポジトリへモジュールを追加したい。 | `zyc new-module Reports --src-root ./src` |
| 生成したモジュール プロジェクトを既存 `.slnx` に追加したい。 | `zyc new-module Reports --src-root ./src --slnx ./ZYC.Framework.slnx` |

<!--doc-l10n:locale zh-CN-->
# 项目模板

ZYC.Framework 通过 `dotnet tool` 命令支持两类常见脚手架任务：创建新的 Host 项目，以及向已有源码树添加新模块。本文说明模板类型、生成结构和命令选项。

## 命令入口

| 命令 | 目的 | 适用场景 |
| --- | --- | --- |
| `zyc new <ProjectName>` | 从项目模板创建一个外部 ZYC.Framework Host 项目。 | 在框架仓库之外启动新应用或示例。 |
| `zyc new-module <ModuleName> [--src-root <SourceRoot>]` | 在已有源码树中创建模块实现项目和对应的 `*.Abstractions` 项目。 | 扩展已有的 ZYC.Framework 风格仓库。 |

以 .NET tool 方式安装或更新 CLI：

```bash
dotnet tool install -g ZYC.Framework.CLI --version $(Version)
dotnet tool update -g ZYC.Framework.CLI --version $(Version)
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
zyc new Acme.Tools --template modular --output ./Acme.Tools --package-version $(Version)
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

<!--doc-l10n:locale zh-TW-->
# 專案範本

ZYC.Framework 透過 `dotnet tool` 命令支援兩類常見鷹架任務：建立新的 Host 專案，以及向既有原始碼樹新增新模組。本文說明範本類型、生成結構與命令選項。

## 命令入口

| 命令 | 目的 | 適用場景 |
| --- | --- | --- |
| `zyc new <ProjectName>` | 從專案範本建立一個外部 ZYC.Framework Host 專案。 | 在框架儲存庫之外啟動新應用或範例。 |
| `zyc new-module <ModuleName> [--src-root <SourceRoot>]` | 在既有原始碼樹中建立模組實作專案與對應的 `*.Abstractions` 專案。 | 擴展既有的 ZYC.Framework 風格儲存庫。 |

以 .NET tool 方式安裝或更新 CLI：

```bash
dotnet tool install -g ZYC.Framework.CLI --version $(Version)
dotnet tool update -g ZYC.Framework.CLI --version $(Version)
```

然後確認命令可用：

```bash
zyc --help
zyc new --help
zyc new-module --help
```

## `minimal` 範本

`minimal` 是 `zyc new` 的預設範本。它會建立一個小型 WPF Host 專案，引用 `ZYC.Framework.Alpha`，並把一個 WPF View 註冊為 simple tab。

```bash
zyc new MyCompany.Tools
```

等價的明確命令：

```bash
zyc new MyCompany.Tools --template minimal
```

生成結構：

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

`Directory.Build.props` 存放共用建置屬性，並把建置輸出放到 `_bin/app/`，因此 Host 的 `settings/`、`data/` 與 `logs/` 目錄會產生在 `_bin/` 下。`Directory.Build.targets` 設定 `ZYC.Framework.Alpha` 的版本，並在套件還原後匯入它的相依版本，之後新增的 `ZYC.CoreToolkit.*` 參考可以省略 `Version`。

`mutex-id.override` 寫入專案名稱，建置時複製到 `_bin/settings/`。它讓應用程式擁有自己的單一執行個體 mutex，不會與其他以 ZYC.Framework 為基礎的應用程式衝突（這些應用程式預設共用同一個 mutex）。不需要時傳入 `--no-mutex-override`。

當你想用最短路徑得到可執行 Host，且功能表面只是一個簡單 WPF View 時，使用這個範本。

## `react` 範本

`react` 會建立與 `minimal` 相同的單一專案 Host，但它的 Tab 是一個 WebView2 View，顯示以 Vite 與 TypeScript 建置的 React 前端。建置此專案需要 Node.js 20.19+ 或 22.12+。

```bash
zyc new MyCompany.Tools --template react
```

生成結構：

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

- `ToolsView` 繼承 `WebViewHostBase`，透過虛擬主機 `https://<web-name>.example/` 提供建置好的前端，其中 `<web-name>` 是 `__PROJECT_WEB_NAME__` 的值，例如 `mycompany-tools`。
- 建置專案時，`ClientApp/package.json` 變更後會執行 `npm install`，前端原始碼變更後會執行 `npm run build`，然後把 `ClientApp/dist` 複製到輸出目錄下的 `ClientApp/`。傳入 `-p:SkipClientAppBuild=true` 可略過這一步。
- 在 Debug 建置中，只要 `npm run dev` 正在執行，View 就會載入 Vite 開發伺服器 `http://localhost:5173`，前端變更不需重新建置即可生效。
- `ClientApp/src/webview.ts` 為頁面提供對 C# 服務的型別化呼叫：`await hostService('GreetingService').greetAsync('React')`。`Services/IGreetingService.cs` 標記了 `[ExposeToWeb]`（以及 `[ExposeToMCP]`），View 中的 `WebBridge` 負責分派呼叫；每次建置都會執行 `ZYC.Framework.CLI.exe web-types`，根據 `[ExposeToWeb]` 介面重新產生 `ClientApp/src/host-services.d.ts`。

當你想用 React 而不是 XAML 撰寫 Tab 介面時，使用這個範本。

## `vue` 範本

`vue` 會建立與 `react` 相同的專案，但前端是使用單一檔案元件的 Vue 3 應用程式，以 Vite 與 TypeScript 建置。建置此專案需要 Node.js 20.19+ 或 22.12+。

```bash
zyc new MyCompany.Tools --template vue
```

生成結構：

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

- C# Host、前端建置步驟、Debug 建置下的開發伺服器 `http://localhost:5173`，以及型別化的 `hostService()` 呼叫，都與 `react` 相同。`npm run build` 會先以 `vue-tsc` 進行型別檢查，再執行 `vite build`。由於 `vue-tsc` 還不能在 TypeScript 7 上執行，這個範本使用 TypeScript 6.x。
- `ClientApp/src/vue-shims.d.ts` 讓使用一般 TypeScript 語言服務的編輯器（例如 Visual Studio）能夠解析 `.vue` 匯入。建置本身不需要它。
- `hostService()` 傳回的物件請保存在一般常數中，不要放進 `ref()` 或 `reactive()`。

當你想用 Vue 而不是 XAML 撰寫 Tab 介面時，使用這個範本。

## `console` 範本

`console` 會建立一個 `net10.0` 主控台解決方案，其中包含共用建置屬性，以及一個引用 `ZYC.CoreToolkit` 4.0.0 的主控台專案。

```bash
zyc new MyCompany.Tools --template console
```

生成結構：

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

當你需要一個保留來源範本根層級共用建置設定的小型主控台應用時，使用這個範本。

## `build` 範本

`build` 會建立獨立的 `<ProjectName>.Build` 專案，負責版本產生、編譯和 NuGet 封裝，並附帶一個簡單的主專案。

在 Windows 上使用 .NET 10 SDK 執行：

```powershell
zyc new MyCompany.Tools --template build
cd MyCompany.Tools
dotnet run --project MyCompany.Tools.Build/MyCompany.Tools.Build.csproj -c Release
```

在 `MyCompany.Tools.Build/BuildEnvironment.cs` 中設定套件版本。Build 專案會產生 `version.props`，編譯參與發佈的專案並將 NuGet 套件輸出至 `_bin/`，自身輸出放在 `_bin_build/`。產生的 README 說明了手動發佈工作流程和儲存庫變數 `NUGET_USER` 的設定方式。

## `wpf` 範本

`wpf` 會建立一個 `net10.0-windows` WPF 解決方案，其中包含以 Autofac 為基礎的應用程式啟動、設定註冊、Fody 屬性織入，以及對 `ZYC.CoreToolkit` 4.0.0 的參考。

```bash
zyc new MyCompany.Desktop --template wpf
```

生成結構：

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

當你需要一個保留來源範本既有 Autofac 與設定啟動邏輯的小型 WPF 應用時，使用這個範本。

## `modular` 範本

`modular` 會建立一個小型解決方案，包含 Entry 專案、模組實作專案與模組 Abstractions 專案。

```bash
zyc new MyCompany.Tools --template modular
```

生成結構：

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

當功能應該像真實框架模組一樣組織時使用它：公開常數在 Abstractions，模組提供帶路由的 Tab factory、主選單項目與模組入口。

## `zyc new` 選項

| 選項 | 說明 |
| --- | --- |
| `<ProjectName>` | 必填專案名。必須是有效的點分隔 C# 識別碼，例如 `Acme.Tools`。 |
| `--template`, `-t` | 專案範本。支援 `minimal`、`modular`、`console`、`build`、`wpf`、`react` 與 `vue`，預設 `minimal`。 |
| `--output`, `-o` | 輸出目錄。預設 `./<ProjectName>`。 |
| `--package-version` | `ZYC.Framework.Alpha` 套件版本。預設使用 CLI 產品版本。 |
| `--overwrite`, `-f` | 覆蓋既有檔案。不指定時，如果目標檔案已存在，生成會失敗。 |
| `--no-mutex-override` | 不寫入 `mutex-id.override`。預設情況下，`minimal`、`modular`、`react`、`vue` 會寫入專案名稱，讓應用程式使用自己的單一執行個體 mutex。其他範本沒有這個檔案。 |

包含常用選項的範例：

```bash
zyc new Acme.Tools --template modular --output ./Acme.Tools --package-version $(Version)
```

## 面向既有原始碼樹的 `new-module`

當儲存庫已經有 `src` 樹，且你想新增一組模組專案時，使用 `new-module`。

```bash
zyc new-module Reports --src-root ./src --slnx ./ZYC.Framework.slnx
```

該命令會建立：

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

`--slnx` 是可選項。提供它時，生成的專案會被加入解決方案檔案的 `/Modules/` 資料夾。相對 `--slnx` 路徑會從 `--src-root` 解析。

`new-module` 會正規化目標名。下面這些輸入都會生成同一個模組目標：

```bash
zyc new-module Reports --src-root ./src
zyc new-module ZYC.Framework.Modules.Reports --src-root ./src
zyc new-module ZYC.Framework.Modules.Reports.Abstractions --src-root ./src
```

## `new-module` 選項

| 選項 | 說明 |
| --- | --- |
| `<ModuleName>` | 位置參數形式的目標模組名。 |
| `--target`, `-t` | 目標模組名。請使用位置參數或此選項之一，不要提供衝突值。 |
| `--src-root`, `-s` | 可選原始碼根目錄，模組專案會建立在這裡；省略時預設為目前目錄。 |
| `--slnx` | 可選的 solution XML 檔案路徑。無需更新解決方案時省略。 |
| `--overwrite`, `-f` | 覆蓋既有檔案或模組目錄。不指定時，如果目標目錄已存在，生成會失敗。 |

## 範本 Token

專案範本會替換路徑與文字檔案中的這些 Token：

| Token | 值 |
| --- | --- |
| `__PROJECT_NAME__` | 完整專案名，例如 `MyCompany.Tools`。 |
| `__PROJECT_SHORT_NAME__` | 最後一個點分隔片段，例如 `Tools`。 |
| `__PROJECT_HOST__` | 用作 URI Host 的小寫短名稱，例如 `tools`。 |
| `__PROJECT_WEB_NAME__` | 小寫、以連字號分隔的完整名稱，用作 npm 套件名稱與 WebView2 虛擬主機，例如 `mycompany-tools`。 |
| `__V_ZYC_FRAMEWORK_ALPHA__` | 由 `--package-version` 或 CLI 產品版本決定的套件版本。 |

文字範本檔案會統一為 CRLF 換行，並以 UTF-8 with BOM 寫入。前端檔案（`package.json`、`tsconfig.json`、`.ts`、`.tsx`、`.vue`、`.html`、`.css`）由 Node.js 工具讀取，因此寫入時不帶 BOM。`mutex-id.override` 也和 Host 儲存時一樣，寫入時不帶 BOM。

## 如何選擇範本

| 情況 | 建議命令 |
| --- | --- |
| 你想最快得到一個只有一個 View 的 Host。 | `zyc new MyCompany.Tools` |
| 你想用 React 撰寫 Tab 介面。 | `zyc new MyCompany.Tools --template react` |
| 你想用 Vue 撰寫 Tab 介面。 | `zyc new MyCompany.Tools --template vue` |
| 你想建立一個引用 `ZYC.CoreToolkit` 的主控台應用。 | `zyc new MyCompany.Tools --template console` |
| 你需要獨立的編譯專案來管理版本、編譯和封裝。 | `zyc new MyCompany.Tools --template build` |
| 你想建立一個帶有 Autofac 與設定啟動邏輯的 WPF 應用程式。 | `zyc new MyCompany.Desktop --template wpf` |
| 你想為新應用建立模組化解決方案。 | `zyc new MyCompany.Tools --template modular` |
| 你正在向既有儲存庫新增模組。 | `zyc new-module Reports --src-root ./src` |
| 你需要把模組專案加入既有 `.slnx`。 | `zyc new-module Reports --src-root ./src --slnx ./ZYC.Framework.slnx` |

<!--doc-l10n:locale ko-->
# 프로젝트 템플릿

ZYC.Framework는 두 가지 일반적인 스캐폴딩 작업을 위한 `dotnet tool` 명령을 제공합니다. 새 Host 프로젝트 만들기와 기존 소스 트리에 새 모듈 추가입니다. 이 문서는 템플릿, 생성 구조, 명령 옵션을 설명합니다.

## 명령 범위

| 명령 | 목적 | 적합한 경우 |
| --- | --- | --- |
| `zyc new <ProjectName>` | 프로젝트 템플릿에서 외부 ZYC.Framework Host 프로젝트를 만듭니다. | 프레임워크 저장소 밖에서 새 앱이나 샘플을 시작할 때. |
| `zyc new-module <ModuleName> [--src-root <SourceRoot>]` | 기존 소스 트리 안에 모듈 구현 프로젝트와 대응하는 `*.Abstractions` 프로젝트를 만듭니다. | 기존 ZYC.Framework 스타일 저장소를 확장할 때. |

CLI를 .NET tool로 설치하거나 업데이트합니다.

```bash
dotnet tool install -g ZYC.Framework.CLI --version $(Version)
dotnet tool update -g ZYC.Framework.CLI --version $(Version)
```

명령을 확인합니다.

```bash
zyc --help
zyc new --help
zyc new-module --help
```

## `minimal` 템플릿

`minimal`은 `zyc new`의 기본 템플릿입니다. `ZYC.Framework.Alpha`를 참조하는 작은 WPF Host 프로젝트를 만들고, 하나의 WPF 뷰를 simple tab으로 등록합니다.

```bash
zyc new MyCompany.Tools
```

명시적으로 쓰면 다음과 같습니다.

```bash
zyc new MyCompany.Tools --template minimal
```

생성 구조:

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

`Directory.Build.props`는 공통 빌드 속성을 정의하고 빌드 출력을 `_bin/app/`에 둡니다. 따라서 Host의 `settings/`, `data/`, `logs/` 폴더는 `_bin/`에 만들어집니다. `Directory.Build.targets`는 `ZYC.Framework.Alpha` 버전을 지정하고, 패키지가 복원된 뒤에는 그 종속성 버전을 가져오므로 나중에 추가하는 `ZYC.CoreToolkit.*` 참조에서는 `Version`을 생략할 수 있습니다.

`mutex-id.override`에는 프로젝트 이름이 들어 있고 `_bin/settings/`로 복사됩니다. 이 파일 덕분에 앱이 자체 단일 인스턴스 mutex를 가지므로, 기본적으로 같은 mutex를 공유하는 다른 ZYC.Framework 기반 앱과 충돌하지 않습니다. 생성하지 않으려면 `--no-mutex-override`를 지정합니다.

하나의 단순한 WPF 뷰만 필요한 실행 가능한 Host를 가장 빠르게 만들고 싶을 때 사용합니다.

## `react` 템플릿

`react`는 `minimal`과 같은 단일 프로젝트 Host를 만들지만, 탭은 Vite와 TypeScript로 빌드한 React 프런트엔드를 표시하는 WebView2 뷰입니다. 프로젝트를 빌드하려면 Node.js 20.19 이상 또는 22.12 이상이 필요합니다.

```bash
zyc new MyCompany.Tools --template react
```

생성 구조:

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

- `ToolsView`는 `WebViewHostBase`를 상속하며, 빌드된 프런트엔드를 가상 호스트 `https://<web-name>.example/`에서 제공합니다. `<web-name>`은 `__PROJECT_WEB_NAME__` 값입니다. 예: `mycompany-tools`.
- 프로젝트를 빌드하면 `ClientApp/package.json`이 바뀌었을 때 `npm install`을, 프런트엔드 소스가 바뀌었을 때 `npm run build`를 실행한 뒤 `ClientApp/dist`를 출력 디렉터리의 `ClientApp/`으로 복사합니다. 이 단계를 건너뛰려면 `-p:SkipClientAppBuild=true`를 전달합니다.
- Debug 빌드에서는 `npm run dev`가 실행 중이면 뷰가 Vite 개발 서버 `http://localhost:5173`을 로드하므로, 다시 빌드하지 않아도 프런트엔드 변경이 반영됩니다.
- `ClientApp/src/webview.ts`는 페이지에서 C# 서비스를 타입 있게 호출하게 해 줍니다: `await hostService('GreetingService').greetAsync('React')`. `Services/IGreetingService.cs`에는 `[ExposeToWeb]`(와 `[ExposeToMCP]`)가 붙어 있고, 뷰의 `WebBridge`가 호출을 처리합니다. 빌드할 때마다 `ZYC.Framework.CLI.exe web-types`가 실행되어 `[ExposeToWeb]` 인터페이스로부터 `ClientApp/src/host-services.d.ts`를 다시 생성합니다.

탭 UI를 XAML 대신 React로 만들고 싶을 때 사용합니다.

## `vue` 템플릿

`vue`는 `react`와 같은 프로젝트를 만들지만, 프런트엔드는 단일 파일 컴포넌트를 사용하는 Vue 3 앱이며 Vite와 TypeScript로 빌드합니다. 프로젝트를 빌드하려면 Node.js 20.19 이상 또는 22.12 이상이 필요합니다.

```bash
zyc new MyCompany.Tools --template vue
```

생성 구조:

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

- C# Host, 프런트엔드 빌드 단계, Debug 빌드의 개발 서버 `http://localhost:5173`, 타입 있는 `hostService()` 호출은 `react`와 같은 방식으로 동작합니다. `npm run build`는 `vite build` 전에 `vue-tsc`로 타입 검사를 합니다. `vue-tsc`는 아직 TypeScript 7에서 동작하지 않으므로 이 템플릿은 TypeScript 6.x를 사용합니다.
- `ClientApp/src/vue-shims.d.ts`는 Visual Studio처럼 일반 TypeScript 언어 서비스를 사용하는 편집기가 `.vue` 가져오기를 해석할 수 있게 해 줍니다. 빌드에는 필요하지 않습니다.
- `hostService()`가 반환하는 객체는 `ref()`나 `reactive()`에 넣지 말고 일반 상수로 보관하세요.

탭 UI를 XAML 대신 Vue로 만들고 싶을 때 사용합니다.

## `console` 템플릿

`console`은 공유 빌드 속성과 `ZYC.CoreToolkit` 4.0.0을 참조하는 콘솔 프로젝트를 포함한 `net10.0` 콘솔 솔루션을 만듭니다.

```bash
zyc new MyCompany.Tools --template console
```

생성 구조:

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

원본 템플릿의 루트 수준 공유 빌드 구성을 유지하는 작은 콘솔 애플리케이션이 필요할 때 사용합니다.

## `build` 템플릿

`build`는 버전 생성, 컴파일 및 NuGet 패키징을 담당하는 독립적인 `<ProjectName>.Build` 프로젝트와 간단한 애플리케이션 프로젝트를 만듭니다.

Windows에서 .NET 10 SDK로 실행합니다:

```powershell
zyc new MyCompany.Tools --template build
cd MyCompany.Tools
dotnet run --project MyCompany.Tools.Build/MyCompany.Tools.Build.csproj -c Release
```

패키지 버전은 `MyCompany.Tools.Build/BuildEnvironment.cs`에서 설정합니다. 빌드 프로젝트는 `version.props`를 생성하고 배포 대상 프로젝트를 빌드하여 `_bin/`에 패키지를 만듭니다. 빌드 프로젝트 자체의 출력은 `_bin_build/`에 저장됩니다. 수동 게시 워크플로와 저장소 변수 `NUGET_USER`의 설정 방법은 생성된 README에 설명되어 있습니다.

## `wpf` 템플릿

`wpf`는 Autofac 기반 애플리케이션 시작, 설정 등록, Fody 속성 위빙 및 `ZYC.CoreToolkit` 4.0.0 참조를 포함한 `net10.0-windows` WPF 솔루션을 만듭니다.

```bash
zyc new MyCompany.Desktop --template wpf
```

생성 구조:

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

원본 템플릿의 기존 Autofac 및 설정 부트스트랩을 유지하는 작은 WPF 애플리케이션이 필요할 때 사용합니다.

## `modular` 템플릿

`modular`는 Entry 프로젝트, 모듈 구현 프로젝트, 모듈 Abstractions 프로젝트가 있는 작은 솔루션을 만듭니다.

```bash
zyc new MyCompany.Tools --template modular
```

생성 구조:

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

공개 상수는 Abstractions에 두고, 라우팅 탭 팩터리, 메인 메뉴 항목, 모듈 진입점을 갖춘 실제 프레임워크 모듈 형태가 필요할 때 사용합니다.

## `zyc new` 옵션

| 옵션 | 설명 |
| --- | --- |
| `<ProjectName>` | 필수 프로젝트 이름. `Acme.Tools`처럼 유효한 점 구분 C# 식별자여야 합니다. |
| `--template`, `-t` | 프로젝트 템플릿. 지원 값은 `minimal`, `modular`, `console`, `build`, `wpf`, `react`, `vue`입니다. 기본값은 `minimal`입니다. |
| `--output`, `-o` | 출력 디렉터리. 기본값은 `./<ProjectName>`입니다. |
| `--package-version` | `ZYC.Framework.Alpha` 패키지 버전. 기본값은 CLI 제품 버전입니다. |
| `--overwrite`, `-f` | 기존 파일을 덮어씁니다. 이 플래그가 없으면 대상 파일이 있을 때 생성이 실패합니다. |
| `--no-mutex-override` | `mutex-id.override`를 쓰지 않습니다. 기본적으로 `minimal`, `modular`, `react`, `vue`는 프로젝트 이름을 써서 앱이 자체 단일 인스턴스 mutex를 갖게 합니다. 다른 템플릿에는 이 파일이 없습니다. |

일반적인 옵션을 모두 지정한 예:

```bash
zyc new Acme.Tools --template modular --output ./Acme.Tools --package-version $(Version)
```

## 기존 소스 트리를 위한 `new-module`

저장소에 이미 `src` 트리가 있고 하나의 모듈 쌍을 추가하려면 `new-module`을 사용합니다.

```bash
zyc new-module Reports --src-root ./src --slnx ./ZYC.Framework.slnx
```

이 명령은 다음을 만듭니다.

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

`--slnx`는 선택 사항입니다. 제공하면 생성된 프로젝트가 솔루션 파일의 `/Modules/` 폴더 아래에 추가됩니다. 상대 `--slnx` 경로는 `--src-root`를 기준으로 해석됩니다.

`new-module`은 target 이름을 정규화합니다. 다음 입력은 모두 같은 모듈 target을 생성합니다.

```bash
zyc new-module Reports --src-root ./src
zyc new-module ZYC.Framework.Modules.Reports --src-root ./src
zyc new-module ZYC.Framework.Modules.Reports.Abstractions --src-root ./src
```

## `new-module` 옵션

| 옵션 | 설명 |
| --- | --- |
| `<ModuleName>` | 위치 인수 형태의 target 모듈 이름. |
| `--target`, `-t` | target 모듈 이름. 위치 값 또는 이 옵션 중 하나를 사용하고, 서로 다른 값을 동시에 지정하지 마세요. |
| `--src-root`, `-s` | 선택적 소스 루트. 모듈 프로젝트가 여기에 생성되며, 생략하면 현재 디렉터리를 사용합니다. |
| `--slnx` | 업데이트할 선택적 solution XML 파일. 솔루션 업데이트가 필요 없으면 생략합니다. |
| `--overwrite`, `-f` | 기존 파일 또는 모듈 디렉터리를 덮어씁니다. 이 플래그가 없으면 대상 디렉터리가 있을 때 생성이 실패합니다. |

## 템플릿 토큰

프로젝트 템플릿은 경로와 텍스트 파일에서 다음 토큰을 치환합니다.

| Token | 값 |
| --- | --- |
| `__PROJECT_NAME__` | 전체 프로젝트 이름. 예: `MyCompany.Tools`. |
| `__PROJECT_SHORT_NAME__` | 마지막 점 구분 세그먼트. 예: `Tools`. |
| `__PROJECT_HOST__` | URI host로 사용하는 소문자 짧은 이름. 예: `tools`. |
| `__PROJECT_WEB_NAME__` | npm 패키지 이름과 WebView2 가상 호스트로 사용하는, 하이픈으로 구분된 소문자 전체 이름. 예: `mycompany-tools`. |
| `__V_ZYC_FRAMEWORK_ALPHA__` | `--package-version` 또는 CLI 제품 버전으로 선택된 패키지 버전. |

텍스트 템플릿 파일은 CRLF 줄 끝으로 정규화되고 UTF-8 with BOM으로 작성됩니다. 프런트엔드 파일(`package.json`, `tsconfig.json`, `.ts`, `.tsx`, `.vue`, `.html`, `.css`)은 Node.js 도구가 읽기 때문에 BOM 없이 작성됩니다. `mutex-id.override`도 Host가 저장할 때와 같이 BOM 없이 작성됩니다.

## 템플릿 선택

| 상황 | 권장 명령 |
| --- | --- |
| 하나의 뷰가 있는 가장 빠른 Host가 필요합니다. | `zyc new MyCompany.Tools` |
| 탭 UI를 React로 만들고 싶습니다. | `zyc new MyCompany.Tools --template react` |
| 탭 UI를 Vue로 만들고 싶습니다. | `zyc new MyCompany.Tools --template vue` |
| `ZYC.CoreToolkit`을 참조하는 콘솔 애플리케이션이 필요합니다. | `zyc new MyCompany.Tools --template console` |
| 버전 관리, 컴파일 및 패키징을 위한 독립적인 빌드 프로젝트가 필요합니다. | `zyc new MyCompany.Tools --template build` |
| Autofac 및 설정 부트스트랩이 포함된 WPF 애플리케이션이 필요합니다. | `zyc new MyCompany.Desktop --template wpf` |
| 새 앱에 모듈 스타일 솔루션이 필요합니다. | `zyc new MyCompany.Tools --template modular` |
| 기존 저장소에 모듈을 추가합니다. | `zyc new-module Reports --src-root ./src` |
| 모듈 프로젝트를 기존 `.slnx`에 추가해야 합니다. | `zyc new-module Reports --src-root ./src --slnx ./ZYC.Framework.slnx` |

<!--doc-l10n:end-->
