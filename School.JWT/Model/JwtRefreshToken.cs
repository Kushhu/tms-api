using System.Text.Json.Serialization;

namespace School.JWT
{
    public class JwtRefreshToken
    {
        [JsonPropertyName("userId")]
        public Guid UserId { get; set; }

        [JsonPropertyName("tokenString")]
        public string? TokenString { get; set; }

        [JsonPropertyName("expireAt")]
        public DateTime ExpireAt { get; set; }
    }
}
