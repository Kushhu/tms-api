using System.Text.Json.Serialization;

namespace School.JWT
{
    public static class JwtTokenConfig
    {
        [JsonPropertyName("secret")]
        public static string? Secret { get; set; }

        [JsonPropertyName("issuer")]
        public static string? Issuer { get; set; }

        [JsonPropertyName("audience")]
        public static string? Audience { get; set; }

        [JsonPropertyName("accessTokenExpiration")]
        public static int AccessTokenExpiration { get; set; }

        [JsonPropertyName("refreshTokenExpiration")]
        public static int RefreshTokenExpiration { get; set; }

        [JsonPropertyName("authappurl")]
        public static string? AuthAppUrl { get; set; }
    }
}
