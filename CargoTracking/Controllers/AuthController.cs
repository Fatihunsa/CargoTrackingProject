using CargoTracking.Data;
using CargoTracking.DTOs;
using CargoTracking.Helpers;
using CargoTracking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CargoTracking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDataContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly JwtTokenHelper _jwtTokenHelper;

        public AuthController(AppDataContext context, IPasswordHasher passwordHasher, JwtTokenHelper jwtTokenHelper)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtTokenHelper = jwtTokenHelper;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            string username = dto.Username.Trim();
            string email = NormalizeEmail(dto.Email);

            if (await _context.Users.AnyAsync(u => u.Email == email || u.Username == username))
                return UserAlreadyExists();

            byte[] salt = _passwordHasher.GenerateSalt();
            var user = new User
            {
                Username = username,
                Email = email,
                PasswordSalt = Convert.ToBase64String(salt),
                PasswordHash = _passwordHasher.Hash(dto.Password, salt)
                // Role istemciden alınmaz, varsayılan "Customer" kalır.
            };

            _context.Users.Add(user);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                // Aynı anda gelen iki kayıt isteğinde benzersiz index devreye girer.
                return UserAlreadyExists();
            }

            return StatusCode(StatusCodes.Status201Created,
                new { user.Id, user.Username, user.Email, user.Role });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            string email = NormalizeEmail(dto.Email);
            var user = await _context.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email);

            // Hangi bilginin yanlış olduğu bilerek söylenmez.
            if (user == null || !_passwordHasher.Verify(dto.Password, user.PasswordHash, user.PasswordSalt))
                return Unauthorized(new { Mesaj = "E-posta veya şifre hatalı." });

            return Ok(new { Token = _jwtTokenHelper.GenerateToken(user) });
        }

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        private ConflictObjectResult UserAlreadyExists() =>
            Conflict(new { Mesaj = "Bu e-posta veya kullanıcı adı zaten kayıtlı." });
    }
}
