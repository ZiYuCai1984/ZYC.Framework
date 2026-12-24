using System.Reactive.Linq;
using System.Reactive.Subjects;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;

namespace ZYC.Framework.Modules.Codex;

/// <summary>
///     The latest JSON-RPC lines of every connection to codex app-server, in the order they were written or read.
///     Always records, keeps at most <see cref="Capacity" /> lines and only in memory.
/// </summary>
[RegisterSingleInstance]
internal class CodexRpcLog
{
    public const int Capacity = 5000;

    private int _lastConnection;

    private Lock SyncRoot { get; } = new();

    private Queue<CodexRpcMessage> Messages { get; } = new();

    private Subject<CodexRpcMessage> MessageSubject { get; } = new();

    /// <summary>Numbers a new connection.</summary>
    public int BeginConnection()
    {
        return Interlocked.Increment(ref _lastConnection);
    }

    public void Add(int connection, CodexRpcDirection direction, string line)
    {
        var message = CodexRpcMessage.Parse(connection, direction, line);
        lock (SyncRoot)
        {
            if (Messages.Count == Capacity)
            {
                Messages.Dequeue();
            }

            Messages.Enqueue(message);
            MessageSubject.OnNext(message);
        }
    }

    /// <summary>Removes the recorded lines; observers keep receiving new ones.</summary>
    public void Clear()
    {
        lock (SyncRoot)
        {
            Messages.Clear();
        }
    }

    /// <summary>
    ///     The recorded lines, then every new one, with no gap or repeat between them. Pushed on the thread that
    ///     recorded the line; UI subscribers must observe on the UI thread.
    /// </summary>
    public IObservable<CodexRpcMessage> Observe()
    {
        return Observable.Create<CodexRpcMessage>(observer =>
        {
            lock (SyncRoot)
            {
                foreach (var message in Messages)
                {
                    observer.OnNext(message);
                }

                return MessageSubject.Subscribe(observer);
            }
        });
    }
}
