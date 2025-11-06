// <copyright file="ThemeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-07-2024</date>
// <summary>Theme controller</summary>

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
    /// Theme controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ThemeController : BaseTenantVmController<Themes, ThemeComponentLinkVm, Filter, Result<ThemeResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Themes Tenant Service Instance 
        /// </summary>
        protected readonly IThemeService _themeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the theme controller 
        /// </summary>
        /// <param name="themeService"></param>
        /// <param name="callerService"></param>
        public ThemeController(IThemeService themeService, ICallerService callerService)
            : base(themeService, callerService)
        {
            _themeService = themeService;
        }
        #endregion
    }
}
