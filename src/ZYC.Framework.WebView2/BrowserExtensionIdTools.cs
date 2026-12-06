using System.Security.Cryptography;

namespace ZYC.Framework.WebView2;

/// <summary>
///     Helpers for Chromium browser extension ids: 32 characters in the range <c>a</c>-<c>p</c>,
///     derived from the first 16 bytes of the SHA-256 hash of the extension public key.
/// </summary>
public static class BrowserExtensionIdTools
{
    private const int ExtensionIdLength = 32;

    /// <summary>
    ///     Returns <c>true</c> if <paramref name="value" /> is a well-formed, lower-case extension id.
    /// </summary>
    public static bool IsValid(string value)
    {
        if (value.Length != ExtensionIdLength)
        {
            return false;
        }

        return value.All(c => c is >= 'a' and <= 'p');
    }

    /// <summary>
    ///     Computes the extension id from a DER-encoded public key (SubjectPublicKeyInfo).
    /// </summary>
    public static string FromPublicKey(ReadOnlySpan<byte> publicKey)
    {
        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(publicKey, hash);
        return FromCrxIdBytes(hash[..16]);
    }

    /// <summary>
    ///     Computes the extension id from the base64 public key stored in the <c>key</c> field of <c>manifest.json</c>.
    /// </summary>
    public static string FromManifestKey(string manifestKey)
    {
        return FromPublicKey(Convert.FromBase64String(manifestKey.Trim()));
    }

    /// <summary>
    ///     Converts the 16-byte CRX id into its 32-character extension id form.
    /// </summary>
    public static string FromCrxIdBytes(ReadOnlySpan<byte> crxId)
    {
        if (crxId.Length != ExtensionIdLength / 2)
        {
            throw new ArgumentException(
                $"Invalid CRX id byte length <{crxId.Length}>.",
                nameof(crxId));
        }

        Span<char> chars = stackalloc char[ExtensionIdLength];
        for (var i = 0; i < crxId.Length; i++)
        {
            chars[i * 2] = (char)('a' + ((crxId[i] >> 4) & 0x0F));
            chars[i * 2 + 1] = (char)('a' + (crxId[i] & 0x0F));
        }

        return new string(chars);
    }
}
