using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace ZYC.Framework.Modules.Codex.UI;

internal class CodexDirectoryRow : INotifyPropertyChanged
{
    private bool _isExpanded;

    public CodexDirectoryRow(string workingDirectory, IReadOnlyList<CodexThreadSummary> threads, bool isExpanded)
    {
        WorkingDirectory = workingDirectory;
        Threads = threads;
        _isExpanded = isExpanded;
    }

    public string WorkingDirectory { get; }

    public IReadOnlyList<CodexThreadSummary> Threads { get; }

    public int ThreadCount => Threads.Count;

    public string Name => Path.GetFileName(WorkingDirectory) is { Length: > 0 } name ? name : WorkingDirectory;

    public string? Parent => Path.GetDirectoryName(WorkingDirectory);

    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded == value)
            {
                return;
            }

            _isExpanded = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}