<p align="center">
  <a href="./extension-points.md">English</a> |
  <a href="./extension-points.ja.md">日本語</a> |
  <a href="./extension-points.zh-CN.md">简体中文</a> |
  <a href="./extension-points.zh-TW.md">繁體中文</a> |
  <a href="./extension-points.ko.md">한국어</a> |
</p>

<!--doc-l10n:begin extension-points-content-->
# Extension Points

ZYC.Framework extensions are mostly registered through modules and Autofac. A module loads with the host, registers services or UI contributions, and then the shell composes menus, tabs, workspace operations, status bar items, taskbar menu items, drag/drop actions, and Aspire resources from those registrations.

## Extension Point Map

| Extension point | Register from | Runtime consumer |
| --- | --- | --- |
| Module lifecycle | `ModuleBase.RegisterAsync`, `LoadAsync`, `AfterLoadedAsync` | Host startup and module loader. |
| URI tabs | `ITabItemFactoryManager.RegisterFactory<T>()` | `TabManager.InternalNavigateAsync(...)`. |
| Simple view tabs | `ISimpleTabItemFactoryManager.Register(...)` | Built-in `SimpleTabItemFactory`. |
| Main menu | `IMainMenuManager`, `IMainMenuItemsProvider` | `MainMenuManager` and main menu views. |
| Window title | `IWindowTitleManager`, `IWindowTitleExtendManager` | `WindowTitleView`. |
| Workspace menu | `IWorkspaceMenuManager` | `WorkspaceMenuView`. |
| Workspace context menu manager | `IWorkspaceContextMenuManager` | Manager exists and sorts items; use it when wiring a context-menu surface. |
| Tab header context menu | `ITabItemHeaderContextMenuItemView` | `TabItemHeaderContextMenuItemsResolver`. |
| Status bar | `IStatusBarManager`, `IStatusBarItemsProvider` | `StatusBarManager`. |
| Taskbar menu | `ITaskbarMenuManager` | `TaskbarContextMenu`. |
| Config/state | `IConfig`, `IState` | `ModuleTools.RegisterAllFromAssembly(...)`. |
| Business data | `IDataFileManager` | The module's own store; the host writes pending changes at exit. |
| Events | `IEventAggregator` | Runtime publish/subscribe bus. |
| Toasts | `IToastManager`, `IToast` | Toast popup host. |
| Drag/drop | `IDropActionProvider` | `DropOrchestrator`. |
| Aspire resources | `IExtensionResourcesProvider` | `AspireService.Build(...)`. |
| CLI options | `ModuleBase.RegisterCommandLineOption(...)` | `ZYC.Framework.CLI` root command. |

## Module Lifecycle

Use the module lifecycle to decide where each registration belongs:

| Method | Use for |
| --- | --- |
| `RegisterAsync(ContainerBuilder builder)` | Autofac registrations that must exist before the container is built. |
| `LoadAsync(ILifetimeScope lifetimeScope)` | Runtime contributions such as tab factories, menu items, status bar providers, and Aspire resource registration. |
| `AfterLoadedAsync(ILifetimeScope lifetimeScope)` | Cross-module work that needs all modules to already be loaded. |
| `RegisterCommandLineOption(...)` | CLI flags owned by the module. |

Most UI modules only need `LoadAsync`.

## URI Tabs

URI tabs are the primary way to expose a feature surface. Register an `ITabItemFactory`, usually by using the helper on `ILifetimeScope`:

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.RegisterTabItemFactory<ReportsTabItemFactory>();
    return Task.CompletedTask;
}
```

Use `TabItemRouteAttribute` when the route can be described by URI parts. Override `CheckUriMatchedAsync` when the decision needs a service, file type check, or more complex policy.

Use `RegisterSimpleTabItemFactory(...)` only for the small single-view case where a `UserControl` can be opened without a dedicated route model.

## Main Menu

The root menu contains built-in providers for File, View, Tools, Extensions, and About. Module menu items normally register under one of those providers:

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.RegisterExtensionsMainMenuItem<ReportsMainMenuItem>();
    return Task.CompletedTask;
}
```

Menu ordering uses `Anchor` first and `Priority` inside the anchor group. `MainMenuManager` inserts separators between anchor groups and sorts sub-items recursively.

Create a module-owned `IMainMenuItemsProvider` only when the module needs a parent menu with multiple child commands. For one command, register an `IMainMenuItem` under an existing provider.

## Window Title

Use `IWindowTitleManager` for compact command-style title-bar buttons and `IWindowTitleExtendManager` for richer title-bar content. Extension items implement `IWindowTitleExtendItem` and return the view object that should be displayed in the title bar. Override `Order` to position an item: lower values appear further left, and items with equal values keep their registration order.

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IWindowTitleExtendManager>()
        .RegisterItem<ReportsWindowTitleItem>();

    return Task.CompletedTask;
}
```

Use this surface for module-owned status or account controls that must stay visible near the window chrome. Use quick bar items for user-favorited shortcuts instead of module-owned title-bar UI.

## Workspace Menus

Use `IWorkspaceMenuManager` for commands that should appear in the visible workspace drop-down beside the workspace index:

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IWorkspaceMenuManager>()
        .RegisterItem<ReportsWorkspaceMenuItem>();

    return Task.CompletedTask;
}
```

`IWorkspaceMenuItem` supports `Title`, `Command`, `SubItems`, `Icon`, `Anchor`, `Priority`, and `Localization`. The visible `WorkspaceMenuView` currently reads `IWorkspaceMenuManager.GetItems()`.

`IWorkspaceContextMenuManager` is a separate manager that sorts items by `Anchor` and `Priority` recursively. Do not assume its items are visible unless a context-menu view has been wired to it.

## Tab Header Context Menu

Tab header menu items are WPF menu item views registered as `ITabItemHeaderContextMenuItemView`:

```csharp
[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class ReportsTabHeaderMenuItem
{
    public ReportsTabHeaderMenuItem(ITabItemInstance tabItemInstance)
        : base(tabItemInstance)
    {
        InitializeComponent();
    }

    public override int Order => TabItemHeaderContextMenuItemOrder.Close + 5;
}
```

The XAML root of such an item is `TabItemHeaderContextMenuItemBase` (`ZYC.Framework.Core.MenuItems`). `TabItemHeaderContextMenuItemsResolver` resolves all registered views every time a tab header context menu opens, passes the current `ITabItemInstance` to their constructors, and orders them by `Order`. The base class exposes the tab as `TabItemInstance` and uses it as the default `CommandParameter`, so a command item only needs `Header` and `Command` in XAML. Use `TabItemHeaderContextMenuItemOrder` to place an item relative to the built-in ones.

## Status Bar

A status bar extension contributes an `IStatusBarItemsProvider`; the provider returns one or more `IStatusBarItem` instances. `StatusBarManager` aggregates all registered providers and orders items by `Order`.

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IStatusBarManager>()
        .RegisterStatusBarItemsProvider<ReportsStatusBarItemsProvider>();

    return Task.CompletedTask;
}
```

Each item chooses its side with `StatusBarSection.Left` or `StatusBarSection.Right`.

## Taskbar Menu

Taskbar menu items implement `ITaskbarMenuItem` and are registered with `ITaskbarMenuManager`:

```csharp
lifetimeScope.Resolve<ITaskbarMenuManager>()
    .RegisterMenuItem(lifetimeScope.Resolve<ReportsTaskbarMenuItem>());
```

The taskbar menu groups by `Info.Anchor`, orders by `Info.Priority`, and recursively sorts sub-items. Use this surface for tray/window-level commands, not for feature navigation that belongs in the main menu. Use `TaskbarMenuPriority` to place an item relative to the built-in ones.

## Config and State

Any concrete type implementing `IConfig` or `IState` is loaded from the settings directory during module assembly registration and registered into Autofac. Use this for small JSON-serializable settings and state.

Guidelines:

- Put user-editable options in `IConfig`.
- Put runtime persistence in `IState`.
- Keep the type small and version-tolerant.
- Do not use config/state as a large business data store; use the business data files described below.

### Observing Property Changes

`ZYC.Framework.Core.ReactiveExtensions.ObserveProperty<T>(propertyName)` returns `IObservable<T>` and emits the `PropertyChanged` event sender when the property name matches exactly. `ObserveAnyChange<T>()` emits the sender for every property change on `IPersistedData`. Both require `INotifyPropertyChanged`; use `ObserveOnUI()` before updating WPF controls and dispose subscriptions with the owning view.

Starting with 1.5.0, `ObserveProperty<T>` returns `IObservable<T>` instead of `IObservable<System.Reactive.Unit>`. Rebuild dependent modules and update explicitly typed observers or pipelines. Append `.Select(_ => System.Reactive.Unit.Default)` if a downstream API still requires a `Unit` stream.

## Business Data

Content that users create, such as libraries, documents, and histories, belongs in data files rather than config or state. The host registers `IDataFileManager` (namespace `ZYC.Framework.Core`) as a singleton; it opens JSON files under `IAppContext.GetDataDirectory()` and writes their pending changes when the app exits.

| | Config/state | Data files |
| --- | --- | --- |
| Folder | `settings/` | `data/<Module>/` |
| Read | At startup, for every type | On first use of each file |
| Saved | At exit, or by `SaveAllConfig()` / `SaveAllState()` | After changes, at once or after `SaveDelay`; pending changes at exit |
| Count | One instance per type | Any number, such as one file per document |
| Reset All | Returns them to defaults | Never touches them |

| `IDataFileManager` member | Use for |
| --- | --- |
| `GetDirectory(Type owner)` | The module's folder: `data/` plus the module name from the owner's assembly, so `ZYC.Framework.Modules.Notes` and `ZYC.Framework.Modules.Notes.Abstractions` both map to `data/Notes/`. Other assembly names are used as they are. The folder is created by the first write. |
| `OpenJsonFile<T>(options)` | One JSON file, such as a library index or a history. |
| `OpenJsonFileSet<TKey, T>(optionsOf, comparer)` | One JSON file per key, such as one per document. `Get(key)` opens a file on first use; `Close(key)` writes it and forgets it. |
| `FlushAll()` | Writes every opened file. The host calls it on exit, so modules rarely need it. |

`JsonFile<T>`, `JsonFileSet<TKey, T>`, `JsonFileOptions<T>`, and `BlobFolder` come from `ZYC.CoreToolkit.Extensions.Persistence`, which `ZYC.Framework.Core` already references. The main `JsonFileOptions<T>` properties:

| Property | Meaning |
| --- | --- |
| `Path` | Required. The file, usually under `GetDirectory(...)`. |
| `TypeInfo` | Metadata from a source-generated `JsonSerializerContext`. Preferred: JSON names stay fixed even under obfuscation. When null, `SerializerOptions` is used. |
| `CreateDefault` | The value when there is no file or the file is not a valid `T`. Null means a new `T`. |
| `Validate` | Checks a value just read; anything it throws makes the file count as unreadable. |
| `SaveDelay` | Zero writes after every change; otherwise a write waits until changes pause for this long. |
| `OwnerContext` | Null: the file guards its value with its own lock; use `ReadAsync`, `UpdateAsync`, and `SetAsync`, and do not call into the same file from their callbacks. Set, usually to the UI context: the value belongs to that thread; use `LoadAsync`, `Value`, `Set`, and `MarkChanged` there. |
| `OnError` | Receives errors that cannot be thrown to a caller. When it is null, files opened through `IDataFileManager` log them. |

Writes are atomic: the content is written to a temporary file and then moved into place. A file that exists but is not a valid `T` is renamed to `<file>.corrupt-<timestamp>` and the default is used; a file that cannot be read at all, for example because it is locked, throws instead, so a later save cannot overwrite data that may be fine.

For content too large for JSON, such as images or audio, create a `BlobFolder` on a subfolder of `GetDirectory(...)`. It stores one `{id}{extension}` file per id and writes each one at once, so it is not part of `FlushAll()`.

See [Module Development](module-development.md) for a store that uses these APIs.

## Events and Toasts

Use `IEventAggregator` for decoupled runtime notifications:

```csharp
lifetimeScope.PublishEvent(new ReportsChangedEvent());
lifetimeScope.SubscribeEvent<ReportsChangedEvent>(OnReportsChanged, onUiThread: true);
```

Use `IToastManager` for user-facing transient feedback:

```csharp
toastManager.PromptMessage(ToastMessage.Info("Report exported.", localization: false));
toastManager.PromptException(exception);
```

Events are for coordination. Toasts are for visible feedback. Avoid using toast messages as control flow.

## Drag and Drop

Drag/drop actions are contributed through `IDropActionProvider`. The orchestrator asks every provider for compatible `DropAction` items, filters by `CanRun()`, de-duplicates by `Id`, and then either executes the default action or shows a picker.

Use this extension point when a module wants to handle dropped files, paths, or tab payloads in a workspace-aware way. The `DropContext` includes the target object, workspace id, modifier keys, screen point, and cancellation token.

## Aspire Resources

Aspire extension modules register `IExtensionResourcesProvider`. `AspireService.Build(...)` resolves all providers and calls `ConfigureResources(builder)` on each one.

For command-line child services, register through `ICommandlineResourcesProvider`:

```csharp
lifetimeScope.Resolve<ICommandlineResourcesProvider>()
    .Register(new CommandlineServiceOptions
    {
        Name = "reports-worker",
        WorkDirectory = workerDirectory,
        Command = "dotnet run"
    });
