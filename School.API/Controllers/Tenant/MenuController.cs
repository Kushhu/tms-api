// <copyright file="Menu.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>07-10-2024</date>
// <summary>Menu controller</summary>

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
    /// Menu controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MenuController : BaseTenantVmController<Menu, MenuItemVm, Filter, Result<MenuResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Menu Tenant Service Instance 
        /// </summary>
        protected readonly IMenuService _menuService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the menu controller 
        /// </summary>
        /// <param name="menuService"></param>
        /// <param name="callerService"></param>
        public MenuController(IMenuService menuService, ICallerService callerService) : base(menuService, callerService)
        {
            _menuService = menuService;
        }
        #endregion
    }
}
