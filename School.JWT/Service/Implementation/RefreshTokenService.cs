using School.Data.Entities;
using School.DB.Context;
using School.Repository;

namespace School.JWT
{
    public class RefreshTokenService : JwtService<RefreshToken, TenantContext>, IRefreshTokenService
    {
        private readonly IRepository<RefreshToken, TenantContext> _refreshTokenRepository;

        public RefreshTokenService(IRepository<RefreshToken, TenantContext> refreshTokenRepository)
            : base(refreshTokenRepository)
        {
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<RefreshToken> GetRefreshToken(string tokenRefresh)
        {
            return (await _refreshTokenRepository.Where(x => x.TokenRefresh!.Equals(tokenRefresh))).FirstOrDefault()!;
        }
    }
}
