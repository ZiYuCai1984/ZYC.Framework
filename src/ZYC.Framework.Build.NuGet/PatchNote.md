# 🚀 Release Notes - Version $(Version)

**Release Date:** $(ReleaseDate)

---

## 🆕 New Features

* Added constants for the order of the built-in menu items, so extensions can place their items relative to them, for example `Order => TabItemHeaderContextMenuItemOrder.Close + 5`:
  * `TabItemHeaderContextMenuItemOrder` (`ZYC.Framework.Abstractions.Tab`) for the tab header context menu.
  * `TaskbarMenuPriority` (`ZYC.Framework.Abstractions.TaskbarMenu`) for the tray icon menu.
  * `ViewMainMenuPriority` and `AboutMainMenuPriority` (`ZYC.Framework.Abstractions.MainMenu`) for the items of the "View" and "About" main menus. The "About" menu groups items by `AboutMainMenuAnchors` first; the priority orders items within a group.
* Added `TabItemHeaderContextMenuItemBase` (`ZYC.Framework.Core.MenuItems`), the base class for tab header context menu items. Its constructor receives the tab whose header was clicked, exposes it as `TabItemInstance`, and uses it as the default `CommandParameter`, so a command item only sets `Header` and `Command` in XAML.
* Added helpers for code that modules used to repeat:
  * `IAppBusyWindow.RunAsync(title, action)` shows the busy window with an indeterminate progress bar while the action runs.
  * `IToastManager.PromptException(exception, logger)` logs an exception and shows it as a toast. Overloads accept `IAppLogger` and `ILogger`.
  * `FrameworkElementTools.OnFirstLoaded(element, action)` runs an action once, the first time the element is loaded, or immediately when it is already loaded.
  * `ReactiveExtensions.SubscribeFilterChanged(...)` calls back on the UI thread after the given properties stop changing for 250 ms, for search boxes that filter a collection view.
  * `ExplorerTools.OpenFolder(...)` opens a folder in Windows Explorer, or in a built-in file explorer tab.
  * `DebouncedFileWatcher` watches a single file and calls back on the dispatcher thread once the file stops changing.
  * `SettingGroup.MatchesFilter(filterText)` matches a filter text against the group name and its setting names.

---

## 🛠 Improvements

* Tab header context menu items are now created each time the menu opens, with the current tab passed to their constructor. They no longer bind to `PlacementTarget.DataContext`, which removes the binding errors this caused, and the "Move To" item builds its workspace list when the menu opens instead of polling for the tab every 100 ms.
* The `react` project template's `ClientApp/tsconfig.json` now also includes `vite.config.ts`.

---

## 🐛 Fixes

* Fixed the tray icon menu not using the MahApps menu styles. The menu skipped application resources (`InheritanceBehavior.SkipToThemeNext`), so `MahApps.Styles.ContextMenu` was never found and the menu items lost their MahApps brushes.
* Fixed "Reset All" in the Settings module dropping installed NuGet modules. `NuGetModuleState` is now marked `[SkipReset]`: resetting it left the modules loaded but shown as not installed, so they could not be uninstalled, and the next install rebuilt `nuget.module.assets.json` without them.

---

## 🔄 Compatibility

* `ContextMenuItemBase` (`ZYC.Framework.Core.MenuItems`) is replaced by `TabItemHeaderContextMenuItemBase`. To migrate a tab header context menu item:
  * Change the XAML root to `TabItemHeaderContextMenuItemBase`.
  * Add a constructor that takes an `ITabItemInstance`, passes it to `base(...)`, and calls `InitializeComponent()`. Remove `InternalOnMenuItemBaseLoaded`.
  * Change `Order` to `public override int Order`.
  * Remove the `CommandParameter="{Binding PlacementTarget.DataContext, RelativeSource={RelativeSource AncestorType=ContextMenu}}"` binding and use `TabItemInstance` instead.
  * The item is created again every time the menu opens, so do not keep state between openings. Assign values in code rather than binding to plain CLR properties of the item: such a binding keeps the item alive.
* Renamed `FullScreennCommandExecutedEvent` to `FullScreenCommandExecutedEvent`.
* Renamed `IStarQuickBarItemsProvider.CheckIsStared` to `CheckIsStarred`.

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
