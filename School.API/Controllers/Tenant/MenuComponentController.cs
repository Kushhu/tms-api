using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// MenuComponent controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MenuComponentController : BaseTenantVmController<MenuComponent, MenuComponent, Filter, Result<MenuComponent>>
    {
        #region 'Initialization'
        /// <summary>
        /// Menu Component Tenant Service Instance 
        /// </summary>
        protected readonly IMenuComponentService _menuComponentService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the menu component controller 
        /// </summary>
        /// <param name="menuComponentService"></param>
        /// <param name="callerService"></param>
        public MenuComponentController(IMenuComponentService menuComponentService, ICallerService callerService) : base(menuComponentService, callerService)
        {
            _menuComponentService = menuComponentService;
        }
        #endregion
    }
}
