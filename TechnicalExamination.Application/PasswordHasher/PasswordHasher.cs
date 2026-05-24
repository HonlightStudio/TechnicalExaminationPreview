namespace TechnicalExamination.Application.PasswordHasher;

using System.Security.Cryptography;
//AI Generated
public static class PasswordHasher
{
    private const int SaltSize = 16;       // 128 bit
    private const int HashSize = 32;       // 256 bit
    private const int Iterations = 350_000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    /// <summary>
    /// Hashes a plain-text password using PBKDF2-SHA256.
    /// Returns a Base64 string in format: {iterations}.{salt}.{hash}
    /// </summary>
    public static string HashPassword(this string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    /// <summary>
    /// Verifies a plain-text password against a stored hash.
    /// </summary>
    public static bool VerifyPassword(this string password, string hashedPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        ArgumentException.ThrowIfNullOrWhiteSpace(hashedPassword);

        string[] parts = hashedPassword.Split('.');
        if (parts.Length != 3)
            return false;

        if (!int.TryParse(parts[0], out int iterations))
            return false;

        byte[] salt = Convert.FromBase64String(parts[1]);
        byte[] storedHash = Convert.FromBase64String(parts[2]);

        byte[] inputHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, storedHash.Length);

        // CryptographicOperations.FixedTimeEquals prevents timing attacks
        return CryptographicOperations.FixedTimeEquals(inputHash, storedHash);
    }
}
