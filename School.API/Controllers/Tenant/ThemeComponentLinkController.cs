// <copyright file="ThemeComponentLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>08-08-2024</date>
// <summary>Theme Component link controller</summary>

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
    /// Theme component link controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ThemeComponentLinkController : BaseTenantVmController<ThemeComponentLink, ThemeComponentLinkVm, ThemeFilter, Result<ThemeComponentLinkResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Themes Component Link Tenant Service Instance 
        /// </summary>
        protected readonly IThemeComponentLinkService _themeComponentLinkService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the theme component link controller 
        /// </summary>
        /// <param name="themeComponentLinkService"></param>
        /// <param name="callerService"></param>
        public ThemeComponentLinkController(IThemeComponentLinkService themeComponentLinkService, ICallerService callerService)
            : base(themeComponentLinkService, callerService)
        {
            _themeComponentLinkService = themeComponentLinkService;
        }
        #endregion
    }
}
