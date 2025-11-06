using School.Data.Models;
using School.Data.Responses;

namespace School.Tenant.Service
{
    public interface IAuthService
    {
        /// <summary>
        /// Generate Access Token
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        Task<Response<AuthResult>> GenerateAccessToken(LoginRequest login);

        /// <summary>
        /// Generate Access Token by Refresh Token
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        Task<Response<AuthResult>> GenerateAccessTokenByRefreshToken(RefreshTokenRequest refreshToken);

        /// <summary>
        /// Generate new password from temporary password
        /// </summary>
        /// <param name="resetPassword"></param>
        /// <returns></returns>
        Task<Response<AuthResult>> ResetPassword(ResetPasswordRequest resetPassword);

        /// <summary>
        /// Generate temporary password for the user
        /// </summary>
        /// <param name="temporaryPassword"></param>
        /// <returns></returns>
        Task<Response<string>> GenerateTemporaryPassword(TemporaryPasswordRequest temporaryPassword);

        /// <summary>
        /// Logout user
        /// </summary>
        /// <returns></returns>
        Task<Response<AuthResult>> Logout();

        /// <summary>
        /// Get logged in user role
        /// </summary>
        /// <returns></returns>
        Task<Response<string>> GetLoggedInUserRole();
    }
}
