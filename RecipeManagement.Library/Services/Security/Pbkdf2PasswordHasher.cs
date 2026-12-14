using System.Globalization;
using System.Security.Cryptography;

namespace RecipeManagement.Library.Services.Security;

/// <summary>
/// Hasht Passwörter mit PBKDF2 (HMAC-SHA256) und einem zufälligen Salt pro Passwort. Der gespeicherte Wert hat die Form
/// <c>PBKDF2-SHA256.Iterationen.Salt.Hash</c>. Weil die Iterationszahl im Wert steht, bleiben gespeicherte Hashes auch
/// nach einer späteren Erhöhung der Iterationszahl prüfbar.
/// </summary>
internal sealed class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const string Algorithm = "PBKDF2-SHA256";
    private const int DefaultIterations = 600_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private static readonly HashAlgorithmName HashAlgorithm = HashAlgorithmName.SHA256;

    private readonly int _iterations;

    public Pbkdf2PasswordHasher() : this(DefaultIterations) { }

    /// <summary>Erlaubt Tests eine geringere Iterationszahl, damit sie schnell bleiben.</summary>
    internal Pbkdf2PasswordHasher(int iterations) => _iterations = iterations;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, _iterations, HashAlgorithm, HashSize);
        return string.Join('.', Algorithm, _iterations.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(salt), Convert.ToBase64String(hash));
    }

    public bool Verify(string password, string passwordHash)
    {
        var parts = passwordHash.Split('.');
        if (parts.Length != 4 || parts[0] != Algorithm
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var iterations)
            || iterations < 1)
            return false;

        byte[] salt;
        byte[] expected;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            expected = Convert.FromBase64String(parts[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        if (expected.Length != HashSize)
            return false;

        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithm, HashSize);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
