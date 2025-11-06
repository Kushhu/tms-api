namespace School.JWT
{
    public class TokenRequest
    {
        public string? UserName { get; set; }
        public Guid UserId { get; set; }
        public string? Aud { get; set; }
        public System.Security.Claims.Claim[]? Claims { get; set; }
    }
}
