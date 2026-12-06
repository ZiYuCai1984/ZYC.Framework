using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Web.WebView2.Core;

namespace ZYC.Framework.WebView2;

/// <summary>
///     Installs the private browser extensions embedded in this assembly into WebView2 profiles.
/// </summary>
/// <remarks>
///     <para>
///         Each top-level folder under <c>BrowserExtensions/</c> of this project is one extension. Its
///         <c>manifest.json</c> must declare a <c>key</c>, which pins the extension id.
///     </para>
///     <para>
///         WebView2 runs an unpacked extension from its original folder and removes it from the profile when that
///         folder changes, so the files are extracted once into a folder named after their content hash and never
///         modified afterwards. A new build with different files gets a new folder, and installing it replaces the
///         previous version because the id is the same.
///     </para>
/// </remarks>
internal static class PrivateBrowserExtensionInstaller
{
    private const string ResourcePrefix = "ZYC.Framework.WebView2.BrowserExtensions/";

    private const string ExtractionFolderName = "ZYC.BrowserExtensions";

    private const string ManifestFileName = "manifest.json";

    private const int ErrorNotSupportedHResult = unchecked((int)0x80070032);

    private static readonly HashSet<string> TextFileExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".css", ".htm", ".html", ".js", ".json", ".mjs", ".svg", ".txt"
    };

    private static readonly Lazy<EmbeddedExtensionSet> LazyEmbeddedExtensions = new(LoadEmbeddedExtensions);

    private static readonly ConcurrentDictionary<string, Lazy<Task>> ProfileInstallations =
        new(StringComparer.OrdinalIgnoreCase);

    private static ReadOnlySpan<byte> Utf8Bom => [0xEF, 0xBB, 0xBF];

    /// <summary>
    ///     Installs or upgrades the private extensions in the profile of <paramref name="coreWebView2" />.
    ///     Runs once per profile per process; every caller for the same profile awaits the same installation.
    /// </summary>
    public static async Task EnsureInstalledAsync(CoreWebView2 coreWebView2)
    {
        var profile = coreWebView2.Profile;
        var userDataFolder = coreWebView2.Environment.UserDataFolder;
        var profileKey = profile.ProfilePath;

        var installation = ProfileInstallations.GetOrAdd(
            profileKey,
            _ => new Lazy<Task>(() => InstallAllAsync(profile, userDataFolder)));

        try
        {
            await installation.Value;
        }
        catch
        {
            // Let the next host on this profile try again.
            ProfileInstallations.TryRemove(new KeyValuePair<string, Lazy<Task>>(profileKey, installation));
            throw;
        }
    }

    private static async Task InstallAllAsync(CoreWebView2Profile profile, string userDataFolder)
    {
        var embeddedExtensions = LazyEmbeddedExtensions.Value;
        var errors = new List<Exception>(embeddedExtensions.Errors);

        try
        {
            if (embeddedExtensions.Extensions.Count > 0)
            {
                var installedExtensions = await profile.GetBrowserExtensionsAsync();
                foreach (var extension in embeddedExtensions.Extensions)
                {
                    try
                    {
                        await InstallAsync(profile, userDataFolder, extension, installedExtensions);
                    }
                    catch (Exception e) when (e.HResult != ErrorNotSupportedHResult)
                    {
                        errors.Add(new InvalidOperationException(
                            $"Failed to install private browser extension <{extension.Name}>.", e));
                    }
                }
            }
        }
        catch (Exception e) when (e.HResult == ErrorNotSupportedHResult)
        {
            // The environment was created with AreBrowserExtensionsEnabled = false.
            return;
        }

        if (errors.Count > 0)
        {
            throw new AggregateException(errors);
        }
    }

    private static async Task InstallAsync(
        CoreWebView2Profile profile,
        string userDataFolder,
        PrivateBrowserExtension extension,
        IEnumerable<CoreWebView2BrowserExtension> installedExtensions)
    {
        var extensionRootFolder = Path.Combine(userDataFolder, ExtractionFolderName, extension.Name);
        var extensionFolder = Path.Combine(extensionRootFolder, extension.ContentHash);
        // ProfileName is empty for the default profile; its folder name ("Default") is not.
        var profileFolderName = Path.GetFileName(Path.TrimEndingDirectorySeparator(profile.ProfilePath));
        var installedMarkerFile = Path.Combine(extensionRootFolder, $"{profileFolderName}.installed");

        await Task.Run(() => Extract(extension, extensionFolder));

        var installedExtension = installedExtensions.FirstOrDefault(installed =>
            string.Equals(installed.Id, extension.Id, StringComparison.OrdinalIgnoreCase));
        var installedContentHash = File.Exists(installedMarkerFile)
            ? File.ReadAllText(installedMarkerFile).Trim()
            : null;

        if (installedExtension != null && installedContentHash == extension.ContentHash)
        {
            if (!installedExtension.IsEnabled)
            {
                await installedExtension.EnableAsync(true);
            }

            return;
        }

        // Replaces an installed extension with the same id, so this is also the upgrade path.
        var addedExtension = await profile.AddBrowserExtensionAsync(extensionFolder);
        if (!string.Equals(addedExtension.Id, extension.Id, StringComparison.OrdinalIgnoreCase))
        {
            await addedExtension.RemoveAsync();
            throw new InvalidOperationException(
                $"Extension was installed as <{addedExtension.Id}>, but its manifest key pins <{extension.Id}>.");
        }

        File.WriteAllText(installedMarkerFile, extension.ContentHash);

        DeleteStaleFolders(extensionRootFolder, extension.ContentHash);
    }

    private static void Extract(PrivateBrowserExtension extension, string extensionFolder)
    {
        if (Directory.Exists(extensionFolder))
        {
            return;
        }

        var tempFolder = $"{extensionFolder}.{Guid.NewGuid():N}.tmp";
        try
        {
            foreach (var file in extension.Files)
            {
                var path = Path.Combine(tempFolder, file.RelativePath.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllBytes(path, file.Content);
            }

            Directory.Move(tempFolder, extensionFolder);
        }
        catch (IOException) when (Directory.Exists(extensionFolder))
        {
            // Another process extracted the same content first.
        }
        finally
        {
            if (Directory.Exists(tempFolder))
            {
                Directory.Delete(tempFolder, true);
            }
        }
    }

    private static void DeleteStaleFolders(string extensionRootFolder, string currentContentHash)
    {
        foreach (var folder in Directory.GetDirectories(extensionRootFolder))
        {
            if (string.Equals(Path.GetFileName(folder), currentContentHash, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            try
            {
                Directory.Delete(folder, true);
            }
            catch (IOException)
            {
                // Still in use; it is retried on the next upgrade.
            }
            catch (UnauthorizedAccessException)
            {
                // Same as above.
            }
        }
    }

    private static EmbeddedExtensionSet LoadEmbeddedExtensions()
    {
        var assembly = typeof(PrivateBrowserExtensionInstaller).Assembly;

        var resources = assembly.GetManifestResourceNames()
            .Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal))
            .Select(name => (ResourceName: name, Path: name[ResourcePrefix.Length..].Replace('\\', '/')))
            .Where(resource => resource.Path.Contains('/'))
            .GroupBy(resource => resource.Path[..resource.Path.IndexOf('/')], StringComparer.OrdinalIgnoreCase);

        var extensions = new List<PrivateBrowserExtension>();
        var errors = new List<Exception>();
        foreach (var group in resources)
        {
            try
            {
                extensions.Add(CreateExtension(
                    assembly,
                    group.Key,
                    group.Select(resource => (resource.ResourceName, resource.Path[(group.Key.Length + 1)..]))));
            }
            catch (Exception e)
            {
                errors.Add(new InvalidOperationException(
                    $"Invalid private browser extension <{group.Key}>.", e));
            }
        }

        return new EmbeddedExtensionSet(extensions, errors);
    }

    private static PrivateBrowserExtension CreateExtension(
        Assembly assembly,
        string name,
        IEnumerable<(string ResourceName, string RelativePath)> resources)
    {
        var files = resources
            .Select(resource => new EmbeddedFile(
                resource.RelativePath,
                ReadResource(assembly, resource.ResourceName, resource.RelativePath)))
            .OrderBy(file => file.RelativePath, StringComparer.Ordinal)
            .ToArray();

        // WebView2 rejects extensions with a file or folder name starting with "_" (reserved for the system).
        var reservedPath = files.FirstOrDefault(file => file.RelativePath.Split('/').Any(part => part.StartsWith('_')));
        if (reservedPath != null)
        {
            throw new InvalidOperationException(
                $"<{reservedPath.RelativePath}> starts with \"_\", which WebView2 reserves.");
        }

        var manifest = files.FirstOrDefault(file => file.RelativePath == ManifestFileName)
                       ?? throw new InvalidOperationException($"<{ManifestFileName}> not found.");

        // Chromium accepts comments and trailing commas in manifest.json.
        var manifestJson = JsonNode.Parse(
            manifest.Content,
            documentOptions: new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            });
        var manifestKey = (manifestJson as JsonObject)?["key"]?.GetValue<string>();
        if (string.IsNullOrWhiteSpace(manifestKey))
        {
            throw new InvalidOperationException(
                $"<{ManifestFileName}> must declare \"key\" to pin the extension id.");
        }

        return new PrivateBrowserExtension(
            name,
            BrowserExtensionIdTools.FromManifestKey(manifestKey),
            ComputeContentHash(files),
            files);
    }

    private static byte[] ReadResource(Assembly assembly, string resourceName, string relativePath)
    {
        using var stream = assembly.GetManifestResourceStream(resourceName)
                           ?? throw new InvalidOperationException($"Resource <{resourceName}> not found.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        var content = memory.ToArray();

        // Source files keep the repository's UTF-8 BOM; extension loaders are given plain UTF-8.
        return TextFileExtensions.Contains(Path.GetExtension(relativePath)) && content.AsSpan().StartsWith(Utf8Bom)
            ? content[Utf8Bom.Length..]
            : content;
    }

    private static string ComputeContentHash(IEnumerable<EmbeddedFile> files)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var file in files)
        {
            hash.AppendData(Encoding.UTF8.GetBytes(file.RelativePath));
            hash.AppendData(BitConverter.GetBytes(file.Content.Length));
            hash.AppendData(file.Content);
        }

        return Convert.ToHexStringLower(hash.GetHashAndReset())[..16];
    }

    private record EmbeddedExtensionSet(
        IReadOnlyList<PrivateBrowserExtension> Extensions,
        IReadOnlyList<Exception> Errors);

    private record PrivateBrowserExtension(
        string Name,
        string Id,
        string ContentHash,
        IReadOnlyList<EmbeddedFile> Files);

    private record EmbeddedFile(string RelativePath, byte[] Content);
}
