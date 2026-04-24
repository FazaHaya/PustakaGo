using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;
using PustakaGo.DTO;
using PustakaGo.Models;

namespace PustakaGo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PengembalianController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PengembalianController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("kembalikan")]
        public async Task<IActionResult> Kembalikan(
            [FromBody] KembalikanRequest request)
        {
            var pinjam = await _context.Peminjamans
                .FirstOrDefaultAsync(x =>
                    x.IdPeminjaman == request.IdPeminjaman);

            if (pinjam == null)
                return NotFound(new
                {
                    message = "Data peminjaman tidak ditemukan."
                });

            if (pinjam.Status != "Dipinjam")
                return BadRequest(new
                {
                    message = "Status buku bukan sedang dipinjam."
                });

            pinjam.Status = "Menunggu Verifikasi";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Pengajuan pengembalian berhasil."
            });
        }

        [HttpPost("verifikasi")]
        public async Task<IActionResult> Verifikasi(
            [FromBody] VerifikasiKembaliRequest request)
        {
            var pinjam = await _context.Peminjamans
                .FirstOrDefaultAsync(x =>
                    x.IdPeminjaman == request.IdPeminjaman);

            if (pinjam == null)
                return NotFound(new
                {
                    message = "Data peminjaman tidak ditemukan."
                });

            var detail = await _context.DetailPeminjamans
                .FirstOrDefaultAsync(x =>
                    x.IdPeminjaman == request.IdPeminjaman);

            if (detail == null)
                return BadRequest(new
                {
                    message = "Detail peminjaman tidak ditemukan."
                });

            var buku = await _context.Bukus
                .FindAsync(detail.IdBuku);

            if (buku != null)
            {
                buku.Stok += detail.Jumlah;
            }

            decimal totalDenda = 0;

            // telat
            if (pinjam.BatasKembali.HasValue &&
                DateTime.Now.Date >
                pinjam.BatasKembali.Value.Date)
            {
                int hariTelat =
                    (DateTime.Now.Date -
                     pinjam.BatasKembali.Value.Date).Days;

                totalDenda += hariTelat * 5000;
            }

            // rusak
            if (request.Rusak)
            {
                totalDenda += request.DendaRusak;
            }

            var pengembalian = new Pengembalian
            {
                IdPeminjaman = request.IdPeminjaman,
                TanggalDikembalikan = DateTime.Now,
                Denda = totalDenda
            };

            _context.Pengembalians.Add(pengembalian);
            await _context.SaveChangesAsync();

            if (totalDenda > 0)
            {
                var denda = new Denda
                {
                    IdPengembalian =
                        pengembalian.IdPengembalian,
                    JenisDenda =
                        request.Rusak
                        ? "Terlambat + Kerusakan"
                        : "Terlambat",
                    Nominal = totalDenda,
                    StatusBayar = "Belum Lunas",
                    CreatedAt = DateTime.Now
                };

                _context.Dendas.Add(denda);
            }

            pinjam.Status = "Selesai";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Pengembalian berhasil diverifikasi.",
                denda = totalDenda
            });
        }

        [HttpGet("menunggu")]
        public async Task<IActionResult> Menunggu()
        {
            var data = await _context.Peminjamans
                .Where(x =>
                    x.Status == "Menunggu Verifikasi")
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Pengembalians
                .OrderByDescending(x =>
                    x.IdPengembalian)
                .ToListAsync();

            return Ok(data);
        }
    }
}