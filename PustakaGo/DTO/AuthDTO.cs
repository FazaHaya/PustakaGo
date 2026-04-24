namespace PustakaGo.DTO
{
    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class RegisterRequest
    {
        public string Nama { get; set; } = "";
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string ConfirmPassword { get; set; } = "";
    }

    public class ChangePasswordRequest
    {
        public string PasswordLama { get; set; } = "";
        public string PasswordBaru { get; set; } = "";
    }

    public class UpdateProfileRequest
    {
        public string Nama { get; set; } = "";
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
    }
}