using System.IO;
using System.Security.Cryptography;
using System.Text;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.CoreToolkit.Extensions.Persistence;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.Accounts.Abstractions;

namespace ZYC.Framework.Modules.Accounts;

[RegisterSingleInstanceAs(typeof(IAccountTokenStore))]
internal class DpapiAccountTokenStore : IAccountTokenStore
{
    private const string TokenFileExtension = ".bin";

    public DpapiAccountTokenStore(IDataFileManager dataFileManager)
    {
        RootDirectory = Path.Combine(dataFileManager.GetDirectory(typeof(DpapiAccountTokenStore)), "tokens");
    }

    private string RootDirectory { get; }

    public async Task<byte[]?> GetAsync(string providerId, string key, CancellationToken cancellationToken)
    {
        var folder = GetProviderFolder(providerId);
        var id = Sanitize(key);

        var protectedPayload = await folder.ReadAsync(id, cancellationToken);
        if (protectedPayload == null)
        {
            return null;
        }

        try
        {
            return ProtectedData.Unprotect(protectedPayload, GetEntropy(providerId, key), DataProtectionScope.CurrentUser);
        }
        catch (CryptographicException)
        {
            folder.Delete(id);
            return null;
        }
    }

    public async Task SetAsync(string providerId, string key, byte[] payload, CancellationToken cancellationToken)
    {
        var protectedPayload = ProtectedData.Protect(payload, GetEntropy(providerId, key), DataProtectionScope.CurrentUser);
        await GetProviderFolder(providerId).WriteAsync(Sanitize(key), protectedPayload, cancellationToken);
    }

    public Task RemoveAsync(string providerId, string key, CancellationToken cancellationToken)
    {
        GetProviderFolder(providerId).Delete(Sanitize(key));
        return Task.CompletedTask;
    }

    public Task ClearProviderAsync(string providerId, CancellationToken cancellationToken)
    {
        var providerDirectory = GetProviderFolder(providerId).DirectoryPath;
        if (Directory.Exists(providerDirectory))
        {
            Directory.Delete(providerDirectory, true);
        }

        return Task.CompletedTask;
    }

    private BlobFolder GetProviderFolder(string providerId)
    {
        return new BlobFolder(Path.Combine(RootDirectory, Sanitize(providerId)), TokenFileExtension);
    }

    private static byte[] GetEntropy(string providerId, string key)
    {
        return Encoding.UTF8.GetBytes($"ZYC.Framework.Accounts:{providerId}:{key}");
    }

    private static string Sanitize(string value)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var chars = value.Select(c => invalidChars.Contains(c) ? '_' : c).ToArray();
        return new string(chars);
    }
}
