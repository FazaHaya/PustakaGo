using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;

namespace PustakaGo.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly AppDbContext _context;

        public DashboardModel(AppDbContext context)
        {
            _context = context;
        }

        public int TotalBuku { get; set; }
        public int TotalMember { get; set; }
        public int SedangDipinjam { get; set; }
        public int DendaBelumLunas { get; set; }

        public List<PinjamBaruVM> PeminjamanTerbaru { get; set; } = new();
        public List<TopBukuVM> TopBuku { get; set; } = new();

        public class PinjamBaruVM
        {
            public string Nama { get; set; } = "";
            public string Judul { get; set; } = "";
            public string Status { get; set; } = "";
        }

        public class TopBukuVM
        {
            public string Judul { get; set; } = "";
            public int Total { get; set; }
            public int Persen { get; set; }
        }

        public async Task OnGetAsync()
        {
            TotalBuku = await _context.Bukus.CountAsync();

            TotalMember = await _context.Users
                .CountAsync(x => x.Role == "Member");

            SedangDipinjam = await _context.Peminjamans
                .CountAsync(x => x.Status == "Dipinjam");

            DendaBelumLunas = await _context.Dendas
                .CountAsync(x => x.StatusBayar == "Belum Lunas");

            PeminjamanTerbaru = await _context.Peminjamans
                .Include(x => x.User)
                .Include(x => x.DetailPeminjamans)
                    .ThenInclude(d => d.Buku)
                .OrderByDescending(x => x.IdPeminjaman)
                .Take(5)
                .Select(x => new PinjamBaruVM
                {
                    Nama = x.User.Nama,
                    Judul = x.DetailPeminjamans
                        .FirstOrDefault().Buku.Judul,
                    Status = x.Status
                })
                .ToListAsync();

            var dataTop = await _context.DetailPeminjamans
                .Include(x => x.Buku)
                .GroupBy(x => x.Buku.Judul)
                .Select(g => new
                {
                    Judul = g.Key,
                    Total = g.Sum(x => x.Jumlah)
                })
                .OrderByDescending(x => x.Total)
                .Take(5)
                .ToListAsync();

            int max = dataTop.Any() ? dataTop.Max(x => x.Total) : 1;

            TopBuku = dataTop.Select(x => new TopBukuVM
            {
                Judul = x.Judul,
                Total = x.Total,
                Persen = (x.Total * 100) / max
            }).ToList();
        }
    }
}