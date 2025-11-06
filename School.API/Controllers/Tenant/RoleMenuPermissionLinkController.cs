// <copyright file="CityController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>14-10-2024</date>
// <summary>Role menu permission link controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Role permission link controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class RoleMenuPermissionLinkController : BaseTenantVmController<RoleMenuPermissionLink, RoleMenuPermissionsVm, Filter, Result<RoleMenuPermissionLinkResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Role Permission Link Tenant Service Instance 
        /// </summary>
        protected readonly IRoleMenuPermissionLinkService _roleMenuPermissionLinkService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the role permission link controller 
        /// </summary>
        /// <param name="roleMenuPermissionLinkService"></param>
        /// <param name="callerService"></param>
        public RoleMenuPermissionLinkController(IRoleMenuPermissionLinkService roleMenuPermissionLinkService, ICallerService callerService)
            : base(roleMenuPermissionLinkService, callerService)
        {
            _roleMenuPermissionLinkService = roleMenuPermissionLinkService;
        }
        #endregion

        /// <summary>
        /// Get student detail
        /// </summary>
        /// <param name="roleId"></param>
        [HttpGet("role/{roleId}")]
        [ValidateModelState]
        public async Task<Response> GetPermissionByRole(Guid roleId)
        {
            return await _roleMenuPermissionLinkService.GetPermissionByRole(roleId);
        }
    }
}
