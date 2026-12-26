# 🚀 Release Notes - Version $(Version)

**Release Date:** $(ReleaseDate)

---

## 🆕 New Features

* Use **Codex → Recent Threads** to reopen conversations from any working directory, even after restarting the app.
* Follow a file link in a Codex reply to open the source in a tab. Relative paths resolve from the thread's working directory. A link such as `src/ZYC.Framework.CLI/Program.cs#L36-L49` selects the referenced lines in the text preview.
* Right-click the star next to the address bar and choose **Manage Starred Items** to reorder or remove shortcuts from the title bar.
* Extend `zyc` with tools on `PATH`. For example, place `zyc-deploy.exe` on `PATH` and run `zyc deploy staging`. The CLI passes `staging` to the tool and returns its exit code. It also supports `.cmd` and `.bat` files.
* Run `zyc list` to see built-in commands and the resolved paths of external tools. Built-in commands and their aliases take precedence.

---

## 🛠 Improvements

* Completed Codex turns keep the final answer visible and group progress messages, commands and file changes under **Worked for …**. Expand the group to review output and diffs.
* If a text file is already open in a preview tab, following a link to it focuses that tab and selects the requested lines, even across workspaces.
* The Codex menu shows the protocol version used by the host.
* Hover over a starred shortcut in the title bar to see its URI.
* Updated `ZYC.CoreToolkit` to 4.1.4 and `ZYC.Codex.Protocol` to 1.0.1-0.180.0.

---

## 🐛 Fixes

* Clicking or selecting text in a Markdown code block no longer causes the surrounding page to jump.
* Fixed a bug that could send streamed replies and command output to the wrong Codex turn when two turns shared an item ID.

---

## 🔄 Compatibility

* **Breaking change.** Custom implementations of `IStarQuickBarItemsProvider` must implement `MoveUp(StarQuickBarItem item)` and `MoveDown(StarQuickBarItem item)`.
* The built-in starred items provider now accepts only `StarQuickBarItem` instances. Use `CreateQuickMenuItem(uri, icon)` to create an item before calling `AttachItem`.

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
