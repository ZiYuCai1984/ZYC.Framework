using System.CommandLine;
using ZYC.CoreToolkit.Extensions.Autofac;

namespace ZYC.Framework.CLI;

public class CommandLineOptionRegister : ICommandLineOptionRegister
{
    public CommandLineOptionRegister(RootCommand rootCommand)
    {
        RootCommand = rootCommand;
    }

    public RootCommand RootCommand { get; }

    private List<Action<ParseResult>> Handlers { get; } = new();

    public void AddOption<T>(Action<T> action, string name, string description)
    {
        var option = new Option<T>(name)
        {
            Description = description
        };
        RootCommand.Options.Add(option);

        Handlers.Add(parseResult =>
        {
            if (parseResult.GetResult(option) != null)
            {
                var value = parseResult.GetValue(option);
                action(value!);
            }
        });
    }

    public void FinalizeHandlers()
    {
        RootCommand.SetAction(parseResult =>
        {
            foreach (var h in Handlers)
            {
                h(parseResult);
            }
        });
    }
}