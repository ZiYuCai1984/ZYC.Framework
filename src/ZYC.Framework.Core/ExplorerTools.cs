using System.Diagnostics;
using ZYC.Framework.Abstractions.Tab;

namespace ZYC.Framework.Core;

public static class ExplorerTools
{
    /// <summary>
    ///     Opens a folder in Windows Explorer.
    /// </summary>
    public static void OpenFolder(string path)
    {
        Process.Start("explorer.exe", path);
    }

    /// <summary>
    ///     Opens a folder in a built-in file explorer tab, or in Windows Explorer
    ///     when <paramref name="useBuiltInFileExplorer" /> is <see langword="false" />.
    /// </summary>
    public static void OpenFolder(ITabManager tabManager, string path, bool useBuiltInFileExplorer)
    {
        if (useBuiltInFileExplorer)
        {
            _ = tabManager.NavigateAsync(path);
            return;
        }

        OpenFolder(path);
    }
}
