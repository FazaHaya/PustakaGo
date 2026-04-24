using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PustakaGo.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace PustakaGo.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;

        public LoginModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        public string ErrorMessage { get; set; } = "";

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Username == Username);

            if (user == null)
            {
                ErrorMessage = "Username tidak ditemukan.";
                return Page();
            }

            bool validPassword =
                BCrypt.Net.BCrypt.Verify(Password, user.Password);

            if (!validPassword)
            {
                ErrorMessage = "Password salah.";
                return Page();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.IdUser.ToString()),
                new Claim(ClaimTypes.Name, user.Username ?? ""),
                new Claim("Nama", user.Nama ?? ""),
                new Claim(ClaimTypes.Role, user.Role ?? "Member")
            };

            var identity = new ClaimsIdentity(
                claims,
                "CookieAuth"
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                "CookieAuth",
                principal
            );

            // Redirect berdasarkan role
            if (user.Role == "Admin")
                return RedirectToPage("/Admin/DashboardAdmin");

            return RedirectToPage("/Siswa/Dashboard");
        }
    }
}