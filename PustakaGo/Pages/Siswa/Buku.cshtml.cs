using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;
using PustakaGo.Models;
using System.Security.Claims;

namespace PustakaGo.Pages.Siswa
{
    public class BukuModel : PageModel
    {
        private readonly AppDbContext _context;

        public BukuModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Buku> DaftarBuku { get; set; } = new();

        public string SearchTerm { get; set; } = "";

        public int LoginUserId { get; set; }

        public async Task OnGetAsync(string? SearchTerm)
        {
            LoginUserId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"
            );

            this.SearchTerm = SearchTerm ?? "";

            var query = _context.Bukus.AsQueryable();

            if (!string.IsNullOrEmpty(this.SearchTerm))
            {
                query = query.Where(x =>
                    x.Judul.Contains(this.SearchTerm) ||
                    x.Penulis.Contains(this.SearchTerm));
            }

            DaftarBuku = await query
                .OrderByDescending(x => x.IdBuku)
                .ToListAsync();
        }
    }
}