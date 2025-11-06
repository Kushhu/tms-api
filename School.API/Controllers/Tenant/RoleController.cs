// <copyright file="RoleController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-10-2024</date>
// <summary>Role controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Role controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class RoleController : BaseTenantVmController<Role, Role, Filter, Result<Role>>
    {
        #region 'Initialization'
        /// <summary>
        /// Role Tenant Service Instance 
        /// </summary>
        protected readonly IRoleService _roleService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the role controller 
        /// </summary>
        /// <param name="roleService"></param>
        /// <param name="callerService"></param>
        public RoleController(IRoleService roleService, ICallerService callerService)
            : base(roleService, callerService)
        {
            _roleService = roleService;
        }
        #endregion
    }
}
