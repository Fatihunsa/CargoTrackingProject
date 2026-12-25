using System.Security.Cryptography;

namespace CargoTracking.Helpers
{
    public interface IPasswordHasher
    {
        byte[] GenerateSalt();
        string Hash(string password, byte[] salt);
        bool Verify(string password, string storedHash, string storedSalt);
    }

    public class PasswordHasher : IPasswordHasher
    {
        private const int SaltSize = 16; // 128 bit
        private const int HashSize = 32; // 256 bit

        // Bu değer değişirse eski kayıtların hash'i tutmaz ve kullanıcılar giriş yapamaz.
        private const int Iterations = 600_000;
        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

        public byte[] GenerateSalt() => RandomNumberGenerator.GetBytes(SaltSize);

        public string Hash(string password, byte[] salt)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);
            return Convert.ToBase64String(hash);
        }

        public bool Verify(string password, string storedHash, string storedSalt)
        {
            string hash = Hash(password, Convert.FromBase64String(storedSalt));

            // Karşılaştırma süresinden bilgi sızmaması için sabit zamanlı karşılaştırma
            return CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(hash),
                Convert.FromBase64String(storedHash));
        }
    }
}
