using System.IO;
using System.Runtime.InteropServices;

namespace ZYC.Framework.Modules.Codex;

public static class CodexTools
{
    public static string? FindExecutable()
    {
        var path = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var entry in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var directory = entry.Trim().Trim('"');
            if (!Path.IsPathFullyQualified(directory))
            {
                continue;
            }

            var executable = Path.Combine(directory, "codex.exe");
            if (File.Exists(executable))
            {
                return executable;
            }
        }

        var arm = RuntimeInformation.OSArchitecture == Architecture.Arm64;
        var vendor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "npm", "node_modules", "@openai", "codex", "node_modules", "@openai",
            arm ? "codex-win32-arm64" : "codex-win32-x64", "vendor",
            arm ? "aarch64-pc-windows-msvc" : "x86_64-pc-windows-msvc");

        return new[] { "bin", "codex" }.Select(folder => Path.Combine(vendor, folder, "codex.exe"))
            .FirstOrDefault(File.Exists);
    }
}