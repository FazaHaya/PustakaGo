using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;

namespace PustakaGo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> Summary()
        {
            var totalBuku = await _context.Bukus.CountAsync();
            var totalKategori = await _context.Kategoris.CountAsync();
            var totalMember = await _context.Users
                .CountAsync(x => x.Role == "Member");

            var totalPeminjaman = await _context.Peminjamans.CountAsync();

            var sedangDipinjam = await _context.Peminjamans
                .CountAsync(x => x.Status == "Dipinjam");

            var menunggu = await _context.Peminjamans
                .CountAsync(x => x.Status == "Menunggu");

            var totalPengembalian = await _context.Pengembalians
                .CountAsync();

            var dendaBelumLunas = await _context.Dendas
                .CountAsync(x => x.StatusBayar == "Belum Lunas");

            var totalPendapatan = await _context.Dendas
                .Where(x => x.StatusBayar == "Lunas")
                .SumAsync(x => (decimal?)x.Nominal) ?? 0;

            return Ok(new
            {
                totalBuku,
                totalKategori,
                totalMember,
                totalPeminjaman,
                sedangDipinjam,
                menunggu,
                totalPengembalian,
                dendaBelumLunas,
                totalPendapatan
            });
        }

        [HttpGet("chart-peminjaman")]
        public async Task<IActionResult> ChartPeminjaman()
        {
            var data = await _context.Peminjamans
                .GroupBy(x => new
                {
                    Tahun = x.CreatedAt.Value.Year,
                    Bulan = x.CreatedAt.Value.Month
                })
                .Select(g => new
                {
                    tahun = g.Key.Tahun,
                    bulan = g.Key.Bulan,
                    total = g.Count()
                })
                .OrderBy(x => x.tahun)
                .ThenBy(x => x.bulan)
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("top-buku")]
        public async Task<IActionResult> TopBuku()
        {
            var data = await _context.DetailPeminjamans
                .Include(x => x.Buku)
                .GroupBy(x => x.Buku.Judul)
                .Select(g => new
                {
                    judul = g.Key,
                    totalDipinjam = g.Sum(x => x.Jumlah)
                })
                .OrderByDescending(x => x.totalDipinjam)
                .Take(5)
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("member-aktif")]
        public async Task<IActionResult> MemberAktif()
        {
            var data = await _context.Peminjamans
                .Include(x => x.User)
                .GroupBy(x => x.User.Nama)
                .Select(g => new
                {
                    nama = g.Key,
                    totalPinjam = g.Count()
                })
                .OrderByDescending(x => x.totalPinjam)
                .Take(5)
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("top-denda")]
        public async Task<IActionResult> TopDenda()
        {
            var data = await _context.Dendas
                .OrderByDescending(x => x.Nominal)
                .Take(5)
                .Select(x => new
                {
                    x.IdDenda,
                    x.JenisDenda,
                    x.Nominal,
                    x.StatusBayar
                })
                .ToListAsync();

            return Ok(data);
        }
    }
}