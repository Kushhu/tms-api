// <copyright file="UserDeviceTokensController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-01-2025</date>
// <summary>User token controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Implementation;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// User token controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class UserDeviceTokensController : BaseTenantVmController<UserDeviceTokens, UserDeviceTokens, Filter, Result<UserDeviceTokens>>
    {
        #region 'Initialization'
        /// <summary>
        /// User token Tenant Service Instance 
        /// </summary>
        protected readonly IUserDeviceTokensService _userDeviceTokensService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the user tokens controller 
        /// </summary>
        /// <param name="userDeviceTokensService"></param>
        /// <param name="callerService"></param>
        public UserDeviceTokensController(IUserDeviceTokensService userDeviceTokensService, ICallerService callerService)
            : base(userDeviceTokensService, callerService)
        {
            _userDeviceTokensService = userDeviceTokensService;
        }
        #endregion

        #region 'Function'
        /// <summary>
        /// Delete user device token 
        /// </summary>
        [HttpPut("update")]
        public async Task<Response<UserDeviceTokens>> DeleteUserDeviceToken([FromBody] string token)
        {
            return await _userDeviceTokensService.DeleteUserDeviceToken(token);
        }
        #endregion
    }
}
