using System.Diagnostics;
using System.IO;
using ZYC.CoreToolkit;
using ZYC.Framework.Abstractions;

namespace ZYC.Framework;

internal partial class AppContext
{
    string IAppContext.GetLogsDirectory()
    {
        return GetLogsDirectory();
    }

    string IAppContext.GetDataDirectory()
    {
        return GetDataDirectory();
    }

    string IAppContext.GetAppRootDirectory()
    {
        return GetAppRootDirectory();
    }

    string IAppContext.GetCurrentDirectory()
    {
        return GetCurrentDirectory();
    }

    public string GetTempPath()
    {
        return Path.GetTempPath();
    }

    string IAppContext.GetProcessFileName()
    {
        return GetProcessFileName();
    }

    string IAppContext.GetProcessFilePath()
    {
        return GetProcessFilePath();
    }

    string IAppContext.GetArgumentString()
    {
        return GetArgumentString();
    }

    public static string GetLogsDirectory()
    {
        return Path.Combine(GetAppRootDirectory(), "logs");
    }

    public static string GetAppRootDirectory()
    {
        var current = GetCurrentDirectory();

        var directory = new DirectoryInfo(current);
        return directory.Parent!.FullName;
    }

    public static string GetCurrentDirectory()
    {
        return IOTools.GetExecutingFolder();
    }

    public static string GetSettingsDirectory()
    {
        return Path.Combine(GetAppRootDirectory(), "settings");
    }

    public static string GetDataDirectory()
    {
        return Path.Combine(GetAppRootDirectory(), "data");
    }

    public static string GetProcessFileName()
    {
        var fullFileName = Process.GetCurrentProcess().MainModule!.FileName;
        return Path.GetFileName(fullFileName);
    }

    public static string GetProcessFilePath()
    {
        var path = Process.GetCurrentProcess().MainModule!.FileName;
        return path;
    }

    public static string GetArgumentString()
    {
        //!WARNING Do not join Environment.GetCommandLineArgs(): its items are unquoted, so an argument with spaces
        //!WARNING would be split in the new process. Environment.CommandLine quotes them; drop its program token.
        var commandLine = Environment.CommandLine;
        var programEnd = commandLine.StartsWith('"')
            ? commandLine.IndexOf('"', 1)
            : commandLine.IndexOf(' ');

        return programEnd < 0
            ? string.Empty
            : commandLine[(programEnd + 1)..].TrimStart();
    }
}