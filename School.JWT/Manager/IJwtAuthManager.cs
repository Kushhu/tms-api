using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace School.JWT
{
    public interface IJwtAuthManager
    {
        Task RemoveExpiredRefreshTokens();
        Task RemoveRefreshTokenByUser(Guid UserId);
        Task<JwtAuthResult> GenerateTokens(TokenRequest tokenRequest);
        Task<JwtAuthResult> Refresh(string refreshToken, string accessToken);
        (ClaimsPrincipal, JwtSecurityToken) DecodeJwtToken(string token);

    }
}
