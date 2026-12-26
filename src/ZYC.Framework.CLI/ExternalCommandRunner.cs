using System.Diagnostics;
using System.Text;

namespace ZYC.Framework.CLI;

internal static class ExternalCommandRunner
{
    public static async Task<int> RunAsync(string commandPath, string[] args)
    {
        var startInfo = CreateStartInfo(commandPath, args);
        using var process = Process.Start(startInfo)!;
        await process.WaitForExitAsync();
        return process.ExitCode;
    }

    private static ProcessStartInfo CreateStartInfo(string commandPath, string[] args)
    {
        if (commandPath.EndsWith(".cmd", StringComparison.OrdinalIgnoreCase)
            || commandPath.EndsWith(".bat", StringComparison.OrdinalIgnoreCase))
        {
            return CreateBatchStartInfo(commandPath, args);
        }

        var startInfo = new ProcessStartInfo(commandPath) { UseShellExecute = false };
        foreach (var arg in args)
        {
            startInfo.ArgumentList.Add(arg);
        }

        return startInfo;
    }

    private static ProcessStartInfo CreateBatchStartInfo(string commandPath, string[] args)
    {
        var startInfo = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cmd.exe"))
        {
            UseShellExecute = false
        };

        var commandLine = new StringBuilder().Append('"').Append(commandPath).Append('"');
        foreach (var arg in args)
        {
            commandLine.Append(' ');
            AppendBatchArgument(commandLine, arg);
        }

        var command = commandLine.ToString();
        if (command.Contains('%'))
        {
            // cmd expands the line once before running either command. Remove the temporary
            // variable before the script starts and leave literal percent signs untouched.
            var variable = "ZYC_CLI_COMMAND";
            while (startInfo.Environment.ContainsKey(variable))
            {
                variable += "_";
            }

            var clear = $"set \"{variable}=\" & ";
            // cmd silently ignores oversized environment variables and could report success.
            if (clear.Length + command.Length > 8191)
            {
                throw new ArgumentException("The batch command line is too long.");
            }

            startInfo.Environment[variable] = command;
            command = $"{clear}%{variable}%";
        }

        // /s strips the outer quotes, leaving the script path and individual arguments quoted.
        startInfo.Arguments = $"/d /s /v:off /c \"{command}\"";
        return startInfo;
    }

    private static void AppendBatchArgument(StringBuilder commandLine, string arg)
    {
        if (arg.Contains('\r') || arg.Contains('\n'))
        {
            throw new ArgumentException("Batch file arguments cannot contain line breaks.");
        }

        if (arg.Length > 0 && arg.All(c =>
                char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' or ':' or '/' or '\\'))
        {
            commandLine.Append(arg);
            return;
        }

        // Keep shell metacharacters inside quotes, including when a script forwards %* to a native tool.
        commandLine.Append('"');
        var backslashes = 0;
        foreach (var c in arg)
        {
            if (c == '"')
            {
                commandLine.Append('\\', backslashes).Append('"');
            }

            commandLine.Append(c);
            backslashes = c == '\\' ? backslashes + 1 : 0;
        }

        commandLine.Append('\\', backslashes).Append('"');
    }
}
