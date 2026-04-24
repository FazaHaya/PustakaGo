using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;
using PustakaGo.DTO;
using PustakaGo.Models;

namespace PustakaGo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategoriController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KategoriController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Kategoris
                .OrderBy(x => x.NamaKategori)
                .Select(x => new KategoriResponse
                {
                    IdKategori = x.IdKategori,
                    NamaKategori = x.NamaKategori!
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kategori = await _context.Kategoris
                .Where(x => x.IdKategori == id)
                .Select(x => new KategoriResponse
                {
                    IdKategori = x.IdKategori,
                    NamaKategori = x.NamaKategori!
                })
                .FirstOrDefaultAsync();

            if (kategori == null)
                return NotFound(new { message = "Kategori tidak ditemukan." });

            return Ok(kategori);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] KategoriRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.NamaKategori))
                return BadRequest(new { message = "Nama kategori wajib diisi." });

            var exist = await _context.Kategoris
                .AnyAsync(x => x.NamaKategori == request.NamaKategori);

            if (exist)
                return BadRequest(new { message = "Kategori sudah ada." });

            var kategori = new Kategori
            {
                NamaKategori = request.NamaKategori
            };

            _context.Kategoris.Add(kategori);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Kategori berhasil ditambahkan.",
                data = new
                {
                    kategori.IdKategori,
                    kategori.NamaKategori
                }
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] KategoriRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.NamaKategori))
                return BadRequest(new { message = "Nama kategori wajib diisi." });

            var kategori = await _context.Kategoris.FindAsync(id);

            if (kategori == null)
                return NotFound(new { message = "Kategori tidak ditemukan." });

            var exist = await _context.Kategoris
                .AnyAsync(x =>
                    x.NamaKategori == request.NamaKategori &&
                    x.IdKategori != id);

            if (exist)
                return BadRequest(new { message = "Nama kategori sudah dipakai." });

            kategori.NamaKategori = request.NamaKategori;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Kategori berhasil diupdate." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var kategori = await _context.Kategoris.FindAsync(id);

            if (kategori == null)
                return NotFound(new { message = "Kategori tidak ditemukan." });

            var dipakai = await _context.Bukus
                .AnyAsync(x => x.IdKategori == id);

            if (dipakai)
                return BadRequest(new
                {
                    message = "Kategori sedang dipakai oleh buku dan tidak bisa dihapus."
                });

            _context.Kategoris.Remove(kategori);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Kategori berhasil dihapus." });
        }
    }
}