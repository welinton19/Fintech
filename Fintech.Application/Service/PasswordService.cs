using Fintech.Application.InterfaceService;
using Konscious.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Fintech.Application.Service;

public class PasswordService : IPasswordService
{
    private readonly string _pepper;

    public PasswordService(IConfiguration configuration) 
    {
        _pepper = configuration["Security:Pepper"]
           ?? throw new ArgumentException("Pepper não configurado.");
    }
    public string Hash(string password)
    {
        var salt = GerarSalt();
        var hash = ComputarHash(password, salt);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string hashedPassword)
    {
        var partes = hashedPassword.Split('.');
        if (partes.Length != 2)
            return false;

        var salt = Convert.FromBase64String(partes[0]);
        var hashEsperado = Convert.FromBase64String(partes[1]);
        var hashAtual = ComputarHash(password, salt);

        return CryptographicOperations.FixedTimeEquals(hashAtual, hashEsperado);
    }

    private byte[] ComputarHash(string password, byte[] salt)
    {
        var senhaComPepper = $"{password}{_pepper}";
        var argon2 = new Argon2id(Encoding.UTF8.GetBytes(senhaComPepper))
        {
            Salt = salt,
            Iterations = 4,
            MemorySize = 65536,
            DegreeOfParallelism = 2
        };
        return argon2.GetBytes(32);
    }

    private static byte[] GerarSalt()
    {
        var salt = new byte[16];
        RandomNumberGenerator.Fill(salt);
        return salt;
    }
}
