// <copyright file="MenuTemplateActionPermissionController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-03-2025</date>
// <summary>Menu Template Action Permission controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Menu Template Action Permission controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MenuTemplateActionPermissionController : BaseTenantVmController<MenuTemplateActionPermission, MenuTemplateActionPermissionVm, TemplatePermissionFilter, Result<MenuTemplateActionPermissionResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// MenuTemplateActionPermissionController Tenant Service Instance 
        /// </summary>
        protected readonly IMenuTemplateActionPermissionService _menuTemplateActionPermissionService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuTemplateActionPermissionController controller 
        /// </summary>
        /// <param name="menuTemplateActionPermissionService"></param>
        /// <param name="callerService"></param>
        public MenuTemplateActionPermissionController(IMenuTemplateActionPermissionService menuTemplateActionPermissionService, ICallerService callerService) : base(menuTemplateActionPermissionService, callerService)
        {
            _menuTemplateActionPermissionService = menuTemplateActionPermissionService;
        }
        #endregion
    }
}
