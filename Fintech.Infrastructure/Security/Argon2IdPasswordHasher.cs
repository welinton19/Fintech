using Konscious.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;

namespace Fintech.Infrastructure.Security;

public class Argon2IdPasswordHasher<True> : IPasswordHasher<True> where True : class
{
    private const int SaltSize = 16; // 128 bits
    private const int HashSize = 32; // 256 bits
    private const int Interations = 4; // Number of iterations (time cost)
    private const int MemorySize = 1024 * 64; // Memory cost (64 MB) Dificult Attack of GPU and ASIC
    private const int DegreeOfParallelism = 2; // Degree of parallelism

    private readonly string _pepper;

    public Argon2IdPasswordHasher(IConfiguration configuration)
    {
        _pepper = configuration["Security:Pepper"]
            ?? throw new ArgumentNullException("Security:Pepper");
    }

    public string HashPassword(True user, string password)
    {
        var salt = GenerateSalt();
        var hash = ComputeHash(password, salt);
        
        var saltBase64 = Convert.ToBase64String(salt);
        var hashBase64 = Convert.ToBase64String(hash);

        return $"{saltBase64}.{hashBase64}";
    }

    public PasswordVerificationResult VerifyHashedPassword(True user, string hashedPassword, string providedPassword)
    {
        var parts = hashedPassword.Split('.');
        if (parts.Length != 2)
        {
            return PasswordVerificationResult.Failed;
        }

        var salt = Convert.FromBase64String(parts[0]);
        var expectedHash = Convert.FromBase64String(parts[1]);

        var actualHash = ComputeHash(providedPassword, salt);

        return CryptographicOperations.FixedTimeEquals(expectedHash, actualHash)
            ? PasswordVerificationResult.Success
            : PasswordVerificationResult.Failed;
    }

    private static byte[] GenerateSalt()
    {
        var salt = new byte[SaltSize];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(salt);
        return salt;
    }

    private byte[] ComputeHash(string password, byte[] salt)
    {
        var passwordWithPepper = $"{password}{_pepper}";

        var argon2 = new Argon2id(System.Text.Encoding.UTF8.GetBytes(passwordWithPepper))
        {
            Salt = salt,
            Iterations = Interations,
            MemorySize = MemorySize,
            DegreeOfParallelism = DegreeOfParallelism
        };

        return argon2.GetBytes(HashSize);
    }
}