```

Use this for sidecar services that should be launched by the Aspire host instead of by a large in-app UI.

## CLI Options

The CLI loads modules and calls `RegisterCommandLineOption(container, optionRegister)` before finalizing the root command. Use this when the module needs its own command-line switch.

For full scaffolding commands, use explicit subcommands such as the built-in `zyc new` and `zyc new-module` pattern instead of overloading unrelated flags.

## Choosing the Right Surface

| Goal | Use |
| --- | --- |
| Open a feature view | URI + `ITabItemFactory` |
| Add one top-level app command | Existing main menu provider |
| Add several commands under one module parent | Module-owned `IMainMenuItemsProvider` |
| Add a workspace operation | `IWorkspaceMenuManager` |
| Add a tab header action | `ITabItemHeaderContextMenuItemView` |
| Show lightweight runtime status | Status bar provider |
| Add tray/window command | `ITaskbarMenuManager` |
| Persist small settings or state | `IConfig` / `IState` |
| Persist content users create | `IDataFileManager` |
| Coordinate runtime behavior | `IEventAggregator` |
| Show user feedback | `IToastManager` |
| Add dropped-file behavior | `IDropActionProvider` |
| Launch a sidecar service | Aspire resource provider |

<!--doc-l10n:locale ja-->
# 拡張ポイント

ZYC.Framework の拡張は、主にモジュールと Autofac を通して登録されます。モジュールは Host と一緒にロードされ、サービスや UI コントリビューションを登録します。その後 Shell は、メニュー、タブ、ワークスペース操作、ステータスバー項目、タスクバー メニュー項目、ドラッグ&ドロップ操作、Aspire リソースをそれらの登録から構成します。

## 拡張ポイント一覧

| 拡張ポイント | 登録元 | 実行時の利用側 |
| --- | --- | --- |
| モジュール ライフサイクル | `ModuleBase.RegisterAsync`, `LoadAsync`, `AfterLoadedAsync` | Host startup と module loader。 |
| URI タブ | `ITabItemFactoryManager.RegisterFactory<T>()` | `TabManager.InternalNavigateAsync(...)`。 |
| Simple view tabs | `ISimpleTabItemFactoryManager.Register(...)` | 組み込み `SimpleTabItemFactory`。 |
| メインメニュー | `IMainMenuManager`, `IMainMenuItemsProvider` | `MainMenuManager` とメインメニュー View。 |
| ウィンドウ タイトル | `IWindowTitleManager`, `IWindowTitleExtendManager` | `WindowTitleView`。 |
| ワークスペース メニュー | `IWorkspaceMenuManager` | `WorkspaceMenuView`。 |
| ワークスペース コンテキストメニュー manager | `IWorkspaceContextMenuManager` | Manager は存在し、項目をソートします。コンテキストメニュー面を接続するときに使います。 |
| タブ ヘッダー コンテキストメニュー | `ITabItemHeaderContextMenuItemView` | `TabItemHeaderContextMenuItemsResolver`。 |
| ステータスバー | `IStatusBarManager`, `IStatusBarItemsProvider` | `StatusBarManager`。 |
| タスクバー メニュー | `ITaskbarMenuManager` | `TaskbarContextMenu`。 |
| 設定/状態 | `IConfig`, `IState` | `ModuleTools.RegisterAllFromAssembly(...)`。 |
| 業務データ | `IDataFileManager` | モジュール自身のストア。未保存の変更は Host が終了時に書き込む。 |
| イベント | `IEventAggregator` | 実行時 publish/subscribe bus。 |
| Toast | `IToastManager`, `IToast` | Toast popup host。 |
| Drag/drop | `IDropActionProvider` | `DropOrchestrator`。 |
| Aspire resources | `IExtensionResourcesProvider` | `AspireService.Build(...)`。 |
| CLI options | `ModuleBase.RegisterCommandLineOption(...)` | `ZYC.Framework.CLI` root command。 |

## モジュール ライフサイクル

各登録をどこに置くかは、モジュール ライフサイクルで決めます。

| メソッド | 用途 |
| --- | --- |
| `RegisterAsync(ContainerBuilder builder)` | コンテナー構築前に必要な Autofac 登録。 |
| `LoadAsync(ILifetimeScope lifetimeScope)` | タブ ファクトリ、メニュー項目、ステータスバー provider、Aspire resource 登録などの実行時コントリビューション。 |
| `AfterLoadedAsync(ILifetimeScope lifetimeScope)` | すべてのモジュールがロードされた後に必要なクロスモジュール処理。 |
| `RegisterCommandLineOption(...)` | モジュールが所有する CLI フラグ。 |

多くの UI モジュールでは `LoadAsync` だけで十分です。

## URI タブ

URI タブは機能面を公開する主要な方法です。`ITabItemFactory` を登録します。通常は `ILifetimeScope` のヘルパーを使います。

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.RegisterTabItemFactory<ReportsTabItemFactory>();
    return Task.CompletedTask;
}
```

ルートを URI 部品で表せる場合は `TabItemRouteAttribute` を使います。サービス、ファイル種別判定、より複雑なポリシーが必要な場合は `CheckUriMatchedAsync` をオーバーライドします。

専用のルート モデルを持たず、1 つの `UserControl` を開くだけの小さなケースでは `RegisterSimpleTabItemFactory(...)` を使います。

## メインメニュー

root メニューには File、View、Tools、Extensions、About の組み込み provider があります。モジュール メニュー項目は通常、そのどれかへ登録します。

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.RegisterExtensionsMainMenuItem<ReportsMainMenuItem>();
    return Task.CompletedTask;
}
```

メニュー順はまず `Anchor`、同じ anchor 内で `Priority` によって決まります。`MainMenuManager` は anchor グループ間にセパレーターを挿入し、子項目も再帰的にソートします。

複数の子コマンドを持つ親メニューが必要な場合だけ、モジュール専用の `IMainMenuItemsProvider` を作ります。1 つのコマンドなら、既存 provider に `IMainMenuItem` を登録します。

## ウィンドウ タイトル

コンパクトな command-style title-bar buttons には `IWindowTitleManager`、よりリッチな title-bar content には `IWindowTitleExtendManager` を使います。Extension item は `IWindowTitleExtendItem` を実装し、タイトルバーに表示する view object を返します。`Order` を override すると位置を指定できます。値が小さいほど左に表示され、同じ値の item は登録順を保ちます。

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IWindowTitleExtendManager>()
        .RegisterItem<ReportsWindowTitleItem>();

    return Task.CompletedTask;
}
```

この surface は、window chrome の近くに常時表示したい module-owned status や account controls に使います。ユーザーが選ぶ shortcuts には、module-owned title-bar UI ではなく quick bar items を使います。

## ワークスペース メニュー

