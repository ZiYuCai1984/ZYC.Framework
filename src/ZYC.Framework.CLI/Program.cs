using System.CommandLine;
using System.Diagnostics;
using System.Globalization;
using Autofac;
using ZYC.CoreToolkit;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Abstractions.Config;
using ZYC.Framework.Abstractions.State;
using ProductInfo = ZYC.Framework.Abstractions.ProductInfo;

namespace ZYC.Framework.CLI;

internal class Program
{
    private const string WebTypesCommandName = "web-types";

    public static async Task<int> Main(string[] args)
    {
        Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;

        //!WARNING web-types only reads assembly metadata. It skips module loading so it can run from a host
        // output folder, whose WPF modules cannot be loaded by this non-WPF process !!
        if (args.Length > 0 && string.Equals(args[0], WebTypesCommandName, StringComparison.Ordinal))
        {
            var webTypesRootCommand =
                new RootCommand($"Command line tool for {ProductInfo.ProductName} {ProductInfo.Version}");
            RegisterWebTypesCommand(webTypesRootCommand);
            return await webTypesRootCommand.Parse(args).InvokeAsync();
        }

        var rootCommand = new RootCommand($"Command line tool for {ProductInfo.ProductName} {ProductInfo.Version}");
        var optionRegister = new CommandLineOptionRegister(rootCommand);

        var builder = new ContainerBuilder();

        var appContextDirectory = IOTools.GetExecutingFolder();
        var settingsDirectory = Path.Combine(
            new DirectoryInfo(appContextDirectory).Parent!.FullName, "settings");


        var moduleConfig = new ModuleConfig();

        ModuleTools.RegisterAllFromAssembly(settingsDirectory,
            builder,
            typeof(ProductInfo).Assembly, obj =>
            {
                if (obj is ModuleConfig initModuleConfig)
                {
                    moduleConfig = initModuleConfig;
                }
            });

        var modules = ModuleTools.RegisterModules(
            settingsDirectory,
            builder,
            moduleConfig,
            new PendingFileOperationsState());

        var container = builder.Build();

        foreach (var module in modules)
        {
            module.RegisterCommandLineOption(container, optionRegister);
        }


        //optionRegister.AddOption<bool>(_ =>
        //    {
        //        var exeFile = Path.Combine(appContextDirectory, ProductInfoExtended.MainExeName);
        //        Process.Start(new ProcessStartInfo(exeFile)
        //        {
        //            WorkingDirectory = appContextDirectory
        //        });
        //    }, "--gui",
        //    $"Start {ProductInfo.ProductName} with gui");


        optionRegister.AddOption<bool>(_ =>
            {
                Console.WriteLine("Hello World");
            }, "--test",
            "Hello World (no argument required)");


        RegisterNewProjectCommand(rootCommand);
        RegisterNewModuleCommand(rootCommand);
        RegisterClearNuGetHttpCacheCommand(rootCommand);
        RegisterUpdateCommand(rootCommand);
        RegisterWebTypesCommand(rootCommand);

        optionRegister.FinalizeHandlers();

        var finalArgs = args.Length == 0 ? ["--help"] : args;
        return await rootCommand.Parse(finalArgs).InvokeAsync();
    }

    private static void RegisterClearNuGetHttpCacheCommand(RootCommand rootCommand)
    {
        var clearNuGetHttpCacheCommand = new Command("clear-nuget-http-cache", "Clear the NuGet HTTP cache using dotnet.");

        clearNuGetHttpCacheCommand.SetAction(async parseResult =>
        {
            try
            {
                using var process = Process.Start(new ProcessStartInfo("dotnet", "nuget locals http-cache --clear")
                {
                    UseShellExecute = false
                })!;

                await process.WaitForExitAsync();
                return process.ExitCode;
            }
            catch (Exception exception)
            {
                parseResult.InvocationConfiguration.Error.WriteLine(exception.Message);
                return 1;
            }
        });

        rootCommand.Subcommands.Add(clearNuGetHttpCacheCommand);
    }

