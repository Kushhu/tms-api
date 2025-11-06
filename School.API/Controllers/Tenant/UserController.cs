// <copyright file="UserController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-10-2024</date>
// <summary>City controller</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.API.Attributes;
using School.API.Filters;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// City controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class UserController : BaseTenantVmController<User, User, UserFilter, Result<User>>
    {
        #region 'Initialization'
        /// <summary>
        /// City Tenant Service Instance 
        /// </summary>
        protected readonly IUserService _userService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the city controller 
        /// </summary>
        /// <param name="userService"></param>
        /// <param name="callerService"></param>
        public UserController(IUserService userService, ICallerService callerService)
            : base(userService, callerService)
        {
            _userService = userService;
        }
        #endregion

        #region 'Function'
        /// <summary>
        /// Get User with image
        /// </summary>
        [HttpGet("detail")]
        public async Task<Response> GetCountries()
        {
            return await _userService.GetUserDetail();
        }

        /// <summary>
        /// Get users by type
        /// </summary>
        [Authorize]
        [AuthorizeRoles([nameof(Roles.Kwiq), nameof(Roles.Admin)])]
        [HttpPost("get-by-type")]
        [ValidateModelState]
        public async Task<Response<Result<User>>> GetUserByType([FromBody] UserFilter filter)
        {
            return await _userService.GetUserByType(filter);
        }

        /// <summary>
        /// Get users by type
        /// </summary>
        [Authorize]
        [AuthorizeRoles([nameof(Roles.Kwiq)])]
        [HttpPut("{uid}/restricted")]
        [ValidateModelState]
        public async Task<Response<Result<User>>> UpdateByKwAsync([FromBody] User model, Guid uid)
        {
            return Succeeded(await _userService.UpdateByKwAsync(model, uid), Message.UpdateSuccess);
        }
        #endregion
    }
}
