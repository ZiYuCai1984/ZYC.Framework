# 🚀 Release Notes - Version $(Version)

**Release Date:** $(ReleaseDate)

---

## 🆕 New Features

* Added the `vue` project template. `zyc new <Name> --template vue` creates the same project as `react`, but the front end is a Vue 3 app with single-file components, built with Vite and TypeScript; `npm run build` type-checks with `vue-tsc` before `vite build`. Building the project requires Node.js 20.19+ or 22.12+.
* The `minimal`, `modular`, `react` and `vue` templates now write a `mutex-id.override` file that holds the project name and is copied to the app's `settings` folder. The generated app gets its own single-instance mutex instead of the one that apps built on ZYC.Framework share by default. `zyc new` prints the id it wrote; pass `--no-mutex-override` to leave the file out.
* Tabs of a local file or folder now have an "Open In File Explorer" item in their header context menu. For a file it opens the containing folder in Windows Explorer and selects the file; for a folder it opens the folder.
* Added `IFileBackedTabItemInstance` (`ZYC.Framework.Abstractions.Tab`) for tabs that show a file. `DocumentUri` returns the tab's URI by default; a tab whose URI is an application route, such as `hexeditor/edit?file=...`, returns the file's URI instead. The text editor, text preview and hex editor tabs implement it, and "Open In File Explorer" uses it.
* Added `ExplorerTools.SelectFile(path)` (`ZYC.Framework.Core`), which opens the containing folder in Windows Explorer and selects the file.

---

## 🛠 Improvements

* The task manager, accounts, Chrome extensions and WebView2 scripts modules now keep their data in the data directory, which "Reset All" does not touch, instead of the settings directory:
  * Task records: `data/TaskManager/tasks.json`.
  * Account tokens: `data/Accounts/tokens`.
  * Chrome extension packages and the list of installed extensions: `data/ChromeExtensions/packages` and `data/ChromeExtensions/extensions.json`.
  * Userscripts, when `WebView2ScriptsConfig.ScriptsDirectory` is empty: `data/WebView2Scripts`.
* `ExplorerTools.OpenFolder` now quotes the path it passes to Windows Explorer, so a path with spaces or commas stays one argument.
* The `zyc` CLI now uses System.CommandLine 3.0.1. Its commands and options are unchanged.
* Updated `ZYC.CoreToolkit` to 4.1.1.

---

## 🐛 Fixes

* Fixed starting an app a second time bringing other running ZYC.Framework apps to the front. The window message that asks the running instance to show its window was registered under one name for every app; it is now registered per mutex id, so only instances of the same app respond.

---

## 🔄 Compatibility

* Existing data is not moved out of the settings directory. After upgrading:
  * Task history in `settings/tasks.json` is no longer shown. Move the file to `data/TaskManager/tasks.json` to keep it.
  * Account sign-ins saved in `settings/accounts` are no longer read, so users have to sign in again.
  * Extensions installed through the Chrome extensions module are no longer listed and have to be installed again. `settings/ChromeExtensions` can then be deleted.
  * Userscripts in `settings/WebView2Scripts` are no longer loaded. Move them to `data/WebView2Scripts`, or set `WebView2ScriptsConfig.ScriptsDirectory` to the old folder.
* `ChromeExtensionManagerConfig.InstalledExtensions` is obsolete and no longer read or written. Use `IChromeExtensionPackageManager.GetInstalledExtensions()`.
* Projects created with earlier templates still share the default single-instance mutex. To give one its own, add a `mutex-id.override` file with a unique id and copy it to the app's `settings` folder, as the new templates do. Keep the id short: the full mutex id, `<user name>-<package id>-<override>`, must not exceed 245 characters, or a second start no longer brings the running window to the front.
* The package now ships System.CommandLine 3.0.1 instead of 2.0.0-beta4, and its `nuget.targets` pins that version. A module that uses System.CommandLine must move to the 3.x API.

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
