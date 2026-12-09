using System.IO;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.CoreToolkit.Extensions.Persistence;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Core;
using ModuleNameTools = ZYC.CoreToolkit.Extensions.Settings.ModuleNameTools;

namespace ZYC.Framework;

[RegisterSingleInstanceAs(typeof(IDataFileManager))]
internal class DataFileManager : IDataFileManager
{
    private readonly List<IFlushable> _opened = [];

    private readonly Lock _sync = new();

    public DataFileManager(IAppContext appContext, IAppLogger<DataFileManager> logger)
    {
        AppContext = appContext;
        Logger = logger;

        // Raised on the UI thread, where files owned by the UI thread take their last snapshot.
        AppContext.Exit += OnAppExit;
    }

    private IAppContext AppContext { get; }

    private IAppLogger<DataFileManager> Logger { get; }

    public string GetDirectory(Type owner)
    {
        var assemblyName = owner.Assembly.GetName().Name!;
        var moduleName = ModuleNameTools.GetModuleNameFromAssemblyName(assemblyName) ?? assemblyName;
        return Path.Combine(AppContext.GetDataDirectory(), moduleName);
    }

    public JsonFile<T> OpenJsonFile<T>(JsonFileOptions<T> options) where T : class
    {
        var file = new JsonFile<T>(WithDefaults(options));
        Track(file);
        return file;
    }

    public JsonFileSet<TKey, T> OpenJsonFileSet<TKey, T>(
        Func<TKey, JsonFileOptions<T>> optionsOf,
        IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
        where T : class
    {
        var set = new JsonFileSet<TKey, T>(key => WithDefaults(optionsOf(key)), comparer);
        Track(set);
        return set;
    }

    public void FlushAll()
    {
        IFlushable[] opened;
        lock (_sync)
        {
            opened = _opened.ToArray();
        }

        foreach (var flushable in opened)
        {
            try
            {
                flushable.Flush();
            }
            catch (Exception e)
            {
                Logger.Error(e);
            }
        }
    }

    private JsonFileOptions<T> WithDefaults<T>(JsonFileOptions<T> options) where T : class
    {
        return options.OnError is null
            ? options with { OnError = Logger.Error }
            : options;
    }

    private void Track(IFlushable flushable)
    {
        lock (_sync)
        {
            _opened.Add(flushable);
        }
    }

    private void OnAppExit(object? sender, EventArgs e)
    {
        // FlushAll logs instead of throwing: an exception here would skip the other exit handlers
        // and the saving of config and state that follows them.
        FlushAll();
    }
}
