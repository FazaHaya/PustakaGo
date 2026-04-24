using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace PustakaGo.Pages.Admin
{
    public class KelolaPeminjamanModel : PageModel
    {
        private readonly HttpClient _http;

        public KelolaPeminjamanModel()
        {
            _http = new HttpClient();
            _http.BaseAddress = new Uri("https://localhost:7111/");
        }

        public List<PeminjamanVM> DataPeminjaman { get; set; } = new();

        public async Task OnGetAsync()
        {
            var result = await _http.GetStringAsync("api/Peminjaman");

            DataPeminjaman = JsonSerializer.Deserialize<List<PeminjamanVM>>(result,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })!;
        }

        public async Task<IActionResult> OnPostApproveAsync(int id)
        {
            var request = new HttpRequestMessage(HttpMethod.Put,
                "https://localhost:7111/api/Peminjaman/approve");

            request.Content = new StringContent(
                $"{{\"idPeminjaman\":{id}}}",
                Encoding.UTF8,
                "application/json");

            var response = await _http.SendAsync(request);

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostTolakAsync(int id)
        {
            var request = new HttpRequestMessage(HttpMethod.Put,
                "https://localhost:7111/api/Peminjaman/tolak");

            request.Content = new StringContent(
                $"{{\"idPeminjaman\":{id},\"catatan\":\"-\"}}",
                Encoding.UTF8,
                "application/json");

            var response = await _http.SendAsync(request);

            return RedirectToPage();
        }

        public class PeminjamanVM
        {
            public int IdPeminjaman { get; set; }
            public string NamaUser { get; set; }
            public DateTime TanggalPinjam { get; set; }
            public DateTime BatasKembali { get; set; }
            public string Status { get; set; }
        }
    }
}