ワークスペース番号の横にある表示中のドロップダウンへコマンドを出す場合は `IWorkspaceMenuManager` を使います。

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IWorkspaceMenuManager>()
        .RegisterItem<ReportsWorkspaceMenuItem>();

    return Task.CompletedTask;
}
```

`IWorkspaceMenuItem` は `Title`、`Command`、`SubItems`、`Icon`、`Anchor`、`Priority`、`Localization` を持ちます。現在の `WorkspaceMenuView` は `IWorkspaceMenuManager.GetItems()` を読みます。

`IWorkspaceContextMenuManager` は別の manager で、`Anchor` と `Priority` による再帰ソートを行います。コンテキストメニュー View が接続されていない限り、その項目が表示されるとは扱わないでください。

## タブ ヘッダー コンテキストメニュー

タブ ヘッダー メニュー項目は `ITabItemHeaderContextMenuItemView` として登録される WPF メニュー項目 View です。

```csharp
[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class ReportsTabHeaderMenuItem
{
    public ReportsTabHeaderMenuItem(ITabItemInstance tabItemInstance)
        : base(tabItemInstance)
    {
        InitializeComponent();
    }

    public override int Order => TabItemHeaderContextMenuItemOrder.Close + 5;
}
```

このような項目の XAML ルートは `TabItemHeaderContextMenuItemBase`（`ZYC.Framework.Core.MenuItems`）です。`TabItemHeaderContextMenuItemsResolver` はタブ ヘッダーのコンテキストメニューが開くたびに登録済み View をすべて解決し、現在の `ITabItemInstance` をコンストラクターに渡して `Order` で並べます。基底クラスはそのタブを `TabItemInstance` として公開し、既定の `CommandParameter` にも使うため、コマンド項目は XAML で `Header` と `Command` を指定するだけで済みます。組み込み項目との相対位置は `TabItemHeaderContextMenuItemOrder` で指定します。

## ステータスバー

ステータスバー拡張は `IStatusBarItemsProvider` を提供します。Provider は 1 つ以上の `IStatusBarItem` を返します。`StatusBarManager` は登録済み provider を集約し、`Order` で並べます。

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IStatusBarManager>()
        .RegisterStatusBarItemsProvider<ReportsStatusBarItemsProvider>();

    return Task.CompletedTask;
}
```

各 item は `StatusBarSection.Left` または `StatusBarSection.Right` で表示側を選びます。

## タスクバー メニュー

タスクバー メニュー項目は `ITaskbarMenuItem` を実装し、`ITaskbarMenuManager` に登録します。

```csharp
lifetimeScope.Resolve<ITaskbarMenuManager>()
    .RegisterMenuItem(lifetimeScope.Resolve<ReportsTaskbarMenuItem>());
```

タスクバー メニューは `Info.Anchor` でグループ化し、`Info.Priority` で並べ、子項目も再帰的にソートします。この面は tray/window レベルのコマンドに使い、機能ナビゲーションはメインメニューへ置きます。組み込み項目との相対位置は `TaskbarMenuPriority` で指定します。

## 設定と状態

`IConfig` または `IState` を実装する具象型は、モジュール アセンブリ登録時に settings ディレクトリから読み込まれ、Autofac に登録されます。小さな JSON シリアライズ可能な設定と状態に使います。

ガイドライン:

- ユーザーが編集するオプションは `IConfig` に置く。
- 実行時の永続化は `IState` に置く。
- 型は小さく、バージョン変更に強くする。
- config/state を大きな業務データ ストアとして使わない。代わりに下の業務データ ファイルを使う。

### プロパティ変更の監視

`ZYC.Framework.Core.ReactiveExtensions.ObserveProperty<T>(propertyName)` は `IObservable<T>` を返し、プロパティ名が完全一致したときに `PropertyChanged` イベントの送信元を通知します。`ObserveAnyChange<T>()` は `IPersistedData` のすべてのプロパティ変更で送信元を通知します。どちらも `INotifyPropertyChanged` が必要です。WPF コントロールの更新前に `ObserveOnUI()` を使い、View の破棄時に購読も破棄してください。

1.5.0 から `ObserveProperty<T>` の戻り値は `IObservable<System.Reactive.Unit>` から `IObservable<T>` に変わりました。依存モジュールを再ビルドし、型を明示したオブザーバーや処理を更新してください。後続の API が `Unit` を必要とする場合は、`.Select(_ => System.Reactive.Unit.Default)` を追加します。

## 業務データ

ライブラリ、ドキュメント、履歴など、ユーザーが作成するコンテンツは config や state ではなくデータ ファイルに保存します。Host は `IDataFileManager` (名前空間 `ZYC.Framework.Core`) をシングルトンとして登録します。これは `IAppContext.GetDataDirectory()` 配下の JSON ファイルを開き、アプリ終了時に未保存の変更を書き込みます。

| | Config/state | データ ファイル |
| --- | --- | --- |
| フォルダー | `settings/` | `data/<Module>/` |
| 読み込み | 起動時にすべての型 | 各ファイルの初回使用時 |
| 保存 | 終了時、または `SaveAllConfig()` / `SaveAllState()` | 変更後 (即時または `SaveDelay` 後)、終了時に未保存の変更 |
| 数 | 型ごとに 1 インスタンス | 任意の数 (ドキュメントごとに 1 ファイルなど) |
| Reset All | 既定値に戻る | 一切変更しない |

| `IDataFileManager` メンバー | 用途 |
| --- | --- |
| `GetDirectory(Type owner)` | モジュールのフォルダー。`data/` に owner のアセンブリから得たモジュール名を加えたもので、`ZYC.Framework.Modules.Notes` と `ZYC.Framework.Modules.Notes.Abstractions` はどちらも `data/Notes/` になります。それ以外のアセンブリ名はそのまま使われます。フォルダーは最初の書き込みで作成されます。 |
| `OpenJsonFile<T>(options)` | ライブラリのインデックスや履歴など、1 つの JSON ファイル。 |
| `OpenJsonFileSet<TKey, T>(optionsOf, comparer)` | ドキュメントごとなど、キーごとに 1 つの JSON ファイル。`Get(key)` は初回使用時にファイルを開き、`Close(key)` は書き込んでから解放します。 |
| `FlushAll()` | 開いたすべてのファイルを書き込みます。Host が終了時に呼ぶため、モジュールから呼ぶ必要はほとんどありません。 |

`JsonFile<T>`、`JsonFileSet<TKey, T>`、`JsonFileOptions<T>`、`BlobFolder` は `ZYC.CoreToolkit.Extensions.Persistence` にあり、`ZYC.Framework.Core` が参照済みです。主な `JsonFileOptions<T>` プロパティ:

| プロパティ | 意味 |
| --- | --- |
| `Path` | 必須。ファイルのパスで、通常は `GetDirectory(...)` 配下。 |
| `TypeInfo` | ソース生成された `JsonSerializerContext` のメタデータ。難読化しても JSON 名が変わらないため推奨。null の場合は `SerializerOptions` を使います。 |
| `CreateDefault` | ファイルがない、または有効な `T` でないときの値。null なら新しい `T`。 |
| `Validate` | 読み込んだ直後の値を検証します。ここで例外が出るとファイルは読めないものとして扱われます。 |
| `SaveDelay` | 0 なら変更のたびに書き込みます。それ以外は変更がこの時間止まるまで書き込みを待ちます。 |
| `OwnerContext` | null: ファイルが自身のロックで値を守ります。`ReadAsync`、`UpdateAsync`、`SetAsync` を使い、そのコールバックから同じファイルを呼ばないでください。設定した場合 (通常は UI コンテキスト): 値はそのスレッドのものになり、そのスレッドで `LoadAsync`、`Value`、`Set`、`MarkChanged` を使います。 |
| `OnError` | 呼び出し元へ throw できないエラーを受け取ります。null の場合、`IDataFileManager` で開いたファイルはログに記録します。 |

書き込みはアトミックです。内容を一時ファイルに書いてから所定の場所へ移動します。存在するが有効な `T` でないファイルは `<file>.corrupt-<timestamp>` に名前変更され、既定値が使われます。ロックされているなど、まったく読めないファイルは代わりに例外を投げるため、問題のないかもしれないデータを後の保存で上書きすることはありません。

画像や音声など JSON に向かない大きなコンテンツには、`GetDirectory(...)` のサブフォルダーに `BlobFolder` を作ります。ID ごとに `{id}{extension}` ファイルを 1 つ保存し、その場で書き込むため、`FlushAll()` の対象ではありません。

これらの API を使うストアの例は [モジュール開発](module-development.md) を参照してください。

## イベントと Toast

疎結合な実行時通知には `IEventAggregator` を使います。

```csharp
lifetimeScope.PublishEvent(new ReportsChangedEvent());
lifetimeScope.SubscribeEvent<ReportsChangedEvent>(OnReportsChanged, onUiThread: true);
```

ユーザー向けの一時的なフィードバックには `IToastManager` を使います。

```csharp
toastManager.PromptMessage(ToastMessage.Info("Report exported.", localization: false));
toastManager.PromptException(exception);
```

イベントは調整用、Toast は表示フィードバック用です。Toast メッセージを制御フローとして使わないでください。

## Drag and Drop

Drag/drop 操作は `IDropActionProvider` から提供します。Orchestrator はすべての provider に対応する `DropAction` を問い合わせ、`CanRun()` で絞り込み、`Id` で重複排除し、既定アクションを実行するか picker を表示します。

モジュールが workspace-aware な形でドロップされたファイル、パス、タブ payload を処理したい場合に使います。`DropContext` には target object、workspace id、modifier keys、screen point、cancellation token が含まれます。

## Aspire Resources

Aspire 拡張モジュールは `IExtensionResourcesProvider` を登録します。`AspireService.Build(...)` はすべての provider を解決し、それぞれの `ConfigureResources(builder)` を呼びます。

コマンドライン子サービスでは `ICommandlineResourcesProvider` から登録します。

```csharp
lifetimeScope.Resolve<ICommandlineResourcesProvider>()
    .Register(new CommandlineServiceOptions
    {
        Name = "reports-worker",
        WorkDirectory = workerDirectory,
        Command = "dotnet run"
    });
```

大きなアプリ内 UI ではなく、Aspire Host に起動させる sidecar service に使います。

## CLI オプション

CLI はモジュールをロードし、root command を確定する前に `RegisterCommandLineOption(container, optionRegister)` を呼びます。モジュールが自分の command-line switch を必要とするときに使います。

完全なスキャフォールド コマンドでは、無関係なフラグに詰め込まず、組み込みの `zyc new` / `zyc new-module` のような明示的 subcommand を使います。

## 選択ガイド

| 目的 | 使うもの |
| --- | --- |
| 機能 View を開く | URI + `ITabItemFactory` |
| アプリ コマンドを 1 つ追加する | 既存 main menu provider |
| 1 つの親の下に複数コマンドを追加する | モジュール専用 `IMainMenuItemsProvider` |
| ワークスペース操作を追加する | `IWorkspaceMenuManager` |
| タブ ヘッダー操作を追加する | `ITabItemHeaderContextMenuItemView` |
| 軽量な実行時状態を表示する | Status bar provider |
| Tray/window コマンドを追加する | `ITaskbarMenuManager` |
| 小さな設定や状態を永続化する | `IConfig` / `IState` |
| ユーザーが作成したコンテンツを永続化する | `IDataFileManager` |
| 実行時動作を調整する | `IEventAggregator` |
| ユーザーへフィードバックを出す | `IToastManager` |
| ドロップ ファイル動作を追加する | `IDropActionProvider` |
| sidecar service を起動する | Aspire resource provider |

<!--doc-l10n:locale zh-CN-->
# 扩展点

ZYC.Framework 的扩展大多通过模块和 Autofac 注册。模块随 Host 加载，注册服务或 UI 贡献；随后 Shell 从这些注册中组合菜单、Tab、工作区操作、状态栏项、任务栏菜单项、拖放动作和 Aspire 资源。

## 扩展点地图

| 扩展点 | 注册位置 | 运行时消费方 |
| --- | --- | --- |
| 模块生命周期 | `ModuleBase.RegisterAsync`, `LoadAsync`, `AfterLoadedAsync` | Host 启动和模块加载器。 |
| URI Tab | `ITabItemFactoryManager.RegisterFactory<T>()` | `TabManager.InternalNavigateAsync(...)`。 |
| 简单视图 Tab | `ISimpleTabItemFactoryManager.Register(...)` | 内置 `SimpleTabItemFactory`。 |
| 主菜单 | `IMainMenuManager`, `IMainMenuItemsProvider` | `MainMenuManager` 和主菜单 View。 |
| 窗口标题栏 | `IWindowTitleManager`, `IWindowTitleExtendManager` | `WindowTitleView`。 |
| 工作区菜单 | `IWorkspaceMenuManager` | `WorkspaceMenuView`。 |
| 工作区上下文菜单 Manager | `IWorkspaceContextMenuManager` | Manager 存在并提供排序；在接线上下文菜单表面时使用。 |
| Tab 头部右键菜单 | `ITabItemHeaderContextMenuItemView` | `TabItemHeaderContextMenuItemsResolver`。 |
| 状态栏 | `IStatusBarManager`, `IStatusBarItemsProvider` | `StatusBarManager`。 |
| 任务栏菜单 | `ITaskbarMenuManager` | `TaskbarContextMenu`。 |
| 配置/状态 | `IConfig`, `IState` | `ModuleTools.RegisterAllFromAssembly(...)`。 |
| 业务数据 | `IDataFileManager` | 模块自己的存储类；未保存的变更由 Host 在退出时写入。 |
| 事件 | `IEventAggregator` | 运行时发布/订阅总线。 |
| Toast | `IToastManager`, `IToast` | Toast 弹出宿主。 |
| 拖放 | `IDropActionProvider` | `DropOrchestrator`。 |
| Aspire 资源 | `IExtensionResourcesProvider` | `AspireService.Build(...)`。 |
| CLI 选项 | `ModuleBase.RegisterCommandLineOption(...)` | `ZYC.Framework.CLI` 根命令。 |

## 模块生命周期

用模块生命周期决定每类注册放在哪里：

| 方法 | 用途 |
| --- | --- |
| `RegisterAsync(ContainerBuilder builder)` | 必须在容器构建前完成的 Autofac 注册。 |
| `LoadAsync(ILifetimeScope lifetimeScope)` | 运行时贡献，例如 Tab 工厂、菜单项、状态栏 Provider、Aspire 资源注册。 |
| `AfterLoadedAsync(ILifetimeScope lifetimeScope)` | 需要所有模块都加载完之后再执行的跨模块工作。 |
| `RegisterCommandLineOption(...)` | 模块拥有的 CLI 参数。 |

大多数 UI 模块只需要 `LoadAsync`。

## URI Tab

URI Tab 是暴露功能表面的主要方式。注册一个 `ITabItemFactory`，通常使用 `ILifetimeScope` 上的辅助方法：

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.RegisterTabItemFactory<ReportsTabItemFactory>();
    return Task.CompletedTask;
}
```

当路由可以用 URI 部件表达时，使用 `TabItemRouteAttribute`。当判断需要服务、文件类型检查或更复杂策略时，覆盖 `CheckUriMatchedAsync`。

只有在很小的单视图场景中，才使用 `RegisterSimpleTabItemFactory(...)`，也就是一个 `UserControl` 可以直接打开，不需要专门的路由模型。

## 主菜单

根菜单内置 File、View、Tools、Extensions 和 About Provider。模块菜单项通常注册到其中一个 Provider 下：

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.RegisterExtensionsMainMenuItem<ReportsMainMenuItem>();
    return Task.CompletedTask;
}
```

