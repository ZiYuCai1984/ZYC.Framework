using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Threads.Conversation;

internal class CodexCommandItem : CodexThreadItem
{
    private string _command = "";

    private int? _exitCode;

    private bool _isExpanded;

    private string _output = "";

    private CommandExecutionStatus _status;

    public CodexCommandItem(string id)
        : base(id)
    {
    }

    public string Command
    {
        get => _command;
        private set => SetProperty(ref _command, value);
    }

    public CommandExecutionStatus Status
    {
        get => _status;
        private set => SetProperty(ref _status, value);
    }

    public int? ExitCode
    {
        get => _exitCode;
        private set => SetProperty(ref _exitCode, value);
    }

    public string Output
    {
        get => _output;
        private set => SetProperty(ref _output, value);
    }

    /// <summary>Kept here because the view discards entry containers that scroll out of view.</summary>
    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetProperty(ref _isExpanded, value);
    }

    public void Update(CommandExecutionThreadItem item)
    {
        Command = item.Command;
        Status = item.Status;
        ExitCode = item.ExitCode.IsSpecified ? item.ExitCode.Value : null;
        Output = item.AggregatedOutput.IsSpecified ? item.AggregatedOutput.Value ?? "" : "";
    }

    public void AppendOutput(string delta)
    {
        Output += delta;
    }
}
