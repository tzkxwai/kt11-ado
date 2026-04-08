namespace kt11_ado.Services;

public interface IBouncyCastleAesService
{
    string Encrypt(string plaintext, string password);
    string Decrypt(string ciphertextBase64, string password);
}