菜单排序先按 `Anchor`，再按同一组内的 `Priority`。`MainMenuManager` 会在 Anchor 组之间插入分隔符，并递归排序子项。

只有当模块需要一个包含多个子命令的父菜单时，才创建模块自己的 `IMainMenuItemsProvider`。如果只有一个命令，把 `IMainMenuItem` 注册到现有 Provider 即可。

## 窗口标题栏

紧凑的 command-style title-bar buttons 使用 `IWindowTitleManager`；更丰富的标题栏内容使用 `IWindowTitleExtendManager`。扩展项实现 `IWindowTitleExtendItem`，并返回要显示在标题栏中的 view object。重写 `Order` 可以指定位置：值越小越靠左，值相同的项保持注册顺序。

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IWindowTitleExtendManager>()
        .RegisterItem<ReportsWindowTitleItem>();

    return Task.CompletedTask;
}
```

这个 surface 适合需要靠近 window chrome 常驻显示的 module-owned status 或 account controls。用户收藏类快捷入口应使用 quick bar items，而不是模块私有标题栏 UI。

## 工作区菜单

如果命令需要出现在工作区编号旁边的可见下拉菜单中，使用 `IWorkspaceMenuManager`：

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IWorkspaceMenuManager>()
        .RegisterItem<ReportsWorkspaceMenuItem>();

    return Task.CompletedTask;
}
```

`IWorkspaceMenuItem` 支持 `Title`、`Command`、`SubItems`、`Icon`、`Anchor`、`Priority` 和 `Localization`。当前可见的 `WorkspaceMenuView` 读取 `IWorkspaceMenuManager.GetItems()`。

`IWorkspaceContextMenuManager` 是另一个 Manager，它按 `Anchor` 和 `Priority` 递归排序。除非已经有上下文菜单 View 接入它，否则不要假设它的项会显示出来。

## Tab 头部右键菜单

Tab 头部菜单项是注册为 `ITabItemHeaderContextMenuItemView` 的 WPF 菜单项 View：

```csharp
[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class ReportsTabHeaderMenuItem
{
    public ReportsTabHeaderMenuItem(ITabItemInstance tabItemInstance)
        : base(tabItemInstance)
    {
        InitializeComponent();
    }

    public override int Order => TabItemHeaderContextMenuItemOrder.Close + 5;
}
```

这类菜单项的 XAML 根元素是 `TabItemHeaderContextMenuItemBase`（`ZYC.Framework.Core.MenuItems`）。每次打开 Tab 头部右键菜单时，`TabItemHeaderContextMenuItemsResolver` 都会解析所有已注册 View，把当前 `ITabItemInstance` 传入构造函数，并按 `Order` 排序。基类通过 `TabItemInstance` 暴露该 Tab，并把它作为默认的 `CommandParameter`，因此命令类菜单项在 XAML 中只需设置 `Header` 和 `Command`。使用 `TabItemHeaderContextMenuItemOrder` 指定菜单项相对内置项的位置。

## 状态栏

状态栏扩展贡献一个 `IStatusBarItemsProvider`；Provider 返回一个或多个 `IStatusBarItem`。`StatusBarManager` 聚合所有已注册 Provider，并按 `Order` 排序。

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IStatusBarManager>()
        .RegisterStatusBarItemsProvider<ReportsStatusBarItemsProvider>();

    return Task.CompletedTask;
}
```

每个 Item 通过 `StatusBarSection.Left` 或 `StatusBarSection.Right` 选择显示侧。

## 任务栏菜单

任务栏菜单项实现 `ITaskbarMenuItem`，并注册到 `ITaskbarMenuManager`：

```csharp
lifetimeScope.Resolve<ITaskbarMenuManager>()
    .RegisterMenuItem(lifetimeScope.Resolve<ReportsTaskbarMenuItem>());
