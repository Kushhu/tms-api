// <copyright file="AuthController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>1-05-2024</date>
// <summary>Exception Handler Middleware</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.API.Attributes;
using School.API.Filters;
using School.Data.Enums;
using School.Data.Models;
using School.Data.Responses;
using School.JWT;
using School.Tenant.Service;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Auth controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        #region 'Initialization'
        /// <summary>
        /// Auth service instance for tenant
        /// </summary>
        protected readonly IAuthService _authService;

        private readonly ICallerService _callerService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the auth controller
        /// </summary>
        /// <param name="authService"></param>
        /// <param name="callerService"></param>
        public AuthController(IAuthService authService, ICallerService callerService)
        {
            _authService = authService;
            _callerService = callerService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Validate authentication
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("check")]
        public string HealthCheck()
        {
            return "Api is running";
        }

        /// <summary>
        /// Validate authentication
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("validate")]
        public Guid Validate()
        {
            return _callerService.UserUid;
        }

        /// <summary>
        /// Logout user
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("logout")]
        public async Task<Response<AuthResult>> Logout() => await _authService.Logout();

        /// <summary>
        /// Logout user
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("role")]
        public async Task<Response<string>> GetLoggedInUserRole() => await _authService.GetLoggedInUserRole();
        #endregion

        #region 'Post'
        /// <summary>
        /// Generate Access Token
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("token")]
        [ValidateModelState]
        public async Task<Response<AuthResult>> GenerateAccessToken([FromBody] LoginRequest login) => await _authService.GenerateAccessToken(login);

        /// <summary>
        /// Generate Access Token by Refresh Token
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("token/refresh")]
        [ValidateModelState]
        public async Task<Response<AuthResult>> GenerateAccessTokenByRefreshToken([FromBody] RefreshTokenRequest refreshToken) => await _authService.GenerateAccessTokenByRefreshToken(refreshToken);

        /// <summary>
        /// Reset password of the user
        /// </summary>
        /// <param name="resetPassword"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("password/reset")]
        [ValidateModelState]
        public async Task<Response<AuthResult>> ResetPassword([FromBody] ResetPasswordRequest resetPassword) => await _authService.ResetPassword(resetPassword);

        /// <summary>
        /// Generate temporary password for the user
        /// </summary>
        /// <param name="temporaryPassword"></param>
        /// <returns></returns>
        [Authorize]
        [AuthorizeRoles([nameof(Roles.Kwiq), nameof(Roles.Admin)])]
        [HttpPost("password/generate")]
        [ValidateModelState]
        public async Task<Response<string>> GenerateTemporaryPassword([FromBody] TemporaryPasswordRequest temporaryPassword) => await _authService.GenerateTemporaryPassword(temporaryPassword);
        #endregion
    }
}
