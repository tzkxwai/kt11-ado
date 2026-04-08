namespace kt11_ado.Services;

public interface ILibsodiumCryptoService
{
    string Encrypt(string plaintext, string password);
    string Decrypt(string packageBase64, string password);
}
