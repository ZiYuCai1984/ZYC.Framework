using System.Text.RegularExpressions;

namespace ZYC.Framework.CLI;

internal static class ExternalCommandResolver
{
    private const string Prefix = "zyc-";

    private static readonly string[] Extensions = [".exe", ".cmd", ".bat"];
    private static readonly Regex CommandNameRegex = new(@"\A[a-zA-Z0-9][a-zA-Z0-9_-]*\z");

    public static string? Resolve(string commandName)
    {
        if (!CommandNameRegex.IsMatch(commandName))
        {
            return null;
        }

        foreach (var directory in GetSearchDirectories())
        {
            var path = ResolveInDirectory(directory, commandName);
            if (path != null)
            {
                return path;
            }
        }

        return null;
    }

    public static (string Name, string Path)[] GetCommands()
    {
        var commands = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var directory in GetSearchDirectories())
        {
            foreach (var file in GetCommandFiles(directory))
            {
                var name = Path.GetFileNameWithoutExtension(file)[Prefix.Length..];
                if (!CommandNameRegex.IsMatch(name) || commands.ContainsKey(name))
                {
                    continue;
                }

                // Directory enumeration order must not decide which extension wins.
                var path = ResolveInDirectory(directory, name);
                if (path != null)
                {
                    commands.Add(name, path);
                }
            }
        }

        return commands.OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
            .Select(pair => (pair.Key, pair.Value))
            .ToArray();
    }

    private static string? ResolveInDirectory(string directory, string commandName)
    {
        foreach (var extension in Extensions)
        {
            var path = Path.Combine(directory, Prefix + commandName + extension);
            if (File.Exists(path))
            {
                return path;
            }
        }

        return null;
    }

    private static string[] GetSearchDirectories()
    {
        var path = Environment.GetEnvironmentVariable("PATH") ?? "";
        return path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(entry => entry.Trim().Trim('"'))
            .Where(directory => Path.IsPathFullyQualified(directory))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static string[] GetCommandFiles(string directory)
    {
        try
        {
            return Directory.EnumerateFiles(directory, Prefix + "*")
                .Where(file => Extensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                .ToArray();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // PATH can contain missing or inaccessible directories.
            return [];
        }
    }
}