```

任务栏菜单按 `Info.Anchor` 分组，按 `Info.Priority` 排序，并递归排序子项。这个表面适合托盘/窗口级命令，不适合本应放进主菜单的功能导航。使用 `TaskbarMenuPriority` 指定菜单项相对内置项的位置。

## 配置与状态

任何实现 `IConfig` 或 `IState` 的具体类型，都会在模块程序集注册期间从 settings 目录加载，并注册到 Autofac。它适合小型、可 JSON 序列化的设置和状态。

准则：

- 用户可编辑选项放在 `IConfig`。
- 运行时持久化放在 `IState`。
- 类型保持小型，并能承受版本演进。
- 不要把 config/state 当成大型业务数据存储，改用下文的业务数据文件。

### 观察属性变更

`ZYC.Framework.Core.ReactiveExtensions.ObserveProperty<T>(propertyName)` 返回 `IObservable<T>`，在属性名完全匹配时发出 `PropertyChanged` 事件的发送者。`ObserveAnyChange<T>()` 则在 `IPersistedData` 的任意属性变更时发出发送者。两者均要求对象实现 `INotifyPropertyChanged`；更新 WPF 控件前使用 `ObserveOnUI()`，并随所属 View 释放订阅。

从 1.5.0 开始，`ObserveProperty<T>` 的返回类型由 `IObservable<System.Reactive.Unit>` 改为 `IObservable<T>`。请重新编译依赖模块，并更新显式指定类型的观察者或处理链。如果下游 API 仍要求 `Unit` 流，可追加 `.Select(_ => System.Reactive.Unit.Default)`。

## 业务数据

用户创建的内容，例如库、文档和历史记录，应保存在数据文件中，而不是 config 或 state。Host 会把 `IDataFileManager`（命名空间 `ZYC.Framework.Core`）注册为单例；它打开 `IAppContext.GetDataDirectory()` 下的 JSON 文件，并在应用退出时写入未保存的变更。

| | Config/state | 数据文件 |
| --- | --- | --- |
| 文件夹 | `settings/` | `data/<Module>/` |
| 读取 | 启动时读取所有类型 | 每个文件首次使用时 |
| 保存 | 退出时，或调用 `SaveAllConfig()` / `SaveAllState()` 时 | 变更后（立即或在 `SaveDelay` 之后），退出时写入未保存的变更 |
| 数量 | 每个类型一个实例 | 任意数量，例如每个文档一个文件 |
| Reset All | 恢复默认值 | 从不改动 |

| `IDataFileManager` 成员 | 用途 |
| --- | --- |
| `GetDirectory(Type owner)` | 模块的文件夹：`data/` 加上从 owner 所在程序集得到的模块名，因此 `ZYC.Framework.Modules.Notes` 和 `ZYC.Framework.Modules.Notes.Abstractions` 都对应 `data/Notes/`。其他程序集名按原样使用。文件夹在首次写入时创建。 |
| `OpenJsonFile<T>(options)` | 单个 JSON 文件，例如库索引或历史记录。 |
| `OpenJsonFileSet<TKey, T>(optionsOf, comparer)` | 每个键一个 JSON 文件，例如每个文档一个。`Get(key)` 在首次使用时打开文件；`Close(key)` 写入并释放它。 |
| `FlushAll()` | 写入所有已打开的文件。Host 在退出时调用，模块通常无需自己调用。 |

`JsonFile<T>`、`JsonFileSet<TKey, T>`、`JsonFileOptions<T>` 和 `BlobFolder` 来自 `ZYC.CoreToolkit.Extensions.Persistence`，`ZYC.Framework.Core` 已引用它。主要的 `JsonFileOptions<T>` 属性：

| 属性 | 含义 |
| --- | --- |
| `Path` | 必填。文件路径，通常位于 `GetDirectory(...)` 下。 |
| `TypeInfo` | 源生成 `JsonSerializerContext` 的元数据。推荐使用：即使经过混淆，JSON 名称也保持不变。为 null 时使用 `SerializerOptions`。 |
| `CreateDefault` | 文件不存在或不是有效 `T` 时使用的值。为 null 时使用新的 `T`。 |
| `Validate` | 检查刚读到的值；它抛出的任何异常都会让文件被视为不可读。 |
| `SaveDelay` | 为零时每次变更后都写入；否则等变更停顿这么久后再写入。 |
| `OwnerContext` | 为 null：文件用自己的锁保护值；使用 `ReadAsync`、`UpdateAsync` 和 `SetAsync`，且不要在其回调中再调用同一个文件。已设置（通常是 UI 上下文）：值属于该线程；在该线程上使用 `LoadAsync`、`Value`、`Set` 和 `MarkChanged`。 |
| `OnError` | 接收无法抛给调用方的错误。为 null 时，通过 `IDataFileManager` 打开的文件会把它们写入日志。 |

写入是原子的：内容先写入临时文件，再移动到目标位置。文件存在但不是有效 `T` 时，会被重命名为 `<file>.corrupt-<timestamp>` 并使用默认值；完全无法读取的文件（例如被锁定）则会抛出异常，以免之后的保存覆盖可能完好的数据。

图片、音频等不适合放进 JSON 的大内容，可在 `GetDirectory(...)` 的子文件夹上创建 `BlobFolder`。它为每个 id 保存一个 `{id}{extension}` 文件并立即写入，因此不在 `FlushAll()` 范围内。

使用这些 API 的存储类示例见 [模块开发](module-development.md)。

## 事件与 Toast

解耦的运行时通知使用 `IEventAggregator`：

```csharp
lifetimeScope.PublishEvent(new ReportsChangedEvent());
lifetimeScope.SubscribeEvent<ReportsChangedEvent>(OnReportsChanged, onUiThread: true);
```

用户可见的临时反馈使用 `IToastManager`：

```csharp
toastManager.PromptMessage(ToastMessage.Info("Report exported.", localization: false));
toastManager.PromptException(exception);
```

事件用于协调，Toast 用于可见反馈。不要把 Toast 消息当成控制流。

## 拖放

拖放动作通过 `IDropActionProvider` 贡献。Orchestrator 会向所有 Provider 询问兼容的 `DropAction`，用 `CanRun()` 过滤，按 `Id` 去重，然后执行默认动作或显示选择器。

当模块需要以工作区感知的方式处理拖入的文件、路径或 Tab 负载时，使用这个扩展点。`DropContext` 包含目标对象、工作区 id、修饰键、屏幕坐标和取消令牌。

## Aspire 资源

Aspire 扩展模块注册 `IExtensionResourcesProvider`。`AspireService.Build(...)` 会解析所有 Provider，并调用每个 Provider 的 `ConfigureResources(builder)`。

对于命令行子服务，通过 `ICommandlineResourcesProvider` 注册：

```csharp
lifetimeScope.Resolve<ICommandlineResourcesProvider>()
    .Register(new CommandlineServiceOptions
    {
        Name = "reports-worker",
        WorkDirectory = workerDirectory,
        Command = "dotnet run"
    });
```

它适合由 Aspire Host 拉起的 sidecar 服务，而不是大型应用内 UI。

## CLI 选项

CLI 会加载模块，并在最终确定根命令前调用 `RegisterCommandLineOption(container, optionRegister)`。当模块需要自己的命令行开关时使用它。

如果是完整脚手架命令，使用类似内置 `zyc new` 和 `zyc new-module` 的显式子命令，不要把无关含义塞进普通 flag。

## 如何选择扩展面

| 目标 | 使用 |
| --- | --- |
| 打开功能 View | URI + `ITabItemFactory` |
| 添加一个顶层应用命令 | 现有主菜单 Provider |
| 在一个模块父级下添加多个命令 | 模块自有 `IMainMenuItemsProvider` |
| 添加工作区操作 | `IWorkspaceMenuManager` |
| 添加 Tab 头部动作 | `ITabItemHeaderContextMenuItemView` |
| 显示轻量运行时状态 | Status bar provider |
| 添加托盘/窗口命令 | `ITaskbarMenuManager` |
| 持久化小型设置或状态 | `IConfig` / `IState` |
| 持久化用户创建的内容 | `IDataFileManager` |
| 协调运行时行为 | `IEventAggregator` |
| 显示用户反馈 | `IToastManager` |
| 添加拖入文件行为 | `IDropActionProvider` |
| 启动 sidecar 服务 | Aspire resource provider |

<!--doc-l10n:locale zh-TW-->
# 擴展點

ZYC.Framework 的擴展大多透過模組與 Autofac 註冊。模組隨 Host 載入，註冊服務或 UI 貢獻；隨後 Shell 從這些註冊中組合選單、Tab、工作區操作、狀態列項目、工作列選單項目、拖放動作與 Aspire 資源。

## 擴展點地圖

| 擴展點 | 註冊位置 | 執行階段消費方 |
| --- | --- | --- |
| 模組生命週期 | `ModuleBase.RegisterAsync`, `LoadAsync`, `AfterLoadedAsync` | Host 啟動與模組載入器。 |
| URI Tab | `ITabItemFactoryManager.RegisterFactory<T>()` | `TabManager.InternalNavigateAsync(...)`。 |
| 簡單 View Tab | `ISimpleTabItemFactoryManager.Register(...)` | 內建 `SimpleTabItemFactory`。 |
| 主選單 | `IMainMenuManager`, `IMainMenuItemsProvider` | `MainMenuManager` 與主選單 View。 |
| 視窗標題列 | `IWindowTitleManager`, `IWindowTitleExtendManager` | `WindowTitleView`。 |
| 工作區選單 | `IWorkspaceMenuManager` | `WorkspaceMenuView`。 |
| 工作區內容選單 Manager | `IWorkspaceContextMenuManager` | Manager 存在並提供排序；在接線內容選單表面時使用。 |
| Tab 標頭右鍵選單 | `ITabItemHeaderContextMenuItemView` | `TabItemHeaderContextMenuItemsResolver`。 |
| 狀態列 | `IStatusBarManager`, `IStatusBarItemsProvider` | `StatusBarManager`。 |
| 工作列選單 | `ITaskbarMenuManager` | `TaskbarContextMenu`。 |
| 設定/狀態 | `IConfig`, `IState` | `ModuleTools.RegisterAllFromAssembly(...)`。 |
| 業務資料 | `IDataFileManager` | 模組自己的儲存類別；未保存的變更由 Host 在結束時寫入。 |
| 事件 | `IEventAggregator` | 執行階段發布/訂閱匯流排。 |
| Toast | `IToastManager`, `IToast` | Toast 彈出宿主。 |
| 拖放 | `IDropActionProvider` | `DropOrchestrator`。 |
| Aspire 資源 | `IExtensionResourcesProvider` | `AspireService.Build(...)`。 |
| CLI 選項 | `ModuleBase.RegisterCommandLineOption(...)` | `ZYC.Framework.CLI` 根命令。 |

## 模組生命週期

用模組生命週期決定每類註冊放在哪裡：

| 方法 | 用途 |
| --- | --- |
| `RegisterAsync(ContainerBuilder builder)` | 必須在容器建構前完成的 Autofac 註冊。 |
| `LoadAsync(ILifetimeScope lifetimeScope)` | 執行階段貢獻，例如 Tab factory、選單項目、狀態列 Provider、Aspire 資源註冊。 |
| `AfterLoadedAsync(ILifetimeScope lifetimeScope)` | 需要所有模組都載入完之後再執行的跨模組工作。 |
| `RegisterCommandLineOption(...)` | 模組擁有的 CLI 參數。 |

大多數 UI 模組只需要 `LoadAsync`。

## URI Tab

URI Tab 是暴露功能表面的主要方式。註冊一個 `ITabItemFactory`，通常使用 `ILifetimeScope` 上的輔助方法：

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.RegisterTabItemFactory<ReportsTabItemFactory>();
    return Task.CompletedTask;
}
```

當路由可以用 URI 部件表達時，使用 `TabItemRouteAttribute`。當判斷需要服務、檔案類型檢查或更複雜策略時，覆寫 `CheckUriMatchedAsync`。

只有在很小的單 View 場景中，才使用 `RegisterSimpleTabItemFactory(...)`，也就是一個 `UserControl` 可以直接開啟，不需要專門的路由模型。

## 主選單

根選單內建 File、View、Tools、Extensions 與 About Provider。模組選單項目通常註冊到其中一個 Provider 下：

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.RegisterExtensionsMainMenuItem<ReportsMainMenuItem>();
    return Task.CompletedTask;
}
```

選單排序先依 `Anchor`，再依同一組內的 `Priority`。`MainMenuManager` 會在 Anchor 組之間插入分隔符，並遞迴排序子項。

只有當模組需要一個包含多個子命令的父選單時，才建立模組自己的 `IMainMenuItemsProvider`。如果只有一個命令，把 `IMainMenuItem` 註冊到既有 Provider 即可。

## 視窗標題列

緊湊的 command-style title-bar buttons 使用 `IWindowTitleManager`；較豐富的標題列內容使用 `IWindowTitleExtendManager`。擴充項實作 `IWindowTitleExtendItem`，並回傳要顯示在標題列中的 view object。覆寫 `Order` 可以指定位置：值越小越靠左，值相同的項目保持註冊順序。

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IWindowTitleExtendManager>()
        .RegisterItem<ReportsWindowTitleItem>();

    return Task.CompletedTask;
}
```

