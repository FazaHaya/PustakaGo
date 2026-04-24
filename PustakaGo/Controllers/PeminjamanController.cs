using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;
using PustakaGo.DTO;
using PustakaGo.Models;

namespace PustakaGo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeminjamanController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PeminjamanController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("pinjam")]
        public async Task<IActionResult> Pinjam([FromBody] PinjamRequest request)
        {
            if (request.IdBuku == null || !request.IdBuku.Any())
                return BadRequest(new { message = "Pilih minimal satu buku." });

            var peminjaman = new Peminjaman
            {
                IdUser = request.IdUser,
                TanggalPinjam = DateTime.Now,
                BatasKembali = DateTime.Now.AddDays(request.LamaHari),
                Status = "Menunggu",
                CreatedAt = DateTime.Now
            };

            _context.Peminjamans.Add(peminjaman);
            await _context.SaveChangesAsync();

            foreach (var idBuku in request.IdBuku)
            {
                var detail = new DetailPeminjaman
                {
                    IdPeminjaman = peminjaman.IdPeminjaman,
                    IdBuku = idBuku,
                    Jumlah = 1
                };
                _context.DetailPeminjamans.Add(detail);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Pengajuan peminjaman berhasil diajukan." });
        }

        [HttpPut("approve")]
        public async Task<IActionResult> Approve([FromBody] ApprovePinjamRequest request)
        {
            var pinjam = await _context.Peminjamans
                .Include(p => p.DetailPeminjamans)
                .FirstOrDefaultAsync(p => p.IdPeminjaman == request.IdPeminjaman);

            if (pinjam == null)
                return NotFound(new { message = "Data tidak ditemukan." });

            if (pinjam.Status != "Menunggu")
                return BadRequest(new { message = "Hanya status 'Menunggu' yang bisa disetujui." });

            foreach (var detail in pinjam.DetailPeminjamans)
            {
                var buku = await _context.Bukus.FindAsync(detail.IdBuku);
                if (buku != null)
                {
                    if (buku.Stok < detail.Jumlah)
                    {
                        return BadRequest(new { message = $"Stok buku '{buku.Judul}' tidak mencukupi." });
                    }
                    buku.Stok -= detail.Jumlah;
                }
            }

            pinjam.Status = "Dipinjam";
            await _context.SaveChangesAsync();

            return Ok(new { message = "Peminjaman disetujui." });
        }

        [HttpPut("tolak")]
        public async Task<IActionResult> Tolak([FromBody] TolakPinjamRequest request)
        {
            var pinjam = await _context.Peminjamans.FindAsync(request.IdPeminjaman);

            if (pinjam == null)
                return NotFound(new { message = "Data tidak ditemukan." });

            if (pinjam.Status != "Menunggu")
                return BadRequest(new { message = "Hanya status 'Menunggu' yang bisa ditolak." });

            pinjam.Status = "Ditolak";

            await _context.SaveChangesAsync();
            return Ok(new { message = "Peminjaman telah ditolak." });
        }

        [HttpGet("user/{idUser}")]
        public async Task<IActionResult> GetByUser(int idUser)
        {
            var data = await (
                from p in _context.Peminjamans
                join d in _context.DetailPeminjamans on p.IdPeminjaman equals d.IdPeminjaman
                join b in _context.Bukus on d.IdBuku equals b.IdBuku
                where p.IdUser == idUser
                orderby p.IdPeminjaman descending
                select new RiwayatPinjamResponse
                {
                    IdPeminjaman = p.IdPeminjaman,
                    NamaBuku = b.Judul,
                    TanggalPinjam = p.TanggalPinjam ?? DateTime.Now,
                    BatasKembali = p.BatasKembali ?? DateTime.Now,
                    Status = p.Status
                }
            ).ToListAsync();

            return Ok(data);
        }

        [HttpGet("menunggu")]
        public async Task<IActionResult> Menunggu()
        {
            return Ok(await _context.Peminjamans.Where(x => x.Status == "Menunggu").ToListAsync());
        }

        [HttpGet("aktif")]
        public async Task<IActionResult> Aktif()
        {
            return Ok(await _context.Peminjamans.Where(x => x.Status == "Dipinjam").ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Peminjamans
                .Include(p => p.User)
                .Include(p => p.DetailPeminjamans)
                    .ThenInclude(d => d.Buku)
                .OrderByDescending(p => p.IdPeminjaman)
                .Select(p => new
                {
                    p.IdPeminjaman,
                    p.TanggalPinjam,
                    p.BatasKembali,
                    p.Status,
                    NamaUser = p.User.Nama,

                    Buku = p.DetailPeminjamans.Select(d => new
                    {
                        d.IdBuku,
                        Judul = d.Buku.Judul,
                        Penulis = d.Buku.Penulis,
                        Jumlah = d.Jumlah
                    }).ToList()
                })
                .ToListAsync();

            return Ok(data);
        }
    }
}