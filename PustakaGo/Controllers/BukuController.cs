using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;
using PustakaGo.DTO;
using PustakaGo.Models;

namespace PustakaGo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BukuController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BukuController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Bukus
                .Include(x => x.Kategori)
                .Select(x => new BukuResponse
                {
                    IdBuku = x.IdBuku,
                    Judul = x.Judul,
                    Penulis = x.Penulis,
                    Penerbit = x.Penerbit,
                    TahunTerbit = x.TahunTerbit ?? 0,
                    Stok = x.Stok,
                    Cover = x.Cover,
                    Kategori = x.Kategori != null
                        ? x.Kategori.NamaKategori
                        : "-"
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.Bukus
                .Where(x => x.IdBuku == id)
                .Select(x => new
                {
                    idBuku = x.IdBuku,
                    kodeBuku = x.KodeBuku,
                    judul = x.Judul,
                    penulis = x.Penulis,
                    penerbit = x.Penerbit,
                    tahunTerbit = x.TahunTerbit,
                    stok = x.Stok,
                    cover = x.Cover,
                    deskripsi = x.Deskripsi,
                    idKategori = x.IdKategori
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound(new { message = "Data buku tidak ditemukan" });

            return Ok(data);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string keyword)
        {
            var data = await _context.Bukus
                .Include(x => x.Kategori)
                .Where(x =>
                    x.Judul.Contains(keyword) ||
                    x.Penulis.Contains(keyword) ||
                    x.Penerbit.Contains(keyword))
                .Select(x => new BukuResponse
                {
                    IdBuku = x.IdBuku,
                    Judul = x.Judul,
                    Penulis = x.Penulis,
                    Penerbit = x.Penerbit,
                    TahunTerbit = x.TahunTerbit ?? 0,
                    Stok = x.Stok,
                    Cover = x.Cover,
                    Kategori = x.Kategori != null
                        ? x.Kategori.NamaKategori
                        : "-"
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BukuRequest request)
        {
            bool kodeExist = await _context.Bukus.AnyAsync(x => x.KodeBuku == request.KodeBuku);
            if (kodeExist) return BadRequest(new { message = "Kode buku sudah digunakan." });

            var buku = new Buku
            {
                Judul = request.Judul,
                Penulis = request.Penulis,
                Penerbit = request.Penerbit,
                TahunTerbit = request.TahunTerbit,
                Stok = request.Stok,
                IdKategori = request.IdKategori,
                KodeBuku = request.KodeBuku,
                Cover = request.Cover,
                Deskripsi = request.Deskripsi,
                CreatedAt = DateTime.Now
            };

            _context.Bukus.Add(buku);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Buku berhasil ditambahkan." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BukuRequest request)
        {
            var buku = await _context.Bukus.FindAsync(id);
            if (buku == null) return NotFound(new { message = "Buku tidak ditemukan." });

            buku.Judul = request.Judul;
            buku.Penulis = request.Penulis;
            buku.Penerbit = request.Penerbit;
            buku.TahunTerbit = request.TahunTerbit;
            buku.Stok = request.Stok;
            buku.IdKategori = request.IdKategori;
            buku.KodeBuku = request.KodeBuku;
            buku.Cover = request.Cover;
            buku.Deskripsi = request.Deskripsi;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Buku berhasil diupdate." });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var buku = await _context.Bukus.FindAsync(id);

            if (buku == null)
                return NotFound(new
                {
                    message = "Buku tidak ditemukan."
                });

            _context.Bukus.Remove(buku);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Buku berhasil dihapus."
            });
        }
    }
}