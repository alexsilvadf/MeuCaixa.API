using System.Security.Cryptography;
using MeuCaixa.Application.Interface;

namespace MeuCaixa.Application.Services;

public class SenhaHasher : ISenhaHasher
{
    private const int Iteracoes = 100_000;
    private const int TamanhoSalt = 16;
    private const int TamanhoHash = 32;

    public string Hash(string senha)
    {
        var salt = RandomNumberGenerator.GetBytes(TamanhoSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(senha, salt, Iteracoes, HashAlgorithmName.SHA256, TamanhoHash);
        return $"pbkdf2${Iteracoes}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string hash, string senha)
    {
        var partes = hash.Split('$');
        if (partes.Length != 4 || partes[0] != "pbkdf2")
        {
            return false;
        }

        if (!int.TryParse(partes[1], out var iteracoes))
        {
            return false;
        }

        var salt = Convert.FromBase64String(partes[2]);
        var esperado = Convert.FromBase64String(partes[3]);
        var atual = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes, HashAlgorithmName.SHA256, esperado.Length);
        return CryptographicOperations.FixedTimeEquals(atual, esperado);
    }
}
