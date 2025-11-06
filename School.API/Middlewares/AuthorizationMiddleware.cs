// <copyright file="AuthorizationMiddleware.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>1-05-2024</date>
// <summary>Exception Handler Middleware</summary>

using Newtonsoft.Json;
using School.Data.Entities;
using School.Data.Enums;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service;
using School.Core.Exceptions;

namespace School.API.Extentions.Middlewares
{
    /// <summary>
    /// This class contains the exception handler delegate.
    /// Exception handler catch all the unhandled exception throught the application.
    /// </summary>
    public class AuthorizationMiddleware
    {
        private const string JsonContentType = "application/json";
        private readonly RequestDelegate _requestDelegate;
        private readonly JsonSerializerSettings _serializerSettings;

        #region 'Initialization'
        private readonly IRepository<Token, TenantContext> _tokenRepository;
        private readonly IUserService _userService;
        private readonly ICallerService _callerService;
        #endregion

        /// <summary>
        /// Constructor of the AuthorizationMiddleware
        /// </summary>
        /// <param name="requestDelegate"></param>
        /// <param name="tokenRepository"></param>
        /// <param name="userService"></param>
        /// <param name="callerService"></param>
        public AuthorizationMiddleware(RequestDelegate requestDelegate, 
            IRepository<Token, TenantContext> tokenRepository,
            IUserService userService,
            ICallerService callerService)
        {
            _requestDelegate = requestDelegate;
            _tokenRepository = tokenRepository;
            _userService = userService;
            _callerService = callerService;
            _serializerSettings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented
            };
        }

        /// <summary>
        /// Request Delegate
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task Invoke(HttpContext context)
        {
            if (context.User.Identity != null && context.User.Identity.IsAuthenticated)
            {
                Guid userId = Guid.Parse(context.User.FindFirst(JWT.Claim.UserId)!.Value);

                if (Guid.Empty.Equals(userId))
                {
                    throw new UnauthorizedAccessException("User does not found");
                }

                User user = (await _userService.Where(x => !x.IsDeleted && x.Uid.Equals(userId))).FirstOrDefault()! ?? throw new UnauthorizedAccessException("User does not exist");
                CheckUserAccountStatus(context, user);
            }

            await _requestDelegate(context);
        }

        /// <summary>
        /// Check if user account has been blocked or set for reset password
        /// </summary>
        /// <param name="context"></param>
        /// <param name="user"></param>
        /// <exception cref="ForbiddenRequestException"></exception>
        private static void CheckUserAccountStatus(HttpContext context, User user)
        {
            List<string> excludedPath = ["/api/auth/password/reset", "/api/auth/role", "/api/auth/validate", "/api/auth/logout"];

            if (excludedPath.Contains(context.Request.Path))
            {
                return;
            }

            if (user.IsForceResetPassword)
            {
                throw new ForbiddenRequestException("Your account has been blocked. Kindly contact Administrator and reset password.");
            }
        }
    }
}
