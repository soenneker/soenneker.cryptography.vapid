using System.Buffers.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Soenneker.Cryptography.Vapid.Tests;

public sealed class VapidKeyGeneratorTests
{
    [Test]
    public async Task GeneratedKeysCanSignAndVerify()
    {
        VapidKeyPair keys = VapidKeyGenerator.Generate();
        byte[] point = Base64Url.DecodeFromChars(keys.PublicKey);
        byte[] scalar = Base64Url.DecodeFromChars(keys.PrivateKey);

        await Assert.That(keys.PublicKey.Length).IsEqualTo(87);
        await Assert.That(keys.PrivateKey.Length).IsEqualTo(43);
        await Assert.That(point.Length).IsEqualTo(65);
        await Assert.That(point[0]).IsEqualTo((byte)4);
        await Assert.That(scalar.Length).IsEqualTo(32);

        using ECDsa signer = ECDsa.Create(new ECParameters { Curve = ECCurve.NamedCurves.nistP256, D = scalar });
        using ECDsa verifier = ECDsa.Create(new ECParameters
        {
            Curve = ECCurve.NamedCurves.nistP256,
            Q = new ECPoint { X = point[1..33], Y = point[33..] }
        });

        byte[] signature = signer.SignData("VAPID"u8, HashAlgorithmName.SHA256);
        await Assert.That(verifier.VerifyData("VAPID"u8, signature, HashAlgorithmName.SHA256)).IsTrue();
        await Assert.That(VapidKeyGenerator.Generate().PublicKey == keys.PublicKey).IsFalse();
    }
}
