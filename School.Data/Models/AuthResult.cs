namespace School.Data.Models
{
    public class AuthResult
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public string? Name { get; set; }
        public bool IsForceResetPassword { get; set; }
    }
}
