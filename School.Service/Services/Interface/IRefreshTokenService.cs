using School.Data.Entities;
using School.DB.Context;

namespace School.JWT
{
    public interface IRefreshTokenService : IJwtService<RefreshToken, TenantContext>
    {
        Task<RefreshToken> GetRefreshToken(string refreshToken);
    }
}
