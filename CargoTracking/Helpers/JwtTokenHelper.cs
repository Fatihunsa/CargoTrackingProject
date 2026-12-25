using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CargoTracking.Models;
using Microsoft.IdentityModel.Tokens;

namespace CargoTracking.Helpers
{
    public class JwtTokenHelper
    {
        private const int MinKeyBytes = 32; // HMAC-SHA256 için en az 256 bit

        private readonly IConfiguration _configuration;

        public JwtTokenHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static bool HasValidKey(IConfiguration configuration) =>
            Encoding.UTF8.GetByteCount(configuration["Jwt:Key"] ?? string.Empty) >= MinKeyBytes;

        public static SymmetricSecurityKey GetSigningKey(IConfiguration configuration)
        {
            byte[] key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? string.Empty);
            if (key.Length < MinKeyBytes)
            {
                throw new InvalidOperationException(
                    $"Jwt:Key ayarlanmamış ya da {MinKeyBytes} karakterden kısa. " +
                    "Anahtarı 'dotnet user-secrets set \"Jwt:Key\" \"<anahtar>\"' ile ekleyin (bkz. README.md).");
            }

            return new SymmetricSecurityKey(key);
        }

        public string GenerateToken(User user)
        {
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                Expires = DateTime.UtcNow.AddMinutes(_configuration.GetValue("Jwt:ExpiryInMinutes", 60)),
                Subject = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                ]),
                SigningCredentials = new SigningCredentials(
                    GetSigningKey(_configuration), SecurityAlgorithms.HmacSha256)
            };

            var handler = new JwtSecurityTokenHandler();
            return handler.WriteToken(handler.CreateToken(descriptor));
        }
    }
}
