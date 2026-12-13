using System.IO;
using System.Text;
using Microsoft.Extensions.Logging;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.WebView2;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.WebView2Scripts.Abstractions;

namespace ZYC.Framework.Modules.WebView2Scripts;

[RegisterSingleInstanceAs(typeof(IWebView2ScriptsManager), typeof(IWebView2ScriptsProvider))]
internal class WebView2ScriptsManager : IWebView2ScriptsManager, IWebView2ScriptsProvider, IDisposable
{
    /// <summary>
    ///     Editors and tools write a file in several steps; changes are read once they have been quiet this long.
    /// </summary>
    private const int ReloadDelayMs = 300;

    private const int ReadAttempts = 3;

    private const string NewScriptFileName = "new-script";

    private const string ScriptFileExtension = ".js";

    /// <summary>
    ///     The file suffix of Tampermonkey/Greasemonkey scripts; dropped from the file name when a script has no @name.
    /// </summary>
    private const string UserJsFileSuffix = ".user.js";

    private static readonly UTF8Encoding Utf8NoBomEncoding = new(false);

    private readonly object _eventLock = new();

    private readonly object _scriptsLock = new();

    private bool _isDisposed;

    private LoadedWebView2Script[] _scripts = [];

    private EventHandler<WebView2ScriptsChangedEventArgs>? _webViewScriptsChanged;

    public WebView2ScriptsManager(
        IAppContext appContext,
        IDataFileManager dataFileManager,
        ILogger<WebView2ScriptsManager> logger,
        WebView2ScriptsConfig config)
    {
        AppContext = appContext;
        Logger = logger;
        Config = config;

        ScriptsDirectory = ResolveScriptsDirectory(dataFileManager);
        ReloadTimer = new Timer(_ => ReloadSafely(), null, Timeout.Infinite, Timeout.Infinite);

        try
        {
            Directory.CreateDirectory(ScriptsDirectory);
            Watcher = CreateWatcher();
        }
        catch (Exception e)
        {
            Logger.Error(e);
        }

        ReloadSafely();
    }

    private IAppContext AppContext { get; }

    private ILogger<WebView2ScriptsManager> Logger { get; }

    private WebView2ScriptsConfig Config { get; }

    private Timer ReloadTimer { get; }

    private FileSystemWatcher? Watcher { get; }

    public void Dispose()
    {
        lock (_scriptsLock)
        {
            _isDisposed = true;
        }

        Watcher?.Dispose();
        ReloadTimer.Dispose();
    }

    public string ScriptsDirectory { get; }

    public WebView2Script[] GetScripts()
    {
        lock (_scriptsLock)
        {
            return _scripts.Select(script => script.Info).ToArray();
        }
    }

    public WebView2Script? GetScript(string id)
    {
        lock (_scriptsLock)
        {
            return _scripts.FirstOrDefault(script =>
                string.Equals(script.Info.Id, id, StringComparison.OrdinalIgnoreCase))?.Info;
        }
    }

