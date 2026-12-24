# 🚀 Release Notes - Version $(Version)

**Release Date:** $(ReleaseDate)

---

## 🆕 New Features

* Added the `Codex`, `Codex.Accounts` and `Codex.Threads` modules. They share a local `codex app-server` process through `ICodexSession`.
  * Sign in with ChatGPT from **Codex → Account**. The title bar shows the current account. The status bar shows the remaining five-hour and weekly quotas when available.
  * Open **Codex → Home** to start a thread or resume one from the list grouped by working directory. Home saves the draft prompt and folder. Choose a model, reasoning effort and send shortcut (`Enter` or `Ctrl+Enter`).
  * Thread tabs load saved conversations, stream replies and command output, and show file diffs. You can copy your messages, send a follow-up or stop the current turn.
  * Review command and file change requests in the thread. Accept once, accept for the session or decline. The status bar links to threads waiting for approval outside the current view.
  * `ICodexSession.ObserveApprovals()` gives subscribers pending requests, then new ones. The session declines requests when there are no subscribers.
  * **Codex → RPC Log** pairs JSON-RPC requests with replies and filters them by thread or method. It keeps the latest 5,000 lines in memory.
* Use "Open In Default Browser" on a tab header's context menu to open its HTTP or HTTPS URL in the system browser.
* `ITabItemFactory.CanReuse(instance, uri)` lets a factory reuse an open tab across workspaces. It defaults to `IsSingle`. Codex uses it to open one tab per thread.
* `IWindowTitleExtendItem.Order` defaults to `0`. Lower values place items further left in the title bar. Ties preserve registration order.
* `SplitView.CollapsedSide` hides either pane and the splitter without changing `Ratio`.

---

## 🛠 Improvements

* Markdown code blocks now show a language label when available and a copy button. HTML `<pre>` blocks use the same view. Bold, italic and strikethrough can contain inline code, links and inline HTML.
* `ListBox`, `ListView` and `DataGrid` share hover and selection colors through `ZYC.Brushes.List.*`. Use `ZYC.Styles.ListBoxItem.Navigation` for a selection indicator in master/detail lists.
* The Web Browser menu item caches the home page favicon and picks up changes to `WebBrowserConfig.StartupUri` without a restart.
* `WebViewHostBase` now exposes `OnDedicatedWorkerCreated` for hosts that track WebView2 workers.
* `ZYC.Framework.Core` adds `StdioProcessHost` for child processes with redirected streams and `ObserveProperties`, `ObservePropertyChanged` and `ObserveCanExecuteChanged` for reactive subscriptions.
* The NuGet package includes `build/BuildShader.targets` to compile `Shaders/**/*.fx` into WPF pixel shader resources.
* Updated `ZYC.CoreToolkit` to 4.1.3 and added `ZYC.Codex.Protocol` 1.0.1-0.177.1.

---

## 🐛 Fixes

* Fixed a crash in "Close Other Tabs" caused by context menu items that still referenced closed tabs.
* Restart now flushes pending data files and saves configuration and state before launching the new process. It preserves quoted arguments and leaves the app running if you decline the UAC prompt.
* `ElementName` bindings now resolve within `PageBase` header and body content and within `SplitView` panes.
* Fixed a WPF styling issue that could leave the first control of each type unstyled. Data grid headers now preserve the original casing.
* Fixed emoji breaking Markdown emphasis. Symbols such as ✓, © and ™ now stay in the surrounding text font.

---

## 🔄 Compatibility

* **Breaking change.** `PageBase` and `SplitView` now derive from `Control` and use templates in `Themes/Generic.xaml`. Update code that assumes either is a `UserControl`. Use `BodyContent` and `HeaderAdditionContent` for pages and `LeftContent` and `RightContent` for split views.
* If you construct `RestartCommand` or `RestartAsAdminCommand` directly, pass `IDataFileManager` and `IToastManager` after `DesktopWindowState`. `WebBrowserMainMenuItem` now takes `ITabManager`, `WebBrowserConfig` and `WebBrowserState`.
* The optional Codex integration requires the Codex CLI. It looks for `codex.exe` on `PATH`, then in the default global npm installation of `@openai/codex`.
* When starting or resuming a thread, `CodexConfig.Sandbox` and `CodexConfig.ApprovalPolicy` override `sandbox_mode` and `approval_policy` in `config.toml`. The defaults are `workspace-write` and `on-request`.

---

## 📦 Installation

```bash
dotnet add package ZYC.Framework.Alpha --version $(Version)
dotnet tool install --global ZYC.Framework.CLI --version $(Version)
```

---

## 📚 Resources

* 📖 [Documentation]($(DocumentUrl))
* 🐞 [Report an Issue]($(IssuesUrl))

---

**Thank you for trying out ZYC.Framework.Alpha!**
Your feedback will help shape future releases.
