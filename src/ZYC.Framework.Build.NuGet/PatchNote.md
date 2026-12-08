# 🚀 Release Notes - Version $(Version)

**Release Date:** $(ReleaseDate)

---

## 🆕 New Features

* Added the `WebView2Scripts` module, a userscript manager for WebView2 hosts. It watches a folder of `*.js` files and injects the enabled ones into every `WebViewHostBase`:
  * A script declares itself in a `==UserScript==` header with `@name`, `@version`, `@description`, `@match`/`@include`, `@exclude`, `@run-at` (`document-start`, `document-end` or `document-idle`) and `@noframes`. A pattern is a glob where `*` matches any text, `*` or `<all_urls>` for every URL, or a regular expression written as `/source/flags`.
  * Scripts run in the page's main world, like `@grant none`. `@require`, `@resource` and `@grant` values other than `none` are not supported; the module reports them as problems of the script.
  * The folder is the source of truth: files added, edited, renamed or deleted there are picked up automatically, and a page that a changed script acts on is reloaded (`WebView2ScriptsConfig.ReloadMatchingPagesOnChange`). The folder defaults to `WebView2Scripts` in the settings directory; set `WebView2ScriptsConfig.ScriptsDirectory` to use another one.
  * The "WebView2 Scripts" page in the Extensions menu lists the scripts and the problems found in their headers, enables or disables them, creates a new script from a template, opens a script in the text editor, and opens the folder.
  * Other modules can manage the scripts through `IWebView2ScriptsManager` (`ZYC.Framework.Modules.WebView2Scripts.Abstractions`).
* Added `IWebView2ScriptsProvider` and `IWebView2Script` (`ZYC.Framework.Abstractions.WebView2`), so any module can supply scripts to WebView2 hosts. `WebViewHostBase` injects the scripts of every registered provider before the first navigation, and again whenever a provider raises `ScriptsChanged`. The menu bar shows a "Scripts" button that lists the scripts matching the current page; clicking one opens its `NavigateUri`.
* `WebViewHostBase` now installs the framework's private browser extensions into its WebView2 profile before the first navigation. They are embedded in `ZYC.Framework.WebView2`, and the `key` in each `manifest.json` pins the extension id. This release ships a placeholder `ZYC.Framework WebViewHost` extension.
* WebView2 hosts add a "Show Menu Bar" check item to the page's context menu, which shows or hides the menu bar. `IsMenuBarVisible` now has a public setter.
* Added a data directory for content that users create, such as libraries, documents and histories, as opposed to the configuration and state kept in the settings directory:
  * `IAppContext.GetDataDirectory()` returns the `data` folder under the app root. Resetting the settings does not touch it.
  * `IDataFileManager` (`ZYC.Framework.Core`) opens JSON data files: `OpenJsonFile<T>` for a single file and `OpenJsonFileSet<TKey, T>` for one file per key, such as one per document. A file is read on first use and saved after changes, and the pending changes of every open file are written when the app exits. `GetDirectory(owner)` returns the folder of the module that a type belongs to.
* Added helpers:
  * `EnumerableToVisibilityConverter` (`ZYC.Framework.Core.Converters`) shows an element when a collection has items. Set `Reverse` to invert it.
  * `ShellIconBase64.TryGetIconPngBase64(path)` gets the shell icon of a file, such as an executable, or of a folder as a Base64-encoded PNG.

---

## 🛠 Improvements

* CLI tabs and the CLI item in the Tools menu now show the icon of the executable in `CLIConfig.StartupCommandLine`. The executable is looked up the way Windows runs a command line, `PATH` included; the icon is cached in `CLIState` and updated when the setting changes. A tab started with its own command line keeps the default icon.
* When a URI reuses a single-instance tab but differs from the tab's own URI, for example by a query that selects an item, the tab manager now passes it to `INavigableTabItemInstance.TryNavigateAsync`. A failure is logged and the tab stays as it was.
* The Edge DevTools Welcome tab and its "Show Welcome after each update" option are now turned off for WebView2 hosts.
* The project templates now set the version of `ZYC.CoreToolkit.Extensions.Persistence`, so a project can reference it without a version.
* Updated `ZYC.CoreToolkit` to 4.0.9.

---

## 🔄 Compatibility

* `IAppContext` has a new member, `GetDataDirectory()`. A class outside the framework that implements `IAppContext` must add it.
* `WebViewHostBase` now injects the scripts of registered `IWebView2ScriptsProvider`s, installs the private browser extensions, adds "Show Menu Bar" to the page's context menu, and writes the DevTools preferences into its User Data Folder. A host that must not do one of these overrides the matching property to return `false`: `IsWebView2ScriptsEnabled`, `IsPrivateBrowserExtensionsEnabled`, `IsMenuBarToggleInContextMenu` or `IsDevToolsWelcomeDisabled`. Browser extensions belong to a WebView2 profile, so a host that must not run them also needs its own `WebView2UserDataFolder`.
* `SelfProxyWebViewHostBase` now creates its WebView2 environment with `AreBrowserExtensionsEnabled = true`.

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
