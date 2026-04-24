using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;
using PustakaGo.Models;
using System.Security.Claims;

namespace PustakaGo.Pages.Siswa
{
    public class DashboardModel : PageModel
    {
        private readonly AppDbContext _context;

        public DashboardModel(AppDbContext context)
        {
            _context = context;
        }

        public string NamaUser { get; set; } = "";
        public int CountDipinjam { get; set; }
        public int CountMenunggu { get; set; }
        public decimal TotalDenda { get; set; }
        public List<PeminjamanItemViewModel> DaftarPinjaman { get; set; } = new();
        public List<BukuViewModel> BukuPopuler { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            NamaUser = User.FindFirstValue("Nama") ?? "Siswa";

            if (int.TryParse(userIdStr, out int userId))
            {
                CountDipinjam = await _context.Peminjamans
                    .CountAsync(p => p.IdUser == userId && p.Status == "Dipinjam");

                CountMenunggu = await _context.Peminjamans
                    .CountAsync(p => p.IdUser == userId && p.Status == "Menunggu");

                TotalDenda = await _context.Peminjamans
                    .Where(p => p.IdUser == userId && p.Pengembalian != null)
                    .SumAsync(p => p.Pengembalian.Denda);

                DaftarPinjaman = await _context.Peminjamans
                    .Where(p => p.IdUser == userId)
                    .Include(p => p.DetailPeminjamans)
                        .ThenInclude(d => d.Buku)
                    .OrderByDescending(p => p.TanggalPinjam)
                    .Take(5)
                    .Select(p => new PeminjamanItemViewModel
                    {
                        Judul = p.DetailPeminjamans.FirstOrDefault().Buku.Judul ?? "Tanpa Judul",
                        Penulis = p.DetailPeminjamans.FirstOrDefault().Buku.Penulis ?? "-",
                        TglPinjam = p.TanggalPinjam ?? DateTime.Now,
                        Deadline = p.BatasKembali ?? DateTime.Now,
                        Status = p.Status ?? "Proses"
                    }).ToListAsync();
            }

            BukuPopuler = await _context.Bukus
                .OrderByDescending(b => b.IdBuku)
                .Take(3)
                .Select(b => new BukuViewModel
                {
                    IdBuku = b.IdBuku,
                    Judul = b.Judul,
                    Penulis = b.Penulis,
                    CoverImg = b.Cover
                }).ToListAsync();
        }

        public class PeminjamanItemViewModel
        {
            public string Judul { get; set; } = "";
            public string Penulis { get; set; } = "";
            public DateTime TglPinjam { get; set; }
            public DateTime Deadline { get; set; }
            public string Status { get; set; } = "";
        }

        public class BukuViewModel
        {
            public int IdBuku { get; set; }
            public string Judul { get; set; } = "";
            public string Penulis { get; set; } = "";
            public string? CoverImg { get; set; }
        }
    }
}