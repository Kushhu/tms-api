using Microsoft.IdentityModel.Tokens;
using School.Data.Constants;
using School.Data.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace School.JWT
{
    public class JwtAuthManager : IJwtAuthManager
    {
        private readonly JwtTokenConfig _jwtTokenConfig;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly byte[] _secret;

        public JwtAuthManager(JwtTokenConfig jwtTokenConfig, IRefreshTokenService refreshTokenService)
        {
            _jwtTokenConfig = jwtTokenConfig;
            _refreshTokenService = refreshTokenService;
            _secret = Encoding.ASCII.GetBytes(jwtTokenConfig.Secret!);
        }

        public async Task RemoveExpiredRefreshTokens()
        {
            var expiredTokens = await _refreshTokenService.Where(x => x.ExpireOn < Data.Helpers.Utility.GetCurrentDateTime());
            foreach (var expiredToken in expiredTokens)
            {
                await _refreshTokenService.DeleteAsync(expiredToken, expiredToken.RefreshTokenId);
            }
        }

        public async Task RemoveRefreshTokenByUser(Guid UserId)
        {
            var refreshtokens = await _refreshTokenService.Where(x => x.UserId == UserId);
            foreach (var refreshtoken in refreshtokens)
            {
                await _refreshTokenService.DeleteAsync(refreshtoken, refreshtoken.RefreshTokenId);
            }
        }

        public async Task<JwtAuthResult> GenerateTokens(TokenRequest tokenRequest)
        {
            DateTime now = Data.Helpers.Utility.GetCurrentDateTime();
            string accessToken = new JwtSecurityTokenHandler().WriteToken(
                ConstructToken(tokenRequest.Claims!, now, tokenRequest.Aud!));

            JwtRefreshToken refreshToken = new JwtRefreshToken
            {
                UserId = tokenRequest.UserId,
                TokenString = GenerateRefreshTokenString(),
                ExpireAt = now.AddMinutes(_jwtTokenConfig.RefreshTokenExpiration)
            };

            await _refreshTokenService.AddAsync(new RefreshToken()
            {
                UserId = tokenRequest.UserId,
                TokenRefresh = refreshToken.TokenString,
                Token = accessToken
            });

            return new JwtAuthResult
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<JwtAuthResult> Refresh(string tokenRefresh, string accessToken)
        {
            DateTime now = Data.Helpers.Utility.GetCurrentDateTime();
            var (principal, jwtToken) = DecodeJwtToken(accessToken);
            if (jwtToken == null || !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256Signature))
            {
                throw new SecurityTokenException(Message.InvalidToken);
            }

            string userName = principal.Identity!.Name!;
            RefreshToken refreshToken = await _refreshTokenService.GetRefreshToken(tokenRefresh) ?? throw new ArgumentException(Message.InvalidRefreshToken);

            if (refreshToken.ExpireOn < now)
            {
                throw new SecurityTokenException(Message.InvalidRefreshToken);
            }

            return await GenerateTokens(new TokenRequest() { 
                UserName = userName,
                UserId = refreshToken.UserId,
                Aud = string.Empty,
                Claims = principal.Claims.ToArray()
            });
        }

        public (ClaimsPrincipal, JwtSecurityToken) DecodeJwtToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new SecurityTokenException(Message.InvalidToken);
            }

            var principal = new JwtSecurityTokenHandler()
                .ValidateToken(token,
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = _jwtTokenConfig.Issuer,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(_secret),
                        ValidAudience = _jwtTokenConfig.Audience,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromMinutes(1)
                    },
                    out var validatedToken);
            return (principal, validatedToken as JwtSecurityToken)!;
        }

        private static string GenerateRefreshTokenString()
        {
            var randomNumber = new byte[32];
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private JwtSecurityToken ConstructToken(System.Security.Claims.Claim[] claims, DateTime now, string aud)
        {
            return new JwtSecurityToken(
                _jwtTokenConfig.Issuer,
                aud,
                claims,
                expires: now.AddMinutes(_jwtTokenConfig.AccessTokenExpiration),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(_secret), SecurityAlgorithms.HmacSha256Signature));
        }
    }
}
