using School.Core.Helper;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Helpers;
using School.Data.Models;
using School.Data.Responses;
using School.DB.Context;
using School.JWT;
using School.Repository;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Claim = System.Security.Claims.Claim;

namespace School.Tenant.Service
{
    public class AuthService : IAuthService
    {
        #region 'Initialization'
        private readonly IRepository<User, TenantContext> _userRepository;
        private readonly IRepository<Role, TenantContext> _roleRepository;
        private readonly IRepository<Token, TenantContext> _tokenRepository;
        private readonly IUserService _userService;
        private readonly ICallerService _callerService;
        #endregion

        #region 'Constructor'
        public AuthService(
            IRepository<User, TenantContext> userRepository,
            IRepository<Role, TenantContext> roleRepository,
            IRepository<Token, TenantContext> tokenRepository,
            IUserService userService,
            ICallerService callerService
            )
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _tokenRepository = tokenRepository;
            _userService = userService;
            _callerService = callerService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Generate Access Token
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        public async Task<Response<AuthResult>> GenerateAccessToken(LoginRequest login)
        {
            User user = await _userService.GetUserByUserName(login.UserName);
            if (user == null)
            {
                return new Response<AuthResult>(Status.Failed, HttpStatusCode.Unauthorized, Message.NoUserFound);
            }

            if (Utility.GetHash(login!.Password) != user!.Password!)
            {
                return new Response<AuthResult>(Status.Failed, HttpStatusCode.Unauthorized, Message.InvalidLogin);
            }

            UserDetail userDetail = await _userService.GetUserDetailByUserUid(user.Uid);
            Token token = (await _tokenRepository.Where(t => !t.IsDeleted && t.UserId == user.Uid)).FirstOrDefault()!;

            if (token != null && token.AccessExpire > Utility.GetCurrentDateTime())
            {
                return new Response<AuthResult>(Status.Succeeded,
                                                  HttpStatusCode.OK,
                                                  Message.LoggedInSuccess,
                                                  await RenewAccessToken(user, userDetail, token));
            }

            return new Response<AuthResult>(Status.Succeeded,
                                                    HttpStatusCode.OK,
                                                    Message.LoggedInSuccess,
                                                    await CreateToken(user!, userDetail, token!));
        }

        /// <summary>
        /// Generate Access Token by Refresh Token
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        public async Task<Response<AuthResult>> GenerateAccessTokenByRefreshToken(RefreshTokenRequest refreshToken)
        {
            User user = await _userService.GetAsync(_callerService.UserUid);
            if (user == null)
            {
                return new Response<AuthResult>(Status.Failed, HttpStatusCode.Unauthorized, Message.NoUserFound);
            }

            
            Token token = (await _tokenRepository.Where(t => !t.IsDeleted && t.UserId == user.Uid)).FirstOrDefault()!;
            if (token == null)
            {
                return new Response<AuthResult>(Status.Failed, HttpStatusCode.Unauthorized, Message.InvalidToken);
            }

            if (token != null && !token.RefressToken!.Equals(refreshToken.RefreshToken))
            {
                return new Response<AuthResult>(Status.Succeeded,
                                                  HttpStatusCode.OK,
                                                  Message.InvalidRefreshToken, null!);
            }

            if (token!.AccessExpire > Utility.GetCurrentDateTime() && token.RefressExpire > Utility.GetCurrentDateTime())
            {
                UserDetail userDetail = await _userService.GetUserDetailByUserUid(user.Uid);
                return new Response<AuthResult>(Status.Succeeded,
                                                  HttpStatusCode.OK,
                                                  Message.LoggedInSuccess,
                                                  await RenewAccessToken(user, userDetail, token));
            }

            return new Response<AuthResult>(Status.Failed,
                                                  HttpStatusCode.BadRequest,
                                                  Message.RefreshTokenExpired, null!);
        }

        /// <summary>
        /// Generate temporary password for the user
        /// </summary>
        /// <param name="temporaryPassword"></param>
        /// <returns></returns>
        public async Task<Response<string>> GenerateTemporaryPassword(TemporaryPasswordRequest temporaryPassword)
        {
            User user = (await _userService.Where(x => x.Uid.Equals(temporaryPassword.UserId) && x.TenantId.Equals(temporaryPassword.TenantId))).FirstOrDefault()!;
            if (user == null)
            {
                return new Response<string>(Status.Succeeded, HttpStatusCode.OK, Message.NoUserFound);
            }

            string password = await _userService.GenerateTemporaryPassword(user);

            // Check if token exist for the user then remove it
            Token token = (await _tokenRepository.Where(t => !t.IsDeleted && t.UserId == user.Uid)).FirstOrDefault()!;
            if (token != null)
            {
                await _tokenRepository.DeleteAsync(token);
            }

            return new Response<string>(Status.Succeeded,
                                                 HttpStatusCode.OK,
                                                 Message.AccountPasswordReset, password);
        }

        /// <summary>
        /// Generate new password from temporary password
        /// </summary>
        /// <param name="resetPassword"></param>
        /// <returns></returns>
        public async Task<Response<AuthResult>> ResetPassword(ResetPasswordRequest resetPassword)
        {
            User user = await _userService.GetAsync(_callerService.UserUid);
            if (user == null)
            {
                return new Response<AuthResult>(Status.Failed, HttpStatusCode.Unauthorized, Message.NoUserFound);
            }

            Token token = (await _tokenRepository.Where(t => !t.IsDeleted && t.UserId == user.Uid)).FirstOrDefault()!;
            if (token == null)
            {
                return new Response<AuthResult>(Status.Failed, HttpStatusCode.Unauthorized, Message.InvalidToken);
            }

            await _userService.ResetPassword(user, resetPassword.Password);
            await _tokenRepository.DeleteAsync(token);

            return new Response<AuthResult>(Status.Succeeded,
                                                 HttpStatusCode.OK,
                                                 Message.AccountPasswordReset, null!);
        }

