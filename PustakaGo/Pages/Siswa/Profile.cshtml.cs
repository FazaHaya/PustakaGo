//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using System.Security.Claims;

//namespace PustakaGo.Pages.Siswa
//{
//    public class ProfileModel : PageModel
//    {
//        public int CurrentUserId { get; set; }

//        public void OnGet()
//        {
//            var userIdClaim = User.FindFirst("IdUser")?.Value;

//            if (int.TryParse(userIdClaim, out int id))
//            {
//                CurrentUserId = id;
//            }
//            else
//            {
//                CurrentUserId = 0;
//            }
//        }
//    }
//}