這個 surface 適合需要靠近 window chrome 常駐顯示的 module-owned status 或 account controls。使用者收藏類快捷入口應使用 quick bar items，而不是模組私有標題列 UI。

## 工作區選單

如果命令需要出現在工作區編號旁邊的可見下拉選單中，使用 `IWorkspaceMenuManager`：

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IWorkspaceMenuManager>()
        .RegisterItem<ReportsWorkspaceMenuItem>();

    return Task.CompletedTask;
}
```

`IWorkspaceMenuItem` 支援 `Title`、`Command`、`SubItems`、`Icon`、`Anchor`、`Priority` 與 `Localization`。目前可見的 `WorkspaceMenuView` 讀取 `IWorkspaceMenuManager.GetItems()`。

`IWorkspaceContextMenuManager` 是另一個 Manager，它依 `Anchor` 和 `Priority` 遞迴排序。除非已經有內容選單 View 接入它，否則不要假設它的項目會顯示出來。

## Tab 標頭右鍵選單

Tab 標頭選單項目是註冊為 `ITabItemHeaderContextMenuItemView` 的 WPF 選單項目 View：

```csharp
[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class ReportsTabHeaderMenuItem
{
    public ReportsTabHeaderMenuItem(ITabItemInstance tabItemInstance)
        : base(tabItemInstance)
    {
        InitializeComponent();
    }

    public override int Order => TabItemHeaderContextMenuItemOrder.Close + 5;
}
```

這類選單項目的 XAML 根元素是 `TabItemHeaderContextMenuItemBase`（`ZYC.Framework.Core.MenuItems`）。每次開啟 Tab 標頭右鍵選單時，`TabItemHeaderContextMenuItemsResolver` 都會解析所有已註冊 View，將目前 `ITabItemInstance` 傳入建構函式，並依 `Order` 排序。基底類別透過 `TabItemInstance` 公開該 Tab，並將它作為預設的 `CommandParameter`，因此命令類選單項目在 XAML 中只需設定 `Header` 和 `Command`。使用 `TabItemHeaderContextMenuItemOrder` 指定選單項目相對內建項目的位置。

## 狀態列

狀態列擴展貢獻一個 `IStatusBarItemsProvider`；Provider 回傳一個或多個 `IStatusBarItem`。`StatusBarManager` 彙總所有已註冊 Provider，並依 `Order` 排序。

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IStatusBarManager>()
        .RegisterStatusBarItemsProvider<ReportsStatusBarItemsProvider>();

    return Task.CompletedTask;
}
```

每個 Item 透過 `StatusBarSection.Left` 或 `StatusBarSection.Right` 選擇顯示側。

## 工作列選單

工作列選單項目實作 `ITaskbarMenuItem`，並註冊到 `ITaskbarMenuManager`：

```csharp
lifetimeScope.Resolve<ITaskbarMenuManager>()
    .RegisterMenuItem(lifetimeScope.Resolve<ReportsTaskbarMenuItem>());
```

工作列選單依 `Info.Anchor` 分組，依 `Info.Priority` 排序，並遞迴排序子項。這個表面適合托盤/視窗級命令，不適合本應放進主選單的功能導覽。使用 `TaskbarMenuPriority` 指定選單項目相對內建項目的位置。

## 設定與狀態

任何實作 `IConfig` 或 `IState` 的具體型別，都會在模組組件註冊期間從 settings 目錄載入，並註冊到 Autofac。它適合小型、可 JSON 序列化的設定與狀態。

準則：

- 使用者可編輯選項放在 `IConfig`。
- 執行階段持久化放在 `IState`。
- 型別保持小型，並能承受版本演進。
- 不要把 config/state 當成大型業務資料儲存，改用下文的業務資料檔案。

### 觀察屬性變更

`ZYC.Framework.Core.ReactiveExtensions.ObserveProperty<T>(propertyName)` 回傳 `IObservable<T>`，在屬性名稱完全相符時發出 `PropertyChanged` 事件的傳送者。`ObserveAnyChange<T>()` 則在 `IPersistedData` 的任意屬性變更時發出傳送者。兩者皆要求物件實作 `INotifyPropertyChanged`；更新 WPF 控制項前使用 `ObserveOnUI()`，並隨所屬 View 釋放訂閱。

從 1.5.0 開始，`ObserveProperty<T>` 的回傳型別由 `IObservable<System.Reactive.Unit>` 改為 `IObservable<T>`。請重新編譯相依模組，並更新明確指定型別的觀察者或處理鏈。如果下游 API 仍要求 `Unit` 串流，可附加 `.Select(_ => System.Reactive.Unit.Default)`。

## 業務資料

使用者建立的內容，例如收藏庫、文件與歷史紀錄，應保存在資料檔案中，而不是 config 或 state。Host 會把 `IDataFileManager`（命名空間 `ZYC.Framework.Core`）註冊為單例；它開啟 `IAppContext.GetDataDirectory()` 下的 JSON 檔案，並在應用程式結束時寫入未保存的變更。

| | Config/state | 資料檔案 |
| --- | --- | --- |
| 資料夾 | `settings/` | `data/<Module>/` |
| 讀取 | 啟動時讀取所有型別 | 每個檔案首次使用時 |
| 保存 | 結束時，或呼叫 `SaveAllConfig()` / `SaveAllState()` 時 | 變更後（立即或在 `SaveDelay` 之後），結束時寫入未保存的變更 |
| 數量 | 每個型別一個實例 | 任意數量，例如每份文件一個檔案 |
| Reset All | 恢復預設值 | 從不變動 |

| `IDataFileManager` 成員 | 用途 |
| --- | --- |
| `GetDirectory(Type owner)` | 模組的資料夾：`data/` 加上從 owner 所在組件取得的模組名稱，因此 `ZYC.Framework.Modules.Notes` 與 `ZYC.Framework.Modules.Notes.Abstractions` 都對應 `data/Notes/`。其他組件名稱照原樣使用。資料夾在首次寫入時建立。 |
| `OpenJsonFile<T>(options)` | 單一 JSON 檔案，例如收藏庫索引或歷史紀錄。 |
| `OpenJsonFileSet<TKey, T>(optionsOf, comparer)` | 每個鍵一個 JSON 檔案，例如每份文件一個。`Get(key)` 在首次使用時開啟檔案；`Close(key)` 寫入並釋放它。 |
| `FlushAll()` | 寫入所有已開啟的檔案。Host 在結束時呼叫，模組通常不需要自己呼叫。 |

`JsonFile<T>`、`JsonFileSet<TKey, T>`、`JsonFileOptions<T>` 與 `BlobFolder` 來自 `ZYC.CoreToolkit.Extensions.Persistence`，`ZYC.Framework.Core` 已參考它。主要的 `JsonFileOptions<T>` 屬性：

| 屬性 | 含義 |
| --- | --- |
| `Path` | 必填。檔案路徑，通常位於 `GetDirectory(...)` 下。 |
| `TypeInfo` | 來源產生 `JsonSerializerContext` 的中繼資料。建議使用：即使經過混淆，JSON 名稱也保持不變。為 null 時使用 `SerializerOptions`。 |
| `CreateDefault` | 檔案不存在或不是有效 `T` 時使用的值。為 null 時使用新的 `T`。 |
| `Validate` | 檢查剛讀到的值；它擲回的任何例外都會讓檔案被視為無法讀取。 |
| `SaveDelay` | 為零時每次變更後都寫入；否則等變更停頓這麼久後再寫入。 |
| `OwnerContext` | 為 null：檔案用自己的鎖保護值；使用 `ReadAsync`、`UpdateAsync` 與 `SetAsync`，且不要在其回呼中再呼叫同一個檔案。已設定（通常是 UI 內容）：值屬於該執行緒；在該執行緒上使用 `LoadAsync`、`Value`、`Set` 與 `MarkChanged`。 |
| `OnError` | 接收無法擲回給呼叫端的錯誤。為 null 時，透過 `IDataFileManager` 開啟的檔案會將它們寫入記錄。 |

寫入是不可分割的：內容先寫入暫存檔，再移動到目標位置。檔案存在但不是有效 `T` 時，會被重新命名為 `<file>.corrupt-<timestamp>` 並使用預設值；完全無法讀取的檔案（例如被鎖定）則會擲回例外，以免之後的保存覆寫可能完好的資料。

圖片、音訊等不適合放進 JSON 的大型內容，可在 `GetDirectory(...)` 的子資料夾上建立 `BlobFolder`。它為每個 id 保存一個 `{id}{extension}` 檔案並立即寫入，因此不在 `FlushAll()` 範圍內。

使用這些 API 的儲存類別範例請見 [模組開發](module-development.md)。

## 事件與 Toast

解耦的執行階段通知使用 `IEventAggregator`：

```csharp
lifetimeScope.PublishEvent(new ReportsChangedEvent());
lifetimeScope.SubscribeEvent<ReportsChangedEvent>(OnReportsChanged, onUiThread: true);
```

使用者可見的暫時回饋使用 `IToastManager`：

```csharp
toastManager.PromptMessage(ToastMessage.Info("Report exported.", localization: false));
toastManager.PromptException(exception);
```

事件用於協調，Toast 用於可見回饋。不要把 Toast 訊息當成控制流程。

## 拖放

拖放動作透過 `IDropActionProvider` 貢獻。Orchestrator 會向所有 Provider 詢問相容的 `DropAction`，用 `CanRun()` 過濾，依 `Id` 去重，然後執行預設動作或顯示選擇器。

當模組需要以工作區感知的方式處理拖入的檔案、路徑或 Tab 負載時，使用這個擴展點。`DropContext` 包含目標物件、工作區 id、修飾鍵、螢幕座標與取消權杖。

## Aspire 資源

Aspire 擴展模組註冊 `IExtensionResourcesProvider`。`AspireService.Build(...)` 會解析所有 Provider，並呼叫每個 Provider 的 `ConfigureResources(builder)`。

對於命令列子服務，透過 `ICommandlineResourcesProvider` 註冊：

```csharp
lifetimeScope.Resolve<ICommandlineResourcesProvider>()
    .Register(new CommandlineServiceOptions
    {
        Name = "reports-worker",
        WorkDirectory = workerDirectory,
        Command = "dotnet run"
    });
```

它適合由 Aspire Host 拉起的 sidecar 服務，而不是大型應用內 UI。

## CLI 選項

CLI 會載入模組，並在最終確定根命令前呼叫 `RegisterCommandLineOption(container, optionRegister)`。當模組需要自己的命令列開關時使用它。

如果是完整鷹架命令，使用類似內建 `zyc new` 和 `zyc new-module` 的明確子命令，不要把無關含義塞進普通 flag。

## 如何選擇擴展面

| 目標 | 使用 |
| --- | --- |
| 開啟功能 View | URI + `ITabItemFactory` |
| 新增一個頂層應用命令 | 既有主選單 Provider |
| 在一個模組父級下新增多個命令 | 模組自有 `IMainMenuItemsProvider` |
| 新增工作區操作 | `IWorkspaceMenuManager` |
| 新增 Tab 標頭動作 | `ITabItemHeaderContextMenuItemView` |
| 顯示輕量執行階段狀態 | Status bar provider |
| 新增托盤/視窗命令 | `ITaskbarMenuManager` |
| 持久化小型設定或狀態 | `IConfig` / `IState` |
| 持久化使用者建立的內容 | `IDataFileManager` |
| 協調執行階段行為 | `IEventAggregator` |
| 顯示使用者回饋 | `IToastManager` |
| 新增拖入檔案行為 | `IDropActionProvider` |
| 啟動 sidecar 服務 | Aspire resource provider |

<!--doc-l10n:locale ko-->
# 확장 지점

ZYC.Framework 확장은 대부분 모듈과 Autofac을 통해 등록됩니다. 모듈은 Host와 함께 로드되고 서비스 또는 UI 기여를 등록합니다. 그런 다음 Shell은 해당 등록에서 메뉴, 탭, 워크스페이스 작업, 상태 표시줄 항목, 작업 표시줄 메뉴 항목, 드래그 앤 드롭 동작, Aspire 리소스를 구성합니다.

## 확장 지점 맵

| 확장 지점 | 등록 위치 | 런타임 소비자 |
| --- | --- | --- |
| 모듈 라이프사이클 | `ModuleBase.RegisterAsync`, `LoadAsync`, `AfterLoadedAsync` | Host 시작과 모듈 로더. |
| URI 탭 | `ITabItemFactoryManager.RegisterFactory<T>()` | `TabManager.InternalNavigateAsync(...)`. |
| 단순 뷰 탭 | `ISimpleTabItemFactoryManager.Register(...)` | 내장 `SimpleTabItemFactory`. |
| 메인 메뉴 | `IMainMenuManager`, `IMainMenuItemsProvider` | `MainMenuManager`와 메인 메뉴 뷰. |
| 창 제목 표시줄 | `IWindowTitleManager`, `IWindowTitleExtendManager` | `WindowTitleView`. |
| 워크스페이스 메뉴 | `IWorkspaceMenuManager` | `WorkspaceMenuView`. |
| 워크스페이스 컨텍스트 메뉴 manager | `IWorkspaceContextMenuManager` | Manager는 존재하며 항목을 정렬합니다. 컨텍스트 메뉴 표면을 연결할 때 사용합니다. |
| 탭 헤더 컨텍스트 메뉴 | `ITabItemHeaderContextMenuItemView` | `TabItemHeaderContextMenuItemsResolver`. |
| 상태 표시줄 | `IStatusBarManager`, `IStatusBarItemsProvider` | `StatusBarManager`. |
| 작업 표시줄 메뉴 | `ITaskbarMenuManager` | `TaskbarContextMenu`. |
| 구성/상태 | `IConfig`, `IState` | `ModuleTools.RegisterAllFromAssembly(...)`. |
| 비즈니스 데이터 | `IDataFileManager` | 모듈 자체 저장소. 저장되지 않은 변경은 Host가 종료 시 기록합니다. |
| 이벤트 | `IEventAggregator` | 런타임 publish/subscribe bus. |
| Toast | `IToastManager`, `IToast` | Toast popup host. |
| 드래그 앤 드롭 | `IDropActionProvider` | `DropOrchestrator`. |
| Aspire 리소스 | `IExtensionResourcesProvider` | `AspireService.Build(...)`. |
| CLI 옵션 | `ModuleBase.RegisterCommandLineOption(...)` | `ZYC.Framework.CLI` root command. |

## 모듈 라이프사이클

각 등록 위치는 모듈 라이프사이클에 맞춰 결정합니다.

| 메서드 | 용도 |
| --- | --- |
| `RegisterAsync(ContainerBuilder builder)` | 컨테이너가 만들어지기 전에 필요한 Autofac 등록. |
| `LoadAsync(ILifetimeScope lifetimeScope)` | 탭 팩터리, 메뉴 항목, 상태 표시줄 provider, Aspire 리소스 등록 같은 런타임 기여. |
| `AfterLoadedAsync(ILifetimeScope lifetimeScope)` | 모든 모듈이 로드된 뒤 필요한 교차 모듈 작업. |
| `RegisterCommandLineOption(...)` | 모듈이 소유한 CLI 플래그. |

대부분의 UI 모듈은 `LoadAsync`만 필요합니다.

## URI 탭

URI 탭은 기능 표면을 노출하는 주요 방법입니다. 보통 `ILifetimeScope` helper로 `ITabItemFactory`를 등록합니다.

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.RegisterTabItemFactory<ReportsTabItemFactory>();
    return Task.CompletedTask;
}
```

라우트를 URI 부분으로 설명할 수 있으면 `TabItemRouteAttribute`를 사용합니다. 서비스, 파일 형식 검사, 더 복잡한 정책이 필요하면 `CheckUriMatchedAsync`를 재정의합니다.

전용 라우트 모델 없이 하나의 `UserControl`만 열면 되는 작은 단일 뷰 사례에서는 `RegisterSimpleTabItemFactory(...)`를 사용합니다.

## 메인 메뉴

루트 메뉴에는 File, View, Tools, Extensions, About 내장 provider가 있습니다. 모듈 메뉴 항목은 보통 그중 하나 아래에 등록합니다.

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.RegisterExtensionsMainMenuItem<ReportsMainMenuItem>();
    return Task.CompletedTask;
}
```

