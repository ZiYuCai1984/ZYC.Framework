using System.IO;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.CLI.Abstractions;

namespace ZYC.Framework.Modules.CLI;

internal static class CLIIconTools
{
    /// <summary>
    ///     Caches the icon of <see cref="CLIConfig.StartupCommandLine" /> in <see cref="CLIState" />,
    ///     unless it is already cached for the same command line.
    /// </summary>
    public static void UpdateIcon(CLIConfig cliConfig, CLIState cliState)
    {
        var commandLine = cliConfig.StartupCommandLine;
        if (string.Equals(cliState.StartupCommandLine, commandLine, StringComparison.Ordinal)
            && cliState.Icon != CLIModuleConstants.Icon)
        {
            return;
        }

        cliState.Icon = TryGetIconPngBase64(commandLine) ?? CLIModuleConstants.Icon;
        cliState.StartupCommandLine = commandLine;
    }

    private static string? TryGetIconPngBase64(string commandLine)
    {
        try
        {
            var path = TryResolveExecutablePath(commandLine);
            return path == null ? null : ShellIconBase64.TryGetIconPngBase64(path);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    ///     Resolves the executable of a command line the way CreateProcess does: the first (optionally quoted) token,
    ///     with ".exe" appended when it has no extension, searched in the app, current, system and Windows folders
    ///     and then in PATH.
    /// </summary>
    private static string? TryResolveExecutablePath(string commandLine)
    {
        var text = commandLine.Trim();
        if (text.Length == 0)
        {
            return null;
        }

        string fileName;
        if (text[0] == '"')
        {
            var end = text.IndexOf('"', 1);
            fileName = end < 0 ? text[1..] : text[1..end];
        }
        else
        {
            var end = text.IndexOfAny([' ', '\t']);
            fileName = end < 0 ? text : text[..end];
        }

        if (string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        if (!Path.HasExtension(fileName))
        {
            fileName += ".exe";
        }

        if (Path.IsPathRooted(fileName))
        {
            return File.Exists(fileName) ? fileName : null;
        }

        var directories = new[]
            {
                AppContext.BaseDirectory,
                Environment.CurrentDirectory,
                Environment.SystemDirectory,
                Environment.GetFolderPath(Environment.SpecialFolder.Windows)
            }
            .Concat((Environment.GetEnvironmentVariable("PATH") ?? "")
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

        return directories
            .Select(directory => Path.Combine(directory, fileName))
            .FirstOrDefault(File.Exists);
    }
}
