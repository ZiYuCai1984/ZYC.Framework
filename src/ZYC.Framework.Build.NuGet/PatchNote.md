# 🚀 Release Notes - Version $(Version)

**Release Date:** $(ReleaseDate)

---

## 🆕 New Features

* **Settings** and **Secrets** now share a two-pane editor. Select a group on the left to jump to it, or scroll through the settings on the right. The group list follows your position.
* Search by group or property name. A marker highlights values that differ from their defaults. Use the reset button beside a setting to restore just that value.
* Copy or star the address to reopen a filtered view at a specific group. Both pages use `?q=` for the search and `#` for the group. Searching and scrolling leave navigation history unchanged.
* Left clicks in WPF windows now show a brief fireworks effect. It's on by default. Open `zyc://settings/?q=fireworks#AppConfig` and turn off `EnableClickFireworks` to disable it immediately.

---

## 🛠 Improvements

* If a JSON edit is invalid, the editor keeps your draft when you leave the field so you can correct it.
* Edit individual entries in string arrays directly. In **Secrets**, use the lock button to reveal or hide each value.
* Single-line text boxes and combo boxes now share a minimum height of 32 and center their contents vertically.

---

## 🐛 Fixes

* Starred shortcuts now distinguish addresses that differ only by their fragment. You can star two groups on the same page and remove either shortcut independently.
* The borderless style for the Codex activity toggle no longer overrides toggle button borders throughout the app.

---

## 🔄 Compatibility

* **Breaking change for module authors.** Removed `ISettingsManager.GetSettingGroupsWithoutHidden()`, `ISettingsManager.CreateSettingGroups<T>()`, `SettingGroup`, `SettingItem` and `MultilineText`. The `[MultilineText]` attribute remains available.
* To migrate, pass the configurations you want to expose to `ISettingsEditorFactory.Create(configs)`. Call `GetGroups()` on the editor to access `SettingEditorGroup` and `ISettingEditorItem`. Dispose the editor when the page closes.
* If you construct `SettingsManager` directly, its constructor now takes only `IConfig[]`, `IAppContext` and `ILifetimeScope`.
* Custom tabs can opt into `INavigableTabItemInstance.TracksViewStateInUri` or `TracksPositionInFragment` to track view state or scroll position without adding history entries. Both default to `false`.

---

## 📦 Installation

```bash
dotnet add package ZYC.Framework.Alpha --version $(Version)
dotnet tool install --global ZYC.Framework.CLI --version $(Version)
```

---

## 📚 Resources

* 📖 [Documentation]($(DocumentUrl))
* 🤖 [Codex integration guide](https://github.com/ZiYuCai1984/ZYC.Framework/blob/v$(Version)/docs/codex.md)
* 🐞 [Report an Issue]($(IssuesUrl))

---

**Thank you for trying out ZYC.Framework.Alpha!**
Your feedback will help shape future releases.