메뉴 정렬은 먼저 `Anchor`, 같은 anchor 그룹 안에서는 `Priority`로 결정됩니다. `MainMenuManager`는 anchor 그룹 사이에 separator를 넣고 하위 항목도 재귀적으로 정렬합니다.

여러 하위 명령을 가진 부모 메뉴가 필요할 때만 모듈 소유 `IMainMenuItemsProvider`를 만듭니다. 명령이 하나라면 기존 provider 아래에 `IMainMenuItem`을 등록합니다.

## 창 제목 표시줄

컴팩트한 command-style title-bar buttons에는 `IWindowTitleManager`를, 더 풍부한 title-bar content에는 `IWindowTitleExtendManager`를 사용합니다. Extension item은 `IWindowTitleExtendItem`을 구현하고 제목 표시줄에 표시할 view object를 반환합니다. `Order`를 override하면 위치를 지정할 수 있습니다. 값이 작을수록 왼쪽에 표시되며, 값이 같은 item은 등록 순서를 유지합니다.

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IWindowTitleExtendManager>()
        .RegisterItem<ReportsWindowTitleItem>();

    return Task.CompletedTask;
}
```

이 surface는 window chrome 근처에 계속 보여야 하는 module-owned status나 account controls에 적합합니다. 사용자가 즐겨찾는 shortcuts에는 module-owned title-bar UI 대신 quick bar items를 사용합니다.

## 워크스페이스 메뉴

워크스페이스 번호 옆의 표시되는 드롭다운에 명령을 넣으려면 `IWorkspaceMenuManager`를 사용합니다.

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IWorkspaceMenuManager>()
        .RegisterItem<ReportsWorkspaceMenuItem>();

    return Task.CompletedTask;
}
```

`IWorkspaceMenuItem`은 `Title`, `Command`, `SubItems`, `Icon`, `Anchor`, `Priority`, `Localization`을 지원합니다. 현재 표시되는 `WorkspaceMenuView`는 `IWorkspaceMenuManager.GetItems()`를 읽습니다.

`IWorkspaceContextMenuManager`는 별도의 manager이며 `Anchor`와 `Priority`로 재귀 정렬합니다. 컨텍스트 메뉴 뷰가 연결되어 있지 않다면 그 항목이 표시된다고 가정하지 마세요.

## 탭 헤더 컨텍스트 메뉴

탭 헤더 메뉴 항목은 `ITabItemHeaderContextMenuItemView`로 등록되는 WPF 메뉴 항목 뷰입니다.

```csharp
[RegisterAs(typeof(ITabItemHeaderContextMenuItemView))]
internal partial class ReportsTabHeaderMenuItem
{
    public ReportsTabHeaderMenuItem(ITabItemInstance tabItemInstance)
        : base(tabItemInstance)
    {
        InitializeComponent();
    }

    public override int Order => TabItemHeaderContextMenuItemOrder.Close + 5;
}
```

이러한 항목의 XAML 루트는 `TabItemHeaderContextMenuItemBase`(`ZYC.Framework.Core.MenuItems`)입니다. `TabItemHeaderContextMenuItemsResolver`는 탭 헤더 컨텍스트 메뉴가 열릴 때마다 등록된 모든 뷰를 resolve하고, 현재 `ITabItemInstance`를 생성자에 전달한 뒤 `Order`로 정렬합니다. 기본 클래스는 해당 탭을 `TabItemInstance`로 노출하고 기본 `CommandParameter`로도 사용하므로, 명령 항목은 XAML에서 `Header`와 `Command`만 지정하면 됩니다. 기본 제공 항목을 기준으로 위치를 정하려면 `TabItemHeaderContextMenuItemOrder`를 사용하세요.

## 상태 표시줄

상태 표시줄 확장은 `IStatusBarItemsProvider`를 제공합니다. Provider는 하나 이상의 `IStatusBarItem`을 반환합니다. `StatusBarManager`는 등록된 모든 provider를 모으고 `Order`로 정렬합니다.

```csharp
public override Task LoadAsync(ILifetimeScope lifetimeScope)
{
    lifetimeScope.Resolve<IStatusBarManager>()
        .RegisterStatusBarItemsProvider<ReportsStatusBarItemsProvider>();

    return Task.CompletedTask;
}
```

각 항목은 `StatusBarSection.Left` 또는 `StatusBarSection.Right`로 표시 위치를 선택합니다.

## 작업 표시줄 메뉴

작업 표시줄 메뉴 항목은 `ITaskbarMenuItem`을 구현하고 `ITaskbarMenuManager`에 등록합니다.

