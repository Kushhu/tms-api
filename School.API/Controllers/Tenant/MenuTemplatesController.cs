// <copyright file="MenuTemplatesController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Menu template controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Menu template controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MenuTemplatesController : BaseTenantVmController<MenuTemplates, MenuTemplates, Filter, Result<MenuTemplates>>
    {
        #region 'Initialization'
        /// <summary>
        /// Menu Template Tenant Service Instance 
        /// </summary>
        protected readonly IMenuTemplatesService _menuTemplateService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the menu template controller 
        /// </summary>
        /// <param name="menuTemplateService"></param>
        /// <param name="callerService"></param>
        public MenuTemplatesController(IMenuTemplatesService menuTemplateService, ICallerService callerService)
            : base(menuTemplateService, callerService)
        {
            _menuTemplateService = menuTemplateService;
        }
        #endregion
    }
}
