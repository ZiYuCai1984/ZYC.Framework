<p align="center">
  <a href="./extension-points.md">English</a> |
  <a href="./extension-points.ja.md">日本語</a> |
  <a href="./extension-points.zh-CN.md">简体中文</a> |
  <a href="./extension-points.zh-TW.md">繁體中文</a> |
  <a href="./extension-points.ko.md">한국어</a> |
</p>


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
