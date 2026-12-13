namespace ZYC.Framework.CLI;

public class NewProjectGenerationOptions
{
    public string Name { get; init; } = string.Empty;

    public string Template { get; init; } = NewProjectGenerator.DefaultTemplateName;

    public string? OutputRoot { get; init; }

    public string? PackageVersion { get; init; }

    public bool Overwrite { get; init; }

    /// <summary>
    ///     Whether to write the mutex-id.override file of templates that run on the framework host, which gives the
    ///     generated app its own single-instance mutex. Defaults to <see langword="true" />.
    /// </summary>
    public bool WriteMutexOverride { get; init; } = true;
}