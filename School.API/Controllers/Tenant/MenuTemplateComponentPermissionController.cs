// <copyright file="MenuTemplateComponentPermissionController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-03-2025</date>
// <summary>Menu Template component Permission controller</summary>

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
    /// Menu Template component Permission controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MenuTemplateComponentPermissionController : BaseTenantVmController<MenuTemplateComponentPermission, MenuTemplateComponentPermissionVm, TemplatePermissionFilter, Result<MenuTemplateComponentPermissionResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// MenuTemplateComponentPermissionController Tenant Service Instance 
        /// </summary>
        protected readonly IMenuTemplateComponentPermissionService _menuTemplateComponentPermissionService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuTemplateComponentPermissionController controller 
        /// </summary>
        /// <param name="menuTemplateComponentPermissionService"></param>
        /// <param name="callerService"></param>
        public MenuTemplateComponentPermissionController(IMenuTemplateComponentPermissionService menuTemplateComponentPermissionService, ICallerService callerService) : base(menuTemplateComponentPermissionService, callerService)
        {
            _menuTemplateComponentPermissionService = menuTemplateComponentPermissionService;
        }
        #endregion
    }
}
