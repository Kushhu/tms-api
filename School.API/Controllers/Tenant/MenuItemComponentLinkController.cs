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
    /// MenuItemComponentLink controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MenuItemComponentLinkController : BaseTenantVmController<MenuItemComponentLink, MenuItemComponentLinkVm, MenuItemFilter, Result<MenuItemComponentLinkResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// MenuItemComponentLink Tenant Service Instance 
        /// </summary>
        protected readonly IMenuItemComponentLinkService _menuItemComponentLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuItemComponentLink controller 
        /// </summary>
        /// <param name="menuItemComponentLinkService"></param>
        /// <param name="callerService"></param>
        public MenuItemComponentLinkController(IMenuItemComponentLinkService menuItemComponentLinkService, ICallerService callerService) : base(menuItemComponentLinkService, callerService)
        {
            _menuItemComponentLinkService = menuItemComponentLinkService;
        }
        #endregion
    }
}
