// <copyright file="MenuItem.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>07-10-2024</date>
// <summary>MenuItem controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// MenuItem controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MenuItemController : BaseTenantVmController<MenuItem, MenuItem, MenuItemFilter, Result<MenuItem>>
    {
        #region 'Initialization'
        /// <summary>
        /// MenuItem Tenant Service Instance 
        /// </summary>
        protected readonly IMenuItemService _menuItemService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the menu item controller 
        /// </summary>
        /// <param name="menuItemService"></param>
        /// <param name="callerService"></param>
        public MenuItemController(IMenuItemService menuItemService, ICallerService callerService) : base(menuItemService, callerService)
        {
            _menuItemService = menuItemService;
        }
        #endregion
    }
}
