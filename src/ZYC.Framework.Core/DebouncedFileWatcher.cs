using System.IO;
using System.Windows.Threading;

namespace ZYC.Framework.Core;

/// <summary>
///     Watches a single file and calls back on the dispatcher thread once the file has stopped changing
///     for a short quiet period.
/// </summary>
public class DebouncedFileWatcher : IDisposable
{
    /// <summary>
    ///     The change types watched when <see cref="Watch" /> is called without a filter.
    /// </summary>
    public const NotifyFilters DefaultNotifyFilter =
        NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.CreationTime | NotifyFilters.FileName;

    private readonly Dispatcher _dispatcher;
    private readonly Action _onChanged;
    private readonly DispatcherTimer _timer;
    private bool _isDisposed;
    private FileSystemWatcher? _watcher;

    /// <param name="dispatcher">The dispatcher that runs <paramref name="onChanged" />.</param>
    /// <param name="onChanged">Called after the watched file stops changing.</param>
    /// <param name="delay">The quiet period. Defaults to 250 ms.</param>
    public DebouncedFileWatcher(Dispatcher dispatcher, Action onChanged, TimeSpan? delay = null)
    {
        _dispatcher = dispatcher;
        _onChanged = onChanged;
        _timer = new DispatcherTimer(DispatcherPriority.Background, dispatcher)
        {
            Interval = delay ?? TimeSpan.FromMilliseconds(250)
        };
        _timer.Tick += OnTimerTick;
    }

    /// <summary>
    ///     Gets whether a file is currently being watched.
    /// </summary>
    public bool IsWatching => _watcher is not null;

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        _timer.Stop();
        _timer.Tick -= OnTimerTick;
        StopWatching();
    }

    /// <summary>
    ///     Starts watching <paramref name="filePath" />, replacing the file watched before.
    ///     Watches nothing when the file's folder does not exist.
    /// </summary>
    public void Watch(string filePath, NotifyFilters notifyFilter = DefaultNotifyFilter)
    {
        StopWatching();

        if (_isDisposed)
        {
            return;
        }

        var directory = Path.GetDirectoryName(filePath);
        var fileName = Path.GetFileName(filePath);
        if (string.IsNullOrWhiteSpace(directory)
            || string.IsNullOrWhiteSpace(fileName)
            || !Directory.Exists(directory))
        {
            return;
        }

        _watcher = new FileSystemWatcher(directory, fileName)
        {
            NotifyFilter = notifyFilter
        };

        _watcher.Changed += OnWatcherChanged;
        _watcher.Created += OnWatcherChanged;
        _watcher.Deleted += OnWatcherChanged;
        _watcher.Renamed += OnWatcherChanged;
        _watcher.EnableRaisingEvents = true;
    }

    /// <summary>
    ///     Stops watching the current file. Pending callbacks still run.
    /// </summary>
    public void StopWatching()
    {
        if (_watcher is null)
        {
            return;
        }

        _watcher.EnableRaisingEvents = false;
        _watcher.Changed -= OnWatcherChanged;
        _watcher.Created -= OnWatcherChanged;
        _watcher.Deleted -= OnWatcherChanged;
        _watcher.Renamed -= OnWatcherChanged;
        _watcher.Dispose();
        _watcher = null;
    }

    /// <summary>
    ///     Starts the quiet period again, so the callback runs once it elapses.
    ///     Safe to call from any thread.
    /// </summary>
    public void Restart()
    {
        if (_isDisposed || _dispatcher.HasShutdownStarted)
        {
            return;
        }

        if (_dispatcher.CheckAccess())
        {
            RestartTimer();
            return;
        }

        _dispatcher.InvokeAsync(RestartTimer);
    }

    private void RestartTimer()
    {
        if (_isDisposed)
        {
            return;
        }

        _timer.Stop();
        _timer.Start();
    }

    private void OnWatcherChanged(object sender, FileSystemEventArgs e)
    {
        Restart();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _timer.Stop();

        if (_isDisposed)
        {
            return;
        }

        _onChanged();
    }
}
