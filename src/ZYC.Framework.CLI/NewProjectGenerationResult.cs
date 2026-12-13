namespace ZYC.Framework.CLI;

public class NewProjectGenerationResult
{
    public required string Name { get; init; }

    public required string Template { get; init; }

    public required string OutputRoot { get; init; }

    public required IReadOnlyList<string> GeneratedFiles { get; init; }

    /// <summary>
    ///     The value written to mutex-id.override, or <see langword="null" /> when the file was not written.
    /// </summary>
    public string? MutexOverrideId { get; init; }
}