using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;
using PustakaGo.Models;

namespace PustakaGo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Users
                .Select(x => new
                {
                    x.IdUser,
                    x.Nama,
                    x.Username,
                    x.Email,
                    x.Role,
                    x.CreatedAt
                })
                .OrderByDescending(x => x.IdUser)
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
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
                return NotFound(new
                {
                    message = "User tidak ditemukan."
                });

            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PustakaGo.DTO.UserRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Password))
                    return BadRequest(new { message = "Password tidak boleh kosong." });

                if (await _context.Users.AnyAsync(x => x.Username == request.Username))
                    return BadRequest(new { message = "Username sudah digunakan." });

                if (await _context.Users.AnyAsync(x => x.Email == request.Email))
                    return BadRequest(new { message = "Email sudah digunakan." });

                var user = new User
                {
                    Nama = request.Nama,
                    Email = request.Email,
                    Username = request.Username,
                    Role = request.Role,
                    Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return Ok(new { message = "User berhasil ditambahkan." });
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return StatusCode(500, new { message = "Gagal simpan: " + message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PustakaGo.DTO.UserRequest request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "User tidak ditemukan." });

            if (await _context.Users.AnyAsync(x => x.Username == request.Username && x.IdUser != id))
                return BadRequest(new { message = "Username sudah dipakai." });

            user.Nama = request.Nama;
            user.Username = request.Username;
            user.Email = request.Email;
            user.Role = request.Role;

            await _context.SaveChangesAsync();
            return Ok(new { message = "User berhasil diupdate." });
        }

        [HttpPut("reset-password/{id}")]
        public async Task<IActionResult> ResetPassword(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound(new
                {
                    message = "User tidak ditemukan."
                });

            user.Password =
                BCrypt.Net.BCrypt.HashPassword("12345");

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Password berhasil direset ke 12345."
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound(new
                {
                    message = "User tidak ditemukan."
                });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User berhasil dihapus."
            });
        }
    }
}