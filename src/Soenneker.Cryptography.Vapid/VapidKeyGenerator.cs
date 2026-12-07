using System;
using System.Buffers.Text;
using System.Security.Cryptography;

namespace Soenneker.Cryptography.Vapid;

/// <summary>Generates VAPID signing keys for Web Push.</summary>
public static class VapidKeyGenerator
{
    /// <summary>Creates a fresh P-256 signing key and exports both halves using unpadded base64url.</summary>
    public static VapidKeyPair Generate()
    {
        using ECDsa signingKey = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        ECParameters parameters = signingKey.ExportParameters(true);
        byte[] privateKey = parameters.D!;

        try
        {
            Span<byte> publicKey = stackalloc byte[65];
            publicKey[0] = 0x04;
            parameters.Q.X!.CopyTo(publicKey[1..33]);
            parameters.Q.Y!.CopyTo(publicKey[33..]);

            return new VapidKeyPair(Base64Url.EncodeToString(publicKey), Base64Url.EncodeToString(privateKey));
        }
        finally
        {
            CryptographicOperations.ZeroMemory(privateKey);
        }
    }
}
