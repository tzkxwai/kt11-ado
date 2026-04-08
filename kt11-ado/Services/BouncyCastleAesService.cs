using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Paddings;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace kt11_ado.Services;

public sealed class BouncyCastleAesService : IBouncyCastleAesService
{
    private const int IvLength = 16;
    private const int KeyLength = 32;

    public string Encrypt(string plaintext, string password)
    {
        ArgumentNullException.ThrowIfNull(plaintext);
        ArgumentNullException.ThrowIfNull(password);

        var key = DeriveKey(password);
        var iv = new byte[IvLength];
        new SecureRandom().NextBytes(iv);

        var plainBytes = Encoding.UTF8.GetBytes(plaintext);
        var cipherBytes = RunCipher(encrypt: true, plainBytes, key, iv);

        var combined = new byte[IvLength + cipherBytes.Length];
        Buffer.BlockCopy(iv, 0, combined, 0, IvLength);
        Buffer.BlockCopy(cipherBytes, 0, combined, IvLength, cipherBytes.Length);

        return Convert.ToBase64String(combined);
    }

    public string Decrypt(string ciphertextBase64, string password)
    {
        ArgumentNullException.ThrowIfNull(ciphertextBase64);
        ArgumentNullException.ThrowIfNull(password);

        var combined = Convert.FromBase64String(ciphertextBase64);
        if (combined.Length <= IvLength)
            throw new CryptographicException("Неверный формат: слишком короткие данные.");

        var iv = new byte[IvLength];
        Buffer.BlockCopy(combined, 0, iv, 0, IvLength);
        var cipherBytes = new byte[combined.Length - IvLength];
        Buffer.BlockCopy(combined, IvLength, cipherBytes, 0, cipherBytes.Length);

        var key = DeriveKey(password);
        var plainBytes = RunCipher(encrypt: false, cipherBytes, key, iv);
        return Encoding.UTF8.GetString(plainBytes);
    }

    private static byte[] DeriveKey(string password)
    {
        var pwdBytes = Encoding.UTF8.GetBytes(password);
        var digest = new Sha256Digest();
        digest.BlockUpdate(pwdBytes, 0, pwdBytes.Length);
        var key = new byte[KeyLength];
        digest.DoFinal(key, 0);
        return key;
    }

    private static byte[] RunCipher(bool encrypt, byte[] input, byte[] key, byte[] iv)
    {
        var cipher = new PaddedBufferedBlockCipher(new CbcBlockCipher(new AesEngine()));
        cipher.Init(encrypt, new ParametersWithIV(new KeyParameter(key), iv));

        var outBuf = new byte[cipher.GetOutputSize(input.Length)];
        var len = cipher.ProcessBytes(input, 0, input.Length, outBuf, 0);
        len += cipher.DoFinal(outBuf, len);
        return outBuf.AsSpan(0, len).ToArray();
    }
}
