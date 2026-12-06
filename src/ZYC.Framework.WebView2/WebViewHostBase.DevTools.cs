using System.Collections.Concurrent;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Web.WebView2.Core;

namespace ZYC.Framework.WebView2;

public partial class WebViewHostBase
{
    private static readonly ConcurrentDictionary<string, bool> DevToolsPreferencesAppliedFolders =
        new(StringComparer.OrdinalIgnoreCase);

    private static readonly JsonSerializerOptions PreferencesJsonSerializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>
    ///     Gets a value indicating whether the Edge DevTools Welcome tab and its
    ///     "Show Welcome after each update" option are turned off.
    /// </summary>
    protected virtual bool IsDevToolsWelcomeDisabled => true;

    /// <summary>
    ///     Writes the DevTools preferences of this host into the WebView2 User Data Folder (UDF).
    /// </summary>
    /// <param name="userDataFolder">
    ///     The UDF passed to <see cref="CoreWebView2Environment.CreateAsync" />;
    ///     <c>null</c> means the WebView2 default folder next to the executable.
    /// </param>
    /// <remarks>
    ///     DevTools keeps its settings in <c>EBWebView\Default\Preferences</c> under <c>devtools.preferences</c>.
    ///     The browser process holds them in memory while it runs and writes them back later, so this must be called
    ///     before the environment for the folder is created. It runs once per folder per process.
    ///     The setting names are internal to Edge DevTools and may change in later WebView2 Runtime versions.
    /// </remarks>
    protected void ApplyDevToolsPreferences(string? userDataFolder)
    {
        if (!IsDevToolsWelcomeDisabled)
        {
            return;
        }

        userDataFolder ??= Environment.ProcessPath is { } processPath ? $"{processPath}.WebView2" : null;
        if (string.IsNullOrWhiteSpace(userDataFolder))
        {
            return;
        }

        //!WARNING Once the browser process has started it overwrites the file with its in-memory preferences !!
        if (!DevToolsPreferencesAppliedFolders.TryAdd(Path.GetFullPath(userDataFolder), true))
        {
            return;
        }

        try
        {
            var file = Path.Combine(userDataFolder, "EBWebView", "Default", "Preferences");
            var root = File.Exists(file)
                ? JsonNode.Parse(File.ReadAllText(file)) as JsonObject ?? new JsonObject()
                : new JsonObject();

            var preferences = GetOrAddJsonObject(GetOrAddJsonObject(root, "devtools"), "preferences");

            // Each value under devtools.preferences is itself a JSON-encoded string.
            var closeableTabs = preferences["closeable-tabs"] is JsonValue closeableTabsValue &&
                                closeableTabsValue.TryGetValue<string>(out var closeableTabsJson)
                ? JsonNode.Parse(closeableTabsJson) as JsonObject ?? new JsonObject()
                : new JsonObject();

            var changed = false;

            // Hides the Welcome tab; DevTools merges its defaults ("welcome": true) under the stored value.
            if (closeableTabs["welcome"] is not JsonValue welcomeValue ||
                !welcomeValue.TryGetValue<bool>(out var isWelcomeTabOpen) ||
                isWelcomeTabOpen)
            {
                closeableTabs["welcome"] = false;
                preferences["closeable-tabs"] = closeableTabs.ToJsonString(PreferencesJsonSerializerOptions);
                changed = true;
            }

            // Unchecks "Show Welcome after each update".
            const string showWelcomeTabKey = "welcome.show-welcome-tab";
            if (preferences[showWelcomeTabKey] is not JsonValue showWelcomeTabValue ||
                !showWelcomeTabValue.TryGetValue<string>(out var showWelcomeTab) ||
                showWelcomeTab != "false")
            {
                preferences[showWelcomeTabKey] = "false";
                changed = true;
            }

            if (!changed)
            {
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            var tempFile = $"{file}.{Environment.ProcessId}.tmp";
            File.WriteAllText(tempFile, root.ToJsonString(PreferencesJsonSerializerOptions));
            File.Move(tempFile, file, true);
        }
        catch (Exception e)
        {
            Logger.Error(e);
        }
    }

    private static JsonObject GetOrAddJsonObject(JsonObject parent, string propertyName)
    {
        if (parent[propertyName] is JsonObject existing)
        {
            return existing;
        }

        var created = new JsonObject();
        parent[propertyName] = created;
        return created;
    }
}
