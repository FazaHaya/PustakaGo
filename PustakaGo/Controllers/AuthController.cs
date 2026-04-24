using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;
using PustakaGo.DTO;
using PustakaGo.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace PustakaGo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == request.Username);

            if (user == null)
            {
                return BadRequest(new { message = "Username tidak ditemukan." });
            }

            bool isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);

            if (!isValidPassword)
            {
                return BadRequest(new { message = "Password salah." });
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.IdUser.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(
                claims,
            "CookieAuth"
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                "CookieAuth",
                principal
            );

            return Ok(new
            {
                message = "Login berhasil",
                data = new
                {
                    user.IdUser,
                    user.Nama,
                    user.Username,
                    user.Email,
                    user.Role
                }
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Nama) ||
                string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.ConfirmPassword))
            {
                return BadRequest(new
                {
                    message = "Semua field wajib diisi."
                });
            }

            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest(new
                {
                    message = "Password dan konfirmasi password tidak cocok."
                });
            }

            bool usernameExist = await _context.Users
                .AnyAsync(x => x.Username == request.Username);

            if (usernameExist)
            {
                return BadRequest(new
                {
                    message = "Username sudah digunakan."
                });
            }

            bool emailExist = await _context.Users
                .AnyAsync(x => x.Email == request.Email);

            if (emailExist)
            {
                return BadRequest(new
                {
                    message = "Email sudah digunakan."
                });
            }

            var user = new User
            {
                Nama = request.Nama,
                Username = request.Username,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = "Siswa",
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Registrasi berhasil."
            });
        }

        [HttpGet("profile/{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var user = await _context.Users
                .Where(x => x.IdUser == id)
                .Select(x => new
                {
                    x.IdUser,
                    x.Nama,
                    x.Username,
                    x.Email,
                    x.Role,
                    x.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User tidak ditemukan."
                });
            }

            return Ok(user);
        }

        [HttpPut("profile/{id}")]
        public async Task<IActionResult> UpdateProfile(
            int id,
            [FromBody] UpdateProfileRequest request)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User tidak ditemukan."
                });
            }

            bool usernameUsed = await _context.Users.AnyAsync(x =>
                x.Username == request.Username &&
                x.IdUser != id);

            if (usernameUsed)
            {
                return BadRequest(new
                {
                    message = "Username sudah dipakai."
                });
            }

            bool emailUsed = await _context.Users.AnyAsync(x =>
                x.Email == request.Email &&
                x.IdUser != id);

            if (emailUsed)
            {
                return BadRequest(new
                {
                    message = "Email sudah dipakai."
                });
            }

            user.Nama = request.Nama;
            user.Username = request.Username;
            user.Email = request.Email;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Profil berhasil diperbarui."
            });
        }

        [HttpPut("change-password/{id}")]
        public async Task<IActionResult> ChangePassword(
            int id,
            [FromBody] ChangePasswordRequest request)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User tidak ditemukan."
                });
            }

            bool validOldPassword =
                BCrypt.Net.BCrypt.Verify(
                    request.PasswordLama,
                    user.Password);

            if (!validOldPassword)
            {
                return BadRequest(new
                {
                    message = "Password lama salah."
                });
            }

            user.Password =
                BCrypt.Net.BCrypt.HashPassword(request.PasswordBaru);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Password berhasil diubah."
            });
        }

        [HttpPut("reset-password/{id}")]
        public async Task<IActionResult> ResetPassword(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User tidak ditemukan."
                });
            }

            user.Password =
                BCrypt.Net.BCrypt.HashPassword("12345");

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Password berhasil direset ke 12345."
            });
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(x => new
                {
                    x.IdUser,
                    x.Nama,
                    x.Username,
                    x.Email,
                    x.Role
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User tidak ditemukan."
                });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User berhasil dihapus."
            });
        }
    }
}