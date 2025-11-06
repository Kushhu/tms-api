// <copyright file="MenuTemplatePageLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-03-2025</date>
// <summary>Menu Template Page Link controller</summary>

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
    /// Menu Template Page Link controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MenuTemplatePageLinkController : BaseTenantVmController<MenuTemplatePageLink, MenuTemplatePageLinkVm, MenuTemplateFilter, Result<MenuTemplatePageLinkResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// MenuTemplatePageLinkController Tenant Service Instance 
        /// </summary>
        protected readonly IMenuTemplatePageLinkService _menuTemplatePageLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuTemplatePageLinkController controller 
        /// </summary>
        /// <param name="menuTemplatePageService"></param>
        /// <param name="callerService"></param>
        public MenuTemplatePageLinkController(IMenuTemplatePageLinkService menuTemplatePageService, ICallerService callerService) : base(menuTemplatePageService, callerService)
        {
            _menuTemplatePageLinkService = menuTemplatePageService;
        }
        #endregion

        #region Functions
        /// <summary>
        /// Get menu template of users role
        /// </summary>
        /// <returns></returns>
        [HttpGet("template")]
        [ValidateModelState]
        public async Task<Response<UserRoleMenuTemplatePageLinkResult>> GetUserRoleMenuTemplate()
        {
            return await _menuTemplatePageLinkService.GetUserRoleMenuTemplate();
        }
        #endregion
    }
}
