using System.Security.Cryptography;
using System.Text;
using Sodium;

namespace kt11_ado.Services;

public sealed class LibsodiumCryptoService : ILibsodiumCryptoService
{
    private const int NonceLength = 24;
    public string Encrypt(string plaintext, string password)
    {
        ArgumentNullException.ThrowIfNull(plaintext);
        ArgumentNullException.ThrowIfNull(password);

        var key = DeriveKey(password);
        var nonce = SecretBox.GenerateNonce();
        var plainBytes = Encoding.UTF8.GetBytes(plaintext);
        var cipherBytes = SecretBox.Create(plainBytes, nonce, key);

        var combined = new byte[nonce.Length + cipherBytes.Length];
        Buffer.BlockCopy(nonce, 0, combined, 0, nonce.Length);
        Buffer.BlockCopy(cipherBytes, 0, combined, nonce.Length, cipherBytes.Length);

        return Convert.ToBase64String(combined);
    }

    public string Decrypt(string packageBase64, string password)
    {
        ArgumentNullException.ThrowIfNull(packageBase64);
        ArgumentNullException.ThrowIfNull(password);

        var combined = Convert.FromBase64String(packageBase64);
        if (combined.Length <= NonceLength)
            throw new CryptographicException("Неверный формат: слишком короткие данные.");

        var nonce = new byte[NonceLength];
        Buffer.BlockCopy(combined, 0, nonce, 0, NonceLength);
        var cipherBytes = new byte[combined.Length - NonceLength];
        Buffer.BlockCopy(combined, NonceLength, cipherBytes, 0, cipherBytes.Length);

        var key = DeriveKey(password);
        var plainBytes = SecretBox.Open(cipherBytes, nonce, key);
        return Encoding.UTF8.GetString(plainBytes);
    }

    private static byte[] DeriveKey(string password)
    {
        var pwdBytes = Encoding.UTF8.GetBytes(password);
        return GenericHash.Hash(pwdBytes, null, 32);
    }
}