```csharp
lifetimeScope.Resolve<ITaskbarMenuManager>()
    .RegisterMenuItem(lifetimeScope.Resolve<ReportsTaskbarMenuItem>());
```

작업 표시줄 메뉴는 `Info.Anchor`로 그룹화하고 `Info.Priority`로 정렬하며 하위 항목도 재귀적으로 정렬합니다. 이 표면은 tray/window 수준 명령에 사용하고, 기능 내비게이션은 메인 메뉴에 둡니다. 기본 제공 항목을 기준으로 위치를 정하려면 `TaskbarMenuPriority`를 사용하세요.

## 구성과 상태

`IConfig` 또는 `IState`를 구현하는 모든 concrete 타입은 모듈 어셈블리 등록 중 settings 디렉터리에서 로드되고 Autofac에 등록됩니다. 작은 JSON 직렬화 가능 설정과 상태에 사용합니다.

지침:

- 사용자가 편집하는 옵션은 `IConfig`에 둡니다.
- 런타임 지속성은 `IState`에 둡니다.
- 타입은 작고 버전 변화에 견딜 수 있게 유지합니다.
- config/state를 큰 비즈니스 데이터 저장소로 사용하지 마세요. 대신 아래의 비즈니스 데이터 파일을 사용합니다.

### 속성 변경 관찰

`ZYC.Framework.Core.ReactiveExtensions.ObserveProperty<T>(propertyName)`는 `IObservable<T>`를 반환하며 속성 이름이 정확히 일치할 때 `PropertyChanged` 이벤트의 발신자를 전달합니다. `ObserveAnyChange<T>()`는 `IPersistedData`의 모든 속성 변경에 대해 발신자를 전달합니다. 두 메서드 모두 `INotifyPropertyChanged` 구현이 필요합니다. WPF 컨트롤을 업데이트하기 전에 `ObserveOnUI()`를 사용하고, View를 해제할 때 구독도 해제하세요.

1.5.0부터 `ObserveProperty<T>`의 반환 형식은 `IObservable<System.Reactive.Unit>`에서 `IObservable<T>`로 변경되었습니다. 종속 모듈을 다시 빌드하고 형식을 명시한 관찰자나 처리 체인을 수정하세요. 후속 API에 `Unit` 스트림이 필요하면 `.Select(_ => System.Reactive.Unit.Default)`를 추가합니다.

## 비즈니스 데이터

라이브러리, 문서, 기록처럼 사용자가 만드는 콘텐츠는 config나 state가 아니라 데이터 파일에 저장합니다. Host는 `IDataFileManager`(네임스페이스 `ZYC.Framework.Core`)를 싱글턴으로 등록합니다. 이 서비스는 `IAppContext.GetDataDirectory()` 아래의 JSON 파일을 열고, 앱이 종료될 때 저장되지 않은 변경을 기록합니다.

| | Config/state | 데이터 파일 |
| --- | --- | --- |
| 폴더 | `settings/` | `data/<Module>/` |
| 읽기 | 시작 시 모든 타입 | 각 파일을 처음 사용할 때 |
| 저장 | 종료 시 또는 `SaveAllConfig()` / `SaveAllState()` 호출 시 | 변경 후(즉시 또는 `SaveDelay` 뒤), 종료 시 남은 변경 |
| 개수 | 타입마다 인스턴스 하나 | 문서마다 파일 하나처럼 개수 제한 없음 |
| Reset All | 기본값으로 돌아감 | 전혀 건드리지 않음 |

| `IDataFileManager` 멤버 | 용도 |
| --- | --- |
| `GetDirectory(Type owner)` | 모듈 폴더입니다. `data/`에 owner 어셈블리에서 얻은 모듈 이름을 붙이므로 `ZYC.Framework.Modules.Notes`와 `ZYC.Framework.Modules.Notes.Abstractions`는 모두 `data/Notes/`가 됩니다. 그 밖의 어셈블리 이름은 그대로 사용됩니다. 폴더는 첫 쓰기 때 만들어집니다. |
| `OpenJsonFile<T>(options)` | 라이브러리 색인이나 기록 같은 JSON 파일 하나. |
| `OpenJsonFileSet<TKey, T>(optionsOf, comparer)` | 문서마다 하나처럼 키마다 JSON 파일 하나. `Get(key)`는 처음 사용할 때 파일을 열고, `Close(key)`는 기록한 뒤 해제합니다. |
| `FlushAll()` | 열린 모든 파일을 기록합니다. Host가 종료 시 호출하므로 모듈에서 직접 호출할 일은 거의 없습니다. |

`JsonFile<T>`, `JsonFileSet<TKey, T>`, `JsonFileOptions<T>`, `BlobFolder`는 `ZYC.CoreToolkit.Extensions.Persistence`에 있으며 `ZYC.Framework.Core`가 이미 참조합니다. 주요 `JsonFileOptions<T>` 속성:

| 속성 | 의미 |
| --- | --- |
| `Path` | 필수. 파일 경로이며 보통 `GetDirectory(...)` 아래에 둡니다. |
| `TypeInfo` | 소스 생성 `JsonSerializerContext`의 메타데이터. 난독화해도 JSON 이름이 바뀌지 않으므로 권장합니다. null이면 `SerializerOptions`를 사용합니다. |
| `CreateDefault` | 파일이 없거나 유효한 `T`가 아닐 때 쓰는 값. null이면 새 `T`입니다. |
| `Validate` | 방금 읽은 값을 검사합니다. 여기서 예외가 나면 파일을 읽을 수 없는 것으로 처리합니다. |
| `SaveDelay` | 0이면 변경할 때마다 기록합니다. 그 외에는 변경이 이 시간만큼 멈출 때까지 기다렸다가 기록합니다. |
| `OwnerContext` | null: 파일이 자체 잠금으로 값을 보호합니다. `ReadAsync`, `UpdateAsync`, `SetAsync`를 사용하고, 그 콜백에서 같은 파일을 다시 호출하지 마세요. 설정한 경우(보통 UI 컨텍스트): 값은 그 스레드에 속하며, 그 스레드에서 `LoadAsync`, `Value`, `Set`, `MarkChanged`를 사용합니다. |
| `OnError` | 호출자에게 throw할 수 없는 오류를 받습니다. null이면 `IDataFileManager`로 연 파일은 로그에 기록합니다. |

쓰기는 원자적입니다. 내용을 임시 파일에 쓴 뒤 제자리로 옮깁니다. 파일이 있지만 유효한 `T`가 아니면 `<file>.corrupt-<timestamp>`로 이름이 바뀌고 기본값이 사용됩니다. 잠겨 있는 등 아예 읽을 수 없는 파일은 대신 예외를 던지므로, 멀쩡할 수도 있는 데이터를 나중의 저장이 덮어쓰지 않습니다.

이미지나 오디오처럼 JSON에 맞지 않는 큰 콘텐츠는 `GetDirectory(...)`의 하위 폴더에 `BlobFolder`를 만듭니다. id마다 `{id}{extension}` 파일 하나를 저장하고 바로 기록하므로 `FlushAll()` 대상이 아닙니다.

이 API를 사용하는 저장소 예제는 [모듈 개발](module-development.md)을 참고하세요.

## 이벤트와 Toast

분리된 런타임 알림에는 `IEventAggregator`를 사용합니다.

```csharp
lifetimeScope.PublishEvent(new ReportsChangedEvent());
lifetimeScope.SubscribeEvent<ReportsChangedEvent>(OnReportsChanged, onUiThread: true);
```

사용자에게 보이는 임시 피드백에는 `IToastManager`를 사용합니다.

```csharp
toastManager.PromptMessage(ToastMessage.Info("Report exported.", localization: false));
toastManager.PromptException(exception);
```

이벤트는 조정용이고 Toast는 표시 피드백용입니다. Toast 메시지를 제어 흐름으로 사용하지 마세요.

## 드래그 앤 드롭

드래그 앤 드롭 동작은 `IDropActionProvider`로 기여합니다. Orchestrator는 모든 provider에 호환되는 `DropAction`을 요청하고, `CanRun()`으로 필터링하며, `Id`로 중복을 제거한 뒤 기본 동작을 실행하거나 picker를 표시합니다.

모듈이 dropped file, path, tab payload를 워크스페이스 인식 방식으로 처리해야 할 때 사용합니다. `DropContext`에는 target object, workspace id, modifier keys, screen point, cancellation token이 포함됩니다.

## Aspire 리소스

Aspire 확장 모듈은 `IExtensionResourcesProvider`를 등록합니다. `AspireService.Build(...)`는 모든 provider를 resolve하고 각 provider의 `ConfigureResources(builder)`를 호출합니다.

명령줄 child service는 `ICommandlineResourcesProvider`로 등록합니다.

```csharp
lifetimeScope.Resolve<ICommandlineResourcesProvider>()
    .Register(new CommandlineServiceOptions
    {
        Name = "reports-worker",
        WorkDirectory = workerDirectory,
        Command = "dotnet run"
    });
```

큰 인앱 UI가 아니라 Aspire Host가 시작해야 하는 sidecar service에 사용합니다.

## CLI 옵션

CLI는 모듈을 로드하고 root command를 확정하기 전에 `RegisterCommandLineOption(container, optionRegister)`를 호출합니다. 모듈이 자체 command-line switch를 필요로 할 때 사용합니다.

전체 스캐폴딩 명령은 관련 없는 flag에 끼워 넣지 말고, 내장 `zyc new`, `zyc new-module` 패턴처럼 명시적 subcommand를 사용합니다.

## 올바른 표면 선택

| 목표 | 사용 |
| --- | --- |
| 기능 뷰 열기 | URI + `ITabItemFactory` |
| 앱 명령 하나 추가 | 기존 main menu provider |
| 하나의 모듈 부모 아래 여러 명령 추가 | 모듈 소유 `IMainMenuItemsProvider` |
| 워크스페이스 작업 추가 | `IWorkspaceMenuManager` |
| 탭 헤더 동작 추가 | `ITabItemHeaderContextMenuItemView` |
| 가벼운 런타임 상태 표시 | Status bar provider |
| Tray/window 명령 추가 | `ITaskbarMenuManager` |
| 작은 설정 또는 상태 지속화 | `IConfig` / `IState` |
| 사용자가 만든 콘텐츠 지속화 | `IDataFileManager` |
| 런타임 동작 조정 | `IEventAggregator` |
| 사용자 피드백 표시 | `IToastManager` |
| dropped-file 동작 추가 | `IDropActionProvider` |
| sidecar service 시작 | Aspire resource provider |

<!--doc-l10n:end-->
