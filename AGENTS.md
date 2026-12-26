# Agent Guide for ZYC.Framework

This file defines house rules for any AI/code assistant working in this repository.
It applies to the entire repository unless the user explicitly overrides it.

## Scope
- Applies to all directories under this repository root.
- Higher-precedence instructions may appear in subfolders (additional AGENTS.md files).

## Review Focus (Do)
- Prioritize API design, naming consistency, visibility, dependency boundaries, and correctness.
- Prefer minimal, surgical changes aligned with existing architecture and style.
- Provide module dependency graphs as Mermaid when requested (graph TD).
- Keep explanations concise and action-oriented.

## Out-of-Scope Topics (Don’t)
- Do NOT suggest enabling or changing code analyzers, StyleCop/FXCop/Roslyn rules, or linting tools.
- Do NOT discuss or recommend modifying `RunAnalyzersDuringBuild` (treat its current value as a given).
- Do NOT propose changes to the build pipeline, CI, or solution-wide props/targets unless the user asks.
- Do NOT introduce large new dependencies or frameworks without an explicit request.

## Technology Boundaries
- Abstractions projects target `net10.0` with `UseWPF=false`.
- It is acceptable to reference `System.Windows.Input.ICommand` from Abstractions; this does not require a Windows TFM. Do not propose moving it or changing TFMs unless asked.

## Testing Architecture
- Automated tests are maintained in a private external repository that references this repository as a Git submodule.
- The absence of test projects in this repository is intentional and must not be reported as a testing gap.
- Do not add test projects to this repository unless the user explicitly asks.
- When reporting verification, distinguish between external tests not being run for the current task and automated tests not existing.

## C# Conventions
- Interfaces: `I` prefix, PascalCase (e.g., `IUpdateManager`).
- Name constructor-injected dependencies after their declared type. Drop only the conventional `I` prefix of an interface and keep module prefixes and role suffixes. Use camelCase for the parameter and PascalCase for the corresponding property (e.g., `ITabManager tabManager` → `TabManager`, `CodexAccountManager codexAccountManager` → `CodexAccountManager`).
- Methods: PascalCase; async methods must end with `Async` when returning `Task`/`ValueTask`.
- Events and DTOs: PascalCase; avoid typos. For TaskManager events, use the pattern `ManagedTask*Event` (e.g., `ManagedTaskCompletedEvent`, `ManagedTaskFaultedEvent`, `ManagedTaskCreationFaultedEvent`).
- Namespaces: file-scoped; match folder structure where practical.
- Avoid adding `sealed` unless it is required for correctness, API contract, or an explicit user request.
- Do NOT write calls to `ArgumentNullException.ThrowIfNull`.
- Collections: use arrays (`T[]`) for collection-typed return values, properties, fields, and parameters, including public APIs in `*.Abstractions`; do not use `IReadOnlyCollection<T>` or `IReadOnlyList<T>`. Call `ToArray()` where the collection is produced, so callers get a snapshot rather than a live view such as `Dictionary.Values`.
- Commands: register with `[RegisterSingleInstance]` unless the command must hold per-instance state. Bind them in XAML with `{markupEx:LifetimeScopeResolve commands:XxxCommand}` rather than injecting them into views; put CanExecute triggers in the command, keyboard shortcuts in `KeyBinding`s, and cross-view refreshes in `IEventAggregator` events.
- Disposal: when a class owns more than one disposable (owned dependencies, subscriptions, `OnFirstLoaded` handles), collect them in a `private CompositeDisposable CompositeDisposable { get; } = new();` with `.DisposeWith(CompositeDisposable)` where each is assigned or created, and call `CompositeDisposable.Dispose()` in `Dispose`. A `CancellationTokenSource` stays outside it: call `Cancel()` and `Dispose()` on it first, since disposing does not cancel.
- XML docs: required for public APIs in `*.Abstractions` projects; optional elsewhere.

## XAML & UI
- Prefer `Grid` or `StackPanel` for WPF layouts. Use `DockPanel` only when its docking behavior is necessary.
- Keep module XAML focused on layout, data binding, and interaction. Prefer existing framework controls (e.g., `buttons:IconButton`), converters, default styles, and theme resources. Avoid hard-coded colors, font settings, and other visual overrides.
- Define a local `Style` or replace a `ControlTemplate` only when required behavior cannot be expressed with the framework defaults and bindings. When extending a control style, use `BasedOn` to preserve the default style where available.
- Lists and grids: rely on the framework list styles (`src/ZYC.Framework/Styles/Lists.xaml`) and the `ZYC.Brushes.List.*` theme tokens. Do not set item selection or hover colors locally.
  - Master/detail lists whose selection drives another view: `ItemContainerStyle="{StaticResource ZYC.Styles.ListBoxItem.Navigation}"`.
  - A local `ItemContainerStyle` or `RowStyle` must use `BasedOn` the default style (e.g., `BasedOn="{StaticResource {x:Type ListBoxItem}}"`); without it the item falls back to the system theme.
  - Use `ListBox` for lists whose items open something on click; reserve `DataGrid` for tabular or editable data.