    public void SetEnabled(string id, bool isEnabled)
    {
        lock (_scriptsLock)
        {
            var disabledScripts = (Config.DisabledScripts)
                .Where(disabled => !string.Equals(disabled, id, StringComparison.OrdinalIgnoreCase));
            if (!isEnabled)
            {
                disabledScripts = disabledScripts.Append(id);
            }

            Config.DisabledScripts = disabledScripts
                .OrderBy(disabled => disabled, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        AppContext.SaveAllConfig();
        Reload();
    }

    public WebView2Script CreateScript()
    {
        Directory.CreateDirectory(ScriptsDirectory);

        for (var index = 1;; index++)
        {
            var fileName = index == 1
                ? $"{NewScriptFileName}{ScriptFileExtension}"
                : $"{NewScriptFileName}-{index}{ScriptFileExtension}";
            var filePath = Path.Combine(ScriptsDirectory, fileName);
            if (File.Exists(filePath))
            {
                continue;
            }

            try
            {
                using var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write);
                using var writer = new StreamWriter(stream, Utf8NoBomEncoding);

                writer.Write(CreateTemplate(index == 1 ? "New Script" : $"New Script {index}"));
            }
            catch (IOException) when (File.Exists(filePath))
            {
                // Created by someone else in the meantime.
                continue;
            }

            Reload();
            return GetScript(fileName)
                   ?? throw new InvalidOperationException($"The created script <{filePath}> could not be read.");
        }
    }

    public void Reload()
    {
        bool isChanged;
        IWebView2Script[] changedWebViewScripts;

        lock (_scriptsLock)
        {
            if (_isDisposed)
            {
                return;
            }

            var previous = _scripts;
            var current = LoadScripts(previous);
            _scripts = current;

            isChanged = !IsSame(previous, current);
            changedWebViewScripts = GetChangedWebViewScripts(previous, current);
        }

        if (isChanged)
        {
            ScriptsChanged?.Invoke(this, EventArgs.Empty);
        }

        if (changedWebViewScripts.Length > 0)
        {
            _webViewScriptsChanged?.Invoke(
                this,
                new WebView2ScriptsChangedEventArgs(changedWebViewScripts, Config.ReloadMatchingPagesOnChange));
        }
    }

    public event EventHandler? ScriptsChanged;

    IWebView2Script[] IWebView2ScriptsProvider.GetScripts()
    {
        lock (_scriptsLock)
        {
            return _scripts
                .Where(script => script.Info.IsEnabled)
                .Select(script => (IWebView2Script)script.Injection)
                .ToArray();
        }
    }

    event EventHandler<WebView2ScriptsChangedEventArgs>? IWebView2ScriptsProvider.ScriptsChanged
    {
        add
        {
            lock (_eventLock)
            {
                _webViewScriptsChanged += value;
            }
        }
        remove
        {
            lock (_eventLock)
            {
                _webViewScriptsChanged -= value;
            }
        }
    }

    private string ResolveScriptsDirectory(IDataFileManager dataFileManager)
    {
        // ReSharper disable once ConstantConditionalAccessQualifier
        var configured = Config.ScriptsDirectory?.Trim() ?? "";
        if (configured.Length == 0)
        {
            // Scripts are content users write, so they live with the module's business data, not its settings.
            return dataFileManager.GetDirectory(typeof(WebView2ScriptsManager));
        }

        return Path.GetFullPath(Path.Combine(
            AppContext.GetAppRootDirectory(),
            Environment.ExpandEnvironmentVariables(configured)));
    }

    private FileSystemWatcher CreateWatcher()
    {
        // No filter: tools often write a temporary file and rename it to *.js.
        var watcher = new FileSystemWatcher(ScriptsDirectory)
        {
            IncludeSubdirectories = false,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size
        };

        watcher.Created += OnScriptsDirectoryChanged;
        watcher.Changed += OnScriptsDirectoryChanged;
        watcher.Deleted += OnScriptsDirectoryChanged;
        watcher.Renamed += OnScriptsDirectoryChanged;
        watcher.Error += OnWatcherError;
        watcher.EnableRaisingEvents = true;

        return watcher;
    }

    private void OnScriptsDirectoryChanged(object sender, FileSystemEventArgs e)
    {
        ScheduleReload();
    }

    private void OnWatcherError(object sender, ErrorEventArgs e)
    {
        Logger.Error(e.GetException());
        ScheduleReload();
    }

    private void ScheduleReload()
    {
        try
        {
            ReloadTimer.Change(ReloadDelayMs, Timeout.Infinite);
        }
        catch (ObjectDisposedException)
        {
        }
    }

    private void ReloadSafely()
    {
        // Runs on timer threads, where an unhandled exception would end the process.
        try
        {
            Reload();
        }
        catch (Exception e)
        {
            Logger.Error(e);
        }
    }

    private LoadedWebView2Script[] LoadScripts(LoadedWebView2Script[] previous)
    {
        if (!Directory.Exists(ScriptsDirectory))
        {
            return [];
        }

        // ReSharper disable once ConstantNullCoalescingCondition
        var disabledScripts = new HashSet<string>(Config.DisabledScripts, StringComparer.OrdinalIgnoreCase);
        var scripts = new List<LoadedWebView2Script>();

        foreach (var filePath in Directory.EnumerateFiles(
                     ScriptsDirectory,
                     WebView2ScriptsModuleConstants.ScriptFileSearchPattern,
                     SearchOption.TopDirectoryOnly))
        {
            if (!Path.GetExtension(filePath).Equals(ScriptFileExtension, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var id = Path.GetFileName(filePath);
            try
            {
                scripts.Add(LoadScript(id, filePath, !disabledScripts.Contains(id)));
            }
            catch (Exception e)
            {
                // Most likely still being written: keep the last version read until the next change notification.
                Logger.Warn($"Cannot read script <{filePath}>: {e.Message}");

                var last = previous.FirstOrDefault(script =>
                    string.Equals(script.Info.Id, id, StringComparison.OrdinalIgnoreCase));
                if (last != null)
                {
                    scripts.Add(last);
                }
            }
        }

        return scripts
            .OrderBy(script => script.Info.Name, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(script => script.Info.Id, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static LoadedWebView2Script LoadScript(string id, string filePath, bool isEnabled)
    {
        var source = ReadAllText(filePath);
        var definition = WebView2ScriptDefinition.Parse(source);
        var name = string.IsNullOrWhiteSpace(definition.Name) ? GetDefaultName(id) : definition.Name;

        var info = new WebView2Script
        {
            Id = id,
            FilePath = filePath,
            Name = name,
            Version = definition.Version,
            Description = definition.Description,
            Includes = definition.IncludeTexts.ToArray(),
            Excludes = definition.ExcludeTexts.ToArray(),
            RunAt = definition.RunAt,
            IsNoFrames = definition.IsNoFrames,
            IsEnabled = isEnabled,
            Problems = definition.Problems.ToArray(),
            LastWriteTime = File.GetLastWriteTimeUtc(filePath)
        };

        return new LoadedWebView2Script(info, source, new WebView2ScriptInjection(id, name, definition, source));
    }

    private static string ReadAllText(string filePath)
    {
        for (var attempt = 1;; attempt++)
        {
            try
            {
                using var stream = new FileStream(
                    filePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);
                using var reader = new StreamReader(stream, Encoding.UTF8, true);
                return reader.ReadToEnd();
            }
            catch (IOException) when (attempt < ReadAttempts)
            {
                Thread.Sleep(50 * attempt);
            }
        }
    }

    private static string GetDefaultName(string id)
    {
        return id.EndsWith(UserJsFileSuffix, StringComparison.OrdinalIgnoreCase)
            ? id[..^UserJsFileSuffix.Length]
            : Path.GetFileNameWithoutExtension(id);
    }

    private static bool IsSame(LoadedWebView2Script[] previous, LoadedWebView2Script[] current)
    {
        return previous.Length == current.Length
               && previous.Zip(current).All(pair =>
                   string.Equals(pair.First.Info.Id, pair.Second.Info.Id, StringComparison.Ordinal)
                   && pair.First.Info.IsEnabled == pair.Second.Info.IsEnabled
                   && string.Equals(pair.First.Source, pair.Second.Source, StringComparison.Ordinal));
    }

    /// <summary>
    ///     Gets the previous and current versions of the enabled scripts that were added, removed or changed.
    /// </summary>
    private static IWebView2Script[] GetChangedWebViewScripts(
        LoadedWebView2Script[] previous,
        LoadedWebView2Script[] current)
    {
        var previousEnabled = previous
            .Where(script => script.Info.IsEnabled)
            .ToDictionary(script => script.Info.Id, script => script.Injection, StringComparer.OrdinalIgnoreCase);
        var currentEnabled = current
            .Where(script => script.Info.IsEnabled)
            .ToDictionary(script => script.Info.Id, script => script.Injection, StringComparer.OrdinalIgnoreCase);

        var changed = new List<IWebView2Script>();
        foreach (var (id, injection) in previousEnabled)
        {
            if (!currentEnabled.TryGetValue(id, out var currentInjection)
                || !string.Equals(injection.Source, currentInjection.Source, StringComparison.Ordinal))
            {
                changed.Add(injection);
            }
        }

        foreach (var (id, injection) in currentEnabled)
        {
            if (!previousEnabled.TryGetValue(id, out var previousInjection)
                || !string.Equals(injection.Source, previousInjection.Source, StringComparison.Ordinal))
            {
                changed.Add(injection);
            }
        }

        return changed.ToArray();
    }

    private static string CreateTemplate(string name)
    {
        return $$"""
                 // ==UserScript==
                 // @name         {{name}}
                 // @description  Describe what this script does.
                 // @version      0.1.0
                 // @match        https://example.com/*
                 // @run-at       document-idle
                 // ==/UserScript==

                 console.log("[WebView2Script] {{name}} is running on", location.href);

                 """;
    }

    private record LoadedWebView2Script(WebView2Script Info, string Source, WebView2ScriptInjection Injection);
}