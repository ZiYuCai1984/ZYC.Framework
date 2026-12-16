using System.Diagnostics;
using System.IO;
using System.Text;

namespace ZYC.Framework.Core;

public abstract class StdioProcessHost : IDisposable
{
    private Process? Process { get; set; }

    protected Stream StandardInput => Process!.StandardInput.BaseStream;

    protected Stream StandardOutput => Process!.StandardOutput.BaseStream;

    protected Encoding Encoding { get; } = new UTF8Encoding(false);

    protected TimeSpan DefaultStopGracePeriod { get; } = TimeSpan.FromSeconds(3);

    protected abstract string FileName { get; }

    protected virtual string WorkingDirectory { get; } = "";

    protected virtual string[] ArgumentList { get; } = [];

    protected virtual int StandardErrorTailCapacity { get; } = 50;

    private Queue<string> StandardErrorTail { get; } = new();

    private TaskCompletionSource<int> ExitedSource { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task<int> Exited => ExitedSource.Task;

    public virtual void Dispose()
    {
        try
        {
            Stop(DefaultStopGracePeriod);
        }
        finally
        {
            Process?.Dispose();
            Process = null;
        }
    }

    public string GetStandardErrorTail(int maxLines)
    {
        lock (StandardErrorTail)
        {
            return string.Join(Environment.NewLine,
                StandardErrorTail.Skip(Math.Max(0, StandardErrorTail.Count - maxLines)));
        }
    }

    public virtual void Start()
    {
        if (Process != null)
        {
            throw new InvalidOperationException();
        }

        var processStartInfo = new ProcessStartInfo
        {
            FileName = FileName,
            WorkingDirectory = WorkingDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,

            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,

            StandardInputEncoding = Encoding,
            StandardOutputEncoding = Encoding,
            StandardErrorEncoding = Encoding
        };

        foreach (var arg in ArgumentList)
        {
            processStartInfo.ArgumentList.Add(arg);
        }

        var process = new Process
        {
            StartInfo = processStartInfo,
            EnableRaisingEvents = true
        };

        process.Exited += OnProcessExited;
        process.ErrorDataReceived += OnProcessErrorDataReceived;
        try
        {
            process.Start();
        }
        catch
        {
            process.Dispose();
            throw;
        }

        Process = process;
        process.BeginErrorReadLine();
    }

    private void OnProcessErrorDataReceived(object sender, DataReceivedEventArgs e)
    {
        if (e.Data == null)
        {
            return;
        }

        lock (StandardErrorTail)
        {
            StandardErrorTail.Enqueue(e.Data);
            while (StandardErrorTail.Count > StandardErrorTailCapacity)
            {
                StandardErrorTail.Dequeue();
            }
        }
    }

    private void OnProcessExited(object? sender, EventArgs e)
    {
        var process = (Process)sender!;

        try
        {
            ExitedSource.TrySetResult(process.ExitCode);
        }
        catch (InvalidOperationException)
        {
            // Disposal raced the exit callback. The pipe also signals completion.
            ExitedSource.TrySetResult(-1);
        }
    }


    private void Stop(TimeSpan gracePeriod)
    {
        var process = Process;
        if (process == null || process.HasExited)
        {
            return;
        }

        try
        {
            process.StandardInput.Close();
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException)
        {
        }

        if (process.WaitForExit(gracePeriod))
        {
            return;
        }

        try
        {
            process.Kill(true);
            process.WaitForExit(TimeSpan.FromSeconds(1));
        }
        catch (InvalidOperationException)
        {
        }
    }
}