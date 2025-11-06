// <copyright file="ThemeComponentController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Theme Component controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Theme component controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ThemeComponentController : BaseTenantVmController<ThemeComponent, ThemeComponent, Filter, Result<ThemeComponent>>
    {
        #region 'Initialization'
        /// <summary>
        /// Themes Component Tenant Service Instance 
        /// </summary>
        protected readonly IThemeComponentService _themeComponentService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the theme component controller 
        /// </summary>
        /// <param name="themeComponentService"></param>
        /// <param name="callerService"></param>
        public ThemeComponentController(IThemeComponentService themeComponentService, ICallerService callerService)
            : base(themeComponentService, callerService)
        {
            _themeComponentService = themeComponentService;
        }
        #endregion
    }
}