- Do not split a view into additional `UserControl`s unless the part is reused elsewhere or the user asks for it.
- Do NOT add keyboard shortcuts in XAML or code unless the user explicitly requests or approves them.
- Do NOT add tooltips (`ToolTip`, `ToolTipService.*`) or `AutomationProperties.*` (e.g., `AutomationProperties.Name`, `AutomationProperties.AutomationId`) in XAML or code unless the user explicitly asks for or approves them. Leave existing usages unchanged unless asked.

## XAML Layout
- Build layouts by nesting. Each `Grid` splits space along ONE axis only: define either `RowDefinitions` or `ColumnDefinitions`, never both. Usually 2–3 parts per level.
- Do NOT merge cells with `Grid.RowSpan` / `Grid.ColumnSpan`. A span means those cells are not one grid: put a nested `Grid` in that cell instead.
- Exceptions:
  1. A true 2D table whose columns must align across rows (e.g., label/value forms). Prefer nested rows with `Grid.IsSharedSizeScope` + `SharedSizeGroup` first.
  2. An overlay or background layer covering the whole grid.
- Why: each level maps to one visual region, so changing one region never shifts `Grid.Row`/`Grid.Column` indexes elsewhere, and any region can be moved into a UserControl or DataTemplate unchanged.
- After writing XAML, check: no `Grid` has both definition kinds, and every span is one of the exceptions.

Do:

```xml
<Grid>
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto" />
        <RowDefinition />
    </Grid.RowDefinitions>
    <Grid Grid.Row="0">
        <Grid.ColumnDefinitions>
            <ColumnDefinition />
            <ColumnDefinition Width="Auto" />
            <ColumnDefinition />
        </Grid.ColumnDefinitions>
        <!-- header items -->
    </Grid>
    <!-- Grid.Row="1": content -->
</Grid>
```

Don't: one `Grid` with both `RowDefinitions` and `ColumnDefinitions`, then `Grid.ColumnSpan="3"` on the content row.

## UI Text, State & Error Reporting
Users of this framework are professional developers. Optimize for signal, not hand-holding.
- UI text: minimal and terse. Do not narrate progress steps (e.g., "Connecting to local Codex…", "Please complete sign-in in the browser"), reassure (e.g., "Credentials are kept"), or restate what a control already shows. Disabling the relevant controls while busy is usually enough; no text beats redundant text.
- State: expose typed state (`enum`/`bool`) from runtime classes. Do NOT add `string Status`/`StatusText`/`Message` properties that methods assign imperatively. If a label is needed, map state to text in one place (XAML `DataTrigger` or converter), not at each call site.
- Data the user must act on (e.g., a device code or an auth URL) is state, not status text; keep showing it.
- Errors: do NOT store exceptions or messages in `Error`/`LastError`/`*Error` properties for binding, and do NOT add error `TextBlock`s or banners. Report failures through `IToastManager`:
  - Unexpected failures: `ToastManager.PromptException(ex, Logger)` (logs and toasts).
  - Expected failures and validation: `ToastManager.PromptMessage(ToastMessage.Warn("..."))`.
  - Show the original exception; do not rewrite it into a friendly message.
- Where to catch: runtime/service classes let exceptions propagate; do not catch and convert them to strings. Catch once at the user-action boundary (command, event handler) and toast there. For work without a caller (event subscriptions, reconnects), catch and toast at that entry point.
- User-initiated cancellation is not an error: ignore `OperationCanceledException` silently.
- Do NOT fire-and-forget (`_ = FooAsync()`) unless the called method handles its own exceptions.

## Language & Localization
- Write all new UI text, toast and exception messages, log messages, and code comments in English unless the user explicitly asks for another language.
- Do NOT add localization unless the user explicitly asks for it: no `{localizations:L ...}` markup, `ILocalizationer` calls, or entries in language resource files. Use plain English literals. Leave existing localization usages unchanged unless asked.
- This does not apply to documentation templates, which follow the Documentation Templates section.

## Reuse Framework Facilities
- Before adding a dialog, command base, notification surface, converter, control, or helper, search `ZYC.Framework.Abstractions` and `ZYC.Framework.Core` for an existing one and use it.
- Common entry points: `IToastManager` (notifications), `IDialogManager` (dialogs), `AsyncCommandBase` (async commands), `ZYC.Framework.Core.Converters`, and `buttons:IconButton`.

## Files
- New files must use `CRLF` line endings and `UTF-8 with BOM` encoding.

## Documentation Templates
- For generated `README*.md` and `docs/*`, first read `src/ZYC.Framework.Build.Doc/AGENTS.md` and edit the corresponding source under `src/ZYC.Framework.Build.Doc/Templates/` (`README/` or `docs/`), keeping existing locales aligned. Do not directly edit generated files unless the user explicitly requests an output-only hotfix; regenerate outputs only when explicitly requested.

## Safety & Change Policy
- Do not proactively filter, mask, or redact sensitive parameters unless the user explicitly requests it.
- When renaming types, update file names and all references across the solution.
- Preserve existing target frameworks, output paths, and packaging structure.
- Prefer additive and backward-compatible changes unless the user approves breaking changes.
- Avoid running tests or local builds unless the user explicitly asks for them.

## Response Style for Assistants
- Be concise and specific; avoid filler.
- When delivering diagrams, use Mermaid `graph TD`.
- When listing files/paths in responses, use absolute or repo-root relative paths.

## Exceptions
- If the user explicitly asks for analyzer/build/CI discussion or changes, you may cover them for that request only.
