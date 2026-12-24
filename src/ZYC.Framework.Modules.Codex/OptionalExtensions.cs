using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex;

internal static class OptionalExtensions
{
    /// <summary>Returns default when the value is not specified instead of throwing on <c>Value</c>.</summary>
    public static T? GetValueOrDefault<T>(this Optional<T> optional)
    {
        return optional.IsSpecified ? optional.Value : default;
    }
}
