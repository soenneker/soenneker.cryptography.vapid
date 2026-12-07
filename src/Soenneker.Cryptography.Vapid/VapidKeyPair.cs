namespace Soenneker.Cryptography.Vapid;

/// <summary>A VAPID signing key pair in unpadded base64url format.</summary>
public sealed class VapidKeyPair
{
    internal VapidKeyPair(string publicKey, string privateKey)
    {
        PublicKey = publicKey;
        PrivateKey = privateKey;
    }

    /// <summary>The uncompressed P-256 point used as the Web Push application server key.</summary>
    public string PublicKey { get; }

    /// <summary>The 32-byte private scalar used by the application server to sign VAPID tokens.</summary>
    public string PrivateKey { get; }
}
