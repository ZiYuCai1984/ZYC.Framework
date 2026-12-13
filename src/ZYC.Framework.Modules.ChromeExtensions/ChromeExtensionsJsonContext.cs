using System.Text.Json.Serialization;
using ZYC.Framework.Modules.ChromeExtensions.Abstractions;

namespace ZYC.Framework.Modules.ChromeExtensions;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(List<ChromeInstalledExtension>))]
internal partial class ChromeExtensionsJsonContext : JsonSerializerContext
{
}
