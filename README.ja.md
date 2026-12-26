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


<b>.NET 10</b> と <b>WPF</b> で構築した、高性能・モジュール型・拡張可能なデスクトップ自動化フレームワーク。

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



## 📖  概要



**ZYC.Framework** は、**WPF** の表現力と **.NET 10** の最新機能を活かした、モダンなデスクトップ自動化ソリューションです。モジュール指向のアーキテクチャにより、複雑な自動化システムの開発をシンプルにします。




また、本プロジェクトは分散アプリケーションのオーケストレーションのために **.NET Aspire** を深く統合しています。さらに **Blazor** と **WebView2** を利用したハイブリッド構成にも対応しており、Web / ネイティブのどちらの技術スタックも柔軟に選択できます。


<p align="center">
  <a href="./docs/images/overview.png">
    <img src="./docs/images/overview.png" alt="TalkingClockResource.cs alongside the file browser and Aspire console logs" width="100%" />
  </a><br />
  ファイル一覧、C# コード、Aspire のリアルタイムログを 1 つのウィンドウで表示
</p>

---



## ✨  主な特長

- **モジュール型アーキテクチャ**：ビジネスロジックを疎結合化し、動的ロードや独立開発を支援します。
- **モダン UI**：WPF をベースに、**マルチワークスペース**（Multi-Workspace）および **マルチタブ**（Multi-Tab）をサポートします。
- **ハイブリッド開発**：
  - **WebView2** を統合し、モダンな Web アプリをデスクトップに埋め込み可能。
  - **Blazor** を統合し、Web コンポーネントとデスクトップ側ロジックをシームレスに再利用。
- **クラウドネイティブ対応**：**.NET Aspire** を内蔵し、サービス発見・ガバナンス・デプロイを簡素化します。
- **OpenAI Codex** のスレッドをプロジェクト別に管理し、WPF のネイティブタブでコマンド実行の承認やファイル差分の確認ができます。
- **エンタープライズ向け内蔵機能**：
  - **タスク管理**：タスクのスケジューリングとライフサイクル管理。
  - **例外処理**：グローバル例外の捕捉と診断のための仕組み。
  - **ローカライズ**：多言語対応のためのフレームワークを内蔵。

---



## 🤖 OpenAI Codex

このオプション機能はローカルの Codex CLI を使用します。**Codex → Home** でプロジェクトのフォルダーを選びます。Aspire のログを 1 行貼り付けて、出力元のコードへのリンクを Codex に依頼してみてください。回答のリンクからソースを開き、隣り合うワークスペースで会話と見比べられます。

[Codex 連携ガイド](docs/codex.ja.md)


---





## 🛠️  技術スタック

- **Runtime**: .NET 10 SDK
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Hybrid UI**: WebView2 + Blazor
- **Orchestration**: .NET Aspire
- **Architecture**: Modular Monolith / Plugin-based

---



## 🚀  クイックスタート


詳細な手順はこちら：


👉 **[クイックスタート (quick-start.ja.md)](docs/quick-start.ja.md)**


👉 **[デモ インストーラーをダウンロード](https://github.com/ZiYuCai1984/ZYC.Framework/releases/download/v1.6.9/ZYC.Framework.Setup.1.6.9.exe)**

### プロジェクト作成


推奨される開始方法はグローバル dotnet tool です。CLI をインストールまたは更新し、`zyc new` でホスト プロジェクトを作成します：

```bash
dotnet tool install --global ZYC.Framework.CLI --version 1.6.9
dotnet tool update --global ZYC.Framework.CLI --version 1.6.9
zyc new MyCompany.Tools --template minimal
```


手動で統合する場合は、コア パッケージを NuGet から直接追加することもできます：

```bash
dotnet add package ZYC.Framework.Alpha --version 1.6.9
```

---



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



---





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





---



## 📸  UI プレビュー

<table align="center">
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/move-tab.gif">
        <img src="./docs/images/move-tab.gif" alt="Moving the Hex Editor tab next to a PNG preview in another workspace" width="400" />
      </a><br />
      別のワークスペースにタブを移して PNG 画像とヘッダーを比較
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/blazor-host.png">
        <img src="./docs/images/blazor-host.png" alt="BlazorDemoView.xaml.cs alongside the embedded login page" width="400" />
      </a><br />
      WPF のタブに Blazor ページを埋め込む
    </td>
  </tr>
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/modules.png">
        <img src="./docs/images/modules.png" alt="Local Modules showing the Aspire dependencies of Mock and Translator" width="400" />
      </a><br />
      Aspire に依存するモジュールを確認
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/aspire-dashboard.gif">
        <img src="./docs/images/aspire-dashboard.gif" alt="Opening the TalkingClock console logs in the Aspire dashboard" width="400" />
      </a><br />
      Aspire のリソース一覧からリアルタイムログを開く
    </td>
  </tr>
  <tr>
    <td align="center" valign="top">
      <a href="./docs/images/taskmanager.gif">
        <img src="./docs/images/taskmanager.gif" alt="One counting task pauses and resumes while others keep running" width="400" />
      </a><br />
      タスクマネージャーでタスクを一時停止して再開
    </td>
    <td align="center" valign="top">
      <a href="./docs/images/mcp-inspector.png">
        <img src="./docs/images/mcp-inspector.png" alt="MCP Inspector showing the language resources returned by LanguageManager" width="400" />
      </a><br />
      MCP Inspector で言語リソースを取得
    </td>
  </tr>
</table>

---



## 📄  ライセンス


本プロジェクトは [MIT License](LICENSE) のもとで公開されています。

---



## 💖  謝辞


本プロジェクトは以下の OSS を利用し、また一部実装を参考にしています：

* [MahApps.Metro](https://github.com/MahApps/MahApps.Metro): UI フレームワーク。
* [MdXaml](https://github.com/whistyun/MdXaml): Markdown 表示。
* [titanium-web-proxy](https://github.com/justcoding121/titanium-web-proxy): プロキシのコア。
* [EasyWindowsTerminalControl](https://github.com/mitchcapper/EasyWindowsTerminalControl): ターミナル統合。
* [WPFHexaEditor](https://github.com/abbaye/WpfHexEditorIDE): 16 進エディター コントロール。
* [ZYC.Codex.Protocol](https://github.com/ZiYuCai1984/ZYC.Codex.Protocol): Codex app-server プロトコルの C# 型定義。

> ライセンスおよび著作権は各プロジェクトの作者に帰属します。
> 本リポジトリは各ライセンス条項に従って利用・参照しています。

---



## 🤝  コントリビューション


Issue / Pull Request は歓迎です。改善提案やバグ報告があれば、お気軽に Issue を立ててください。