        /// <summary>
        /// Logout user
        /// </summary>
        /// <returns></returns>
        public async Task<Response<AuthResult>> Logout()
        {
            User user = await _userService.GetAsync(_callerService.UserUid);
            if (user == null)
            {
                return new Response<AuthResult>(Status.Failed, HttpStatusCode.Unauthorized, Message.NoUserFound);
            }

            Token token = (await _tokenRepository.Where(t => !t.IsDeleted && t.UserId == user.Uid)).FirstOrDefault()!;
            if (token != null)
            {
                await _tokenRepository.DeleteAsync(token);
            }

            return new Response<AuthResult>(Status.Succeeded,
                                                 HttpStatusCode.OK,
                                                 Message.LoggedOutSuccess, null!);
        }

        /// <summary>
        /// Get logged in user role
        /// </summary>
        /// <returns></returns>
        public async Task<Response<string>> GetLoggedInUserRole()
        {
            User user = await _userService.GetAsync(_callerService.UserUid);
            if (user == null)
            {
                return new Response<string>(Status.Failed, HttpStatusCode.Unauthorized, Message.NoUserFound);
            }

            Token token = (await _tokenRepository.Where(t => !t.IsDeleted && t.UserId == user.Uid)).FirstOrDefault()!;
            if (token != null)
            {
                return new Response<string>(Status.Succeeded, HttpStatusCode.OK, string.Empty, _callerService.Role);
            }

            return new Response<string>(Status.Failed, HttpStatusCode.BadRequest, Message.NotFound);
        }
        #endregion

        #region 'Private functions'

        /// <summary>
        /// This function is used to validate token and update new token
        /// </summary>
        /// <param name="user"></param>
        /// <param name="userDetail"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task<AuthResult> RenewAccessToken(User user, UserDetail userDetail, Token token)
        {
            token.RefressExpire = Utility.GetCurrentDateTime().AddMinutes(JwtTokenConfig.RefreshTokenExpiration);
            token.AccessExpire = Utility.GetCurrentDateTime().AddMinutes(JwtTokenConfig.AccessTokenExpiration);
            token.AccessToken = new JwtSecurityTokenHandler().WriteToken(ConstructToken(Claims(user), token.AccessExpire));
            token.RefressToken = GenerateRefereshToken();
            token.UserId = user.Uid;
            token.UpdatedBy = user.Uid;
            token.UpdatedOn = Utility.GetCurrentDateTime();
            await _tokenRepository.UpdateAsync(token, token.Uid);

            return new AuthResult()
            {
                AccessToken = token.AccessToken,
                RefreshToken = token.RefressToken,
                Name = userDetail?.FirstName,
                IsForceResetPassword = user.IsForceResetPassword
            };
        }

        /// <summary>
        /// This function is used to create token
        /// </summary>
        /// <param name="user"></param>
        /// <param name="userDetail"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private async Task<AuthResult> CreateToken(User user, UserDetail userDetail, Token token)
        {
            if (token != null)
            {
                await _tokenRepository.DeleteAsync(token);
            }

            DateTime refreshExpire = Utility.GetCurrentDateTime().AddMinutes(JwtTokenConfig.RefreshTokenExpiration);
            DateTime accessExpire = Utility.GetCurrentDateTime().AddMinutes(JwtTokenConfig.AccessTokenExpiration);

            AuthResult result = new AuthResult()
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(
                    ConstructToken(Claims(user), accessExpire)),
                RefreshToken = GenerateRefereshToken(),
                Name = userDetail?.FirstName,
                IsForceResetPassword = user.IsForceResetPassword
            };

            await _tokenRepository.AddAsync(new Token()
            {
                AccessExpire = accessExpire,
                RefressExpire = refreshExpire,
                AccessToken = result.AccessToken,
                RefressToken = result.RefreshToken,
                CreatedBy = user.Uid,
                UserId = user.Uid,
                TenantId = user.TenantId
            });

            return result;
        }

        /// <summary>
        /// This function use to construct token.
        /// </summary>
        /// <param name="claims"></param>
        /// <param name="tokenExpiration"></param>
        /// <returns></returns>
        private JwtSecurityToken ConstructToken(Claim[] claims, DateTime tokenExpiration) => new(
                JwtTokenConfig.Issuer,
                JwtTokenConfig.Audience,
                claims,
                expires: tokenExpiration,
                signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(
                    new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.ASCII.GetBytes(JwtTokenConfig.Secret!)), 
                    Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature));

        /// <summary>
        /// Construct claims
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private Claim[] Claims(User user)
        {
            return
            [
                new(nameof(JWT.Claim.UserId), user.Uid.ToString()),
                new(nameof(JWT.Claim.Role), Security.Encrypt(user.Role)),
                new(nameof(JWT.Claim.TenantId), user.TenantId.ToString()),
                new(nameof(JWT.Claim.InfoId), user.InfoId.ToString()),
                new(nameof(JWT.Claim.InfoCode), user.InfoCode!.ToString()),
            ];
        }

        /// <summary>
        /// This function use to generate refresh token.
        /// </summary>
        /// <returns></returns>
        private string GenerateRefereshToken()
        {
            var rendomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(rendomNumber);
            return Convert.ToBase64String(rendomNumber);
        }
        #endregion
    }
}