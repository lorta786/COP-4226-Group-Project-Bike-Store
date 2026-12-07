using System.Security.Cryptography;

namespace BikeStore
{
    // Hashes and checks passwords. The real password is never stored.
    public static class PasswordHasher
    {
        private const int SaltSize = 16;          // 16 bytes = 24 Base64 characters
        private const int HashSize = 32;          // 32 bytes = 44 Base64 characters
        private const int Iterations = 600_000;   // OWASP recommendation for PBKDF2-SHA256
        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

        // Used by Create Account and Forgot Password.
        // Returns a new hash and a new random salt, both as Base64 text.
        public static (string Hash, string Salt) HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        // Used by Log In and Forgot Password.
        // Hashes the typed password with the stored salt and compares the result.
        public static bool VerifyPassword(string password, string storedHash, string storedSalt)
        {
            try
            {
                byte[] salt = Convert.FromBase64String(storedSalt);
                byte[] expected = Convert.FromBase64String(storedHash);
                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, expected.Length);

                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;   // stored hash or salt is not valid Base64
            }
        }
    }
}