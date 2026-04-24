using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;
using PustakaGo.Models;

namespace PustakaGo.Pages.Admin
{
    public class KelolaBukuModel : PageModel
    {
        private readonly AppDbContext _context;

        public KelolaBukuModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Buku> Bukus { get; set; } = new();

        [BindProperty]
        public Buku Input { get; set; }

        [BindProperty]
        public int DeleteId { get; set; }

        public async Task OnGetAsync()
        {
            Bukus = await _context.Bukus
                .Include(x => x.Kategori)
                .OrderByDescending(x => x.IdBuku)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            Input.CreatedAt = DateTime.Now;

            _context.Bukus.Add(Input);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            var buku = await _context.Bukus.FindAsync(Input.IdBuku);

            if (buku == null) return RedirectToPage();

            buku.Judul = Input.Judul;
            buku.Penulis = Input.Penulis;
            buku.Penerbit = Input.Penerbit;
            buku.TahunTerbit = Input.TahunTerbit;
            buku.Stok = Input.Stok;
            buku.IdKategori = Input.IdKategori;
            buku.KodeBuku = Input.KodeBuku;

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync()
        {
            var buku = await _context.Bukus.FindAsync(DeleteId);

            if (buku != null)
            {
                _context.Bukus.Remove(buku);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}