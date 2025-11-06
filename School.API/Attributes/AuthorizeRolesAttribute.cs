// <copyright file="ExceptionHandlerMiddleware.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>1-05-2024</date>
// <summary>Exception Handler Middleware</summary>

using School.Core.Helper;
using School.Data.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace School.API.Attributes
{
    /// <summary>
    /// Authorize role attribute
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeRolesAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        /// <summary>
        /// Constructor of the AuthorizeRolesAttribute
        /// </summary>
        /// <param name="roles"></param>
        public AuthorizeRolesAttribute(params string[] roles)
        {
            _roles = roles;
        }

        /// <summary>
        /// Implementation of the OnAuthorization method
        /// </summary>
        /// <param name="context"></param>
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            Claim roleClaim = user.FindFirst(JWT.Claim.Role)!;
            if(roleClaim == null)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var role = Convert.ToString(Security.Decrypt(user.FindFirst(JWT.Claim.Role)!.Value));

            if (!user.Identity!.IsAuthenticated || string.IsNullOrEmpty(role))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            // User with the given role access or user with Kwiq role
            if (_roles.Any(x => x.Contains(role)) || nameof(Roles.Kwiq).Equals(role))
            {
                return;
            }

            context.Result = new UnauthorizedResult();
        }
    }
}