    private static void RegisterWebTypesCommand(RootCommand rootCommand)
    {
        var webTypesCommand = new Command(WebTypesCommandName,
            "Generate TypeScript declarations for the [ExposeToWeb] interfaces of the given assemblies.");

        var assemblyOption = new Option<string[]>("--assembly", "-a")
        {
            Description = "Assembly to scan. Repeat the option for more assemblies.",
            Required = true
        };

        var outputOption = new Option<string>("--output", "-o")
        {
            Description = "The .d.ts file to write. It is only rewritten when its content changes.",
            Required = true
        };

        webTypesCommand.Options.Add(assemblyOption);
        webTypesCommand.Options.Add(outputOption);

        webTypesCommand.SetAction(parseResult =>
        {
            try
            {
                var assemblyPaths = parseResult.GetRequiredValue(assemblyOption);
                var outputPath = Path.GetFullPath(parseResult.GetRequiredValue(outputOption));

                var result = WebTypesGenerator.Generate(assemblyPaths);
                foreach (var warning in result.Warnings)
                {
                    parseResult.InvocationConfiguration.Error.WriteLine($"warning: {warning}");
                }

                var changed = WebTypesGenerator.WriteIfChanged(outputPath, result.Content);
                parseResult.InvocationConfiguration.Output.WriteLine(
                    $"{(changed ? "Generated" : "Up to date")}: {outputPath}");
                return 0;
            }
            catch (Exception exception)
            {
                parseResult.InvocationConfiguration.Error.WriteLine(exception.Message);
                return 1;
            }
        });

        rootCommand.Subcommands.Add(webTypesCommand);
    }

    private static void RegisterUpdateCommand(RootCommand rootCommand)
    {
        var updateCommand = new Command("update",
            $"Update the {ProductInfoExtended.CLIPackageId} global dotnet tool to the latest version.");

        updateCommand.SetAction(async parseResult =>
        {
            try
            {
                using var process = Process.Start(
                    new ProcessStartInfo("dotnet", $"tool update --global {ProductInfoExtended.CLIPackageId}")
                    {
                        UseShellExecute = false
                    })!;

                // On Windows this running process locks its own files under the tool store,
                // so 'dotnet tool update' can only replace them after we exit. Let it finish on its own.
                if (OperatingSystem.IsWindows())
                {
                    parseResult.InvocationConfiguration.Output.WriteLine(
                        $"Updating {ProductInfoExtended.CLIPackageId} in the background. Its output will follow below.");
                    return 0;
                }

                await process.WaitForExitAsync();
                return process.ExitCode;
            }
            catch (Exception exception)
            {
                parseResult.InvocationConfiguration.Error.WriteLine(exception.Message);
                return 1;
            }
        });

        rootCommand.Subcommands.Add(updateCommand);
    }

    private static void RegisterNewProjectCommand(RootCommand rootCommand)
    {
        var newProjectCommand = new Command("new",
            $"Create a new project from template. [-t|--template <{string.Join("|", NewProjectGenerator.TemplateNames)}>] " +
            "[-o|--output <directory>] [--package-version <version>] [-f|--overwrite] [--no-mutex-override]");

        var nameArgument = new Argument<string?>("name")
        {
            Description = "Project name."
        };

        var templateOption = new Option<string>("--template", "-t")
        {
            Description = $"Project template. Supported values: {string.Join(", ", NewProjectGenerator.TemplateNames)}.",
            DefaultValueFactory = _ => NewProjectGenerator.DefaultTemplateName
        };

        var outputOption = new Option<string?>("--output", "-o")
        {
            Description = "Output directory. Defaults to ./<ProjectName>."
        };

        var packageVersionOption = new Option<string?>("--package-version")
        {
            Description = "ZYC.Framework.Alpha package version. Defaults to the CLI product version."
        };

        var overwriteOption = new Option<bool>("--overwrite", "-f")
        {
            Description = "Overwrite existing files."
        };

        var noMutexOverrideOption = new Option<bool>("--no-mutex-override")
        {
            Description = "Do not write mutex-id.override. By default, templates that run on the framework host " +
                          "(minimal, modular, react, vue) write it with the project name, so the app gets its own single-instance mutex."
        };

        newProjectCommand.Arguments.Add(nameArgument);
        newProjectCommand.Options.Add(templateOption);
        newProjectCommand.Options.Add(outputOption);
        newProjectCommand.Options.Add(packageVersionOption);
        newProjectCommand.Options.Add(overwriteOption);
        newProjectCommand.Options.Add(noMutexOverrideOption);

        newProjectCommand.SetAction(parseResult =>
        {
            var output = parseResult.InvocationConfiguration.Output;
            var error = parseResult.InvocationConfiguration.Error;
            var name = parseResult.GetValue(nameArgument);

            if (string.IsNullOrWhiteSpace(name))
            {
                error.WriteLine("Project name is required. Pass <ProjectName> as the positional argument.");
                return 1;
            }

            var options = new NewProjectGenerationOptions
            {
                Name = name,
                Template = parseResult.GetValue(templateOption)!,
                OutputRoot = parseResult.GetValue(outputOption),
                PackageVersion = parseResult.GetValue(packageVersionOption),
                Overwrite = parseResult.GetValue(overwriteOption),
                WriteMutexOverride = !parseResult.GetValue(noMutexOverrideOption)
            };

            return NewProjectCommandRunner.Run(
                options,
                output.WriteLine,
                error.WriteLine,
                "Use 'zyc new --help' to view command usage.");
        });

        rootCommand.Subcommands.Add(newProjectCommand);
    }

    private static void RegisterNewModuleCommand(RootCommand rootCommand)
    {
        var newModuleCommand = new Command("new-module", "Create a new module from template.");

        var targetOption = new Option<string?>("--target", "-t")
        {
            Description = "Target module name."
        };

        var targetArgument = new Argument<string?>("target")
        {
            Description = "Target module name.",
            DefaultValueFactory = _ => null
        };

        var sourceRootOption = new Option<string?>("--src-root", "-s")
        {
            Description = "Source root directory. Defaults to the current directory."
        };

        var slnxOption = new Option<string?>("--slnx")
        {
            Description = "Optional slnx path. Omit to skip updating any slnx."
        };

        var overwriteOption = new Option<bool>("--overwrite", "-f")
        {
            Description = "Overwrite existing files."
        };

        newModuleCommand.Options.Add(targetOption);
        newModuleCommand.Arguments.Add(targetArgument);
        newModuleCommand.Options.Add(sourceRootOption);
        newModuleCommand.Options.Add(slnxOption);
        newModuleCommand.Options.Add(overwriteOption);

        newModuleCommand.SetAction(parseResult =>
        {
            var output = parseResult.InvocationConfiguration.Output;
            var error = parseResult.InvocationConfiguration.Error;
            var targetFromOption = parseResult.GetValue(targetOption);
            var targetFromArgument = parseResult.GetValue(targetArgument);

            if (!string.IsNullOrWhiteSpace(targetFromOption)
                && !string.IsNullOrWhiteSpace(targetFromArgument)
                && !string.Equals(targetFromOption, targetFromArgument, StringComparison.Ordinal))
            {
                error.WriteLine("Target was provided multiple times with different values.");
                return 1;
            }

            var target = !string.IsNullOrWhiteSpace(targetFromOption)
                ? targetFromOption
                : targetFromArgument;
            var sourceRoot = parseResult.GetValue(sourceRootOption);

            if (string.IsNullOrWhiteSpace(target))
            {
                error.WriteLine(
                    "Target is required. Pass --target <ModuleName> or provide <ModuleName> as positional argument.");
                return 1;
            }

            var options = new NewModuleGenerationOptions
            {
                Target = target,
                SourceRoot = sourceRoot,
                SlnxPath = parseResult.GetValue(slnxOption),
                Overwrite = parseResult.GetValue(overwriteOption)
            };

            return NewModuleCommandRunner.Run(
                options,
                output.WriteLine,
                error.WriteLine,
                "Use 'zyc new-module --help' to view command usage.");
        });

        rootCommand.Subcommands.Add(newModuleCommand);
    }
}
