// <copyright file="PageController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-03-2025</date>
// <summary>Page controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Page controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class PageController : BaseTenantVmController<Page, Page, Filter, Result<PageResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Page Tenant Service Instance 
        /// </summary>
        protected readonly IPageService _pageService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the page controller 
        /// </summary>
        /// <param name="pageService"></param>
        /// <param name="callerService"></param>
        public PageController(IPageService pageService, ICallerService callerService)
            : base(pageService, callerService)
        {
            _pageService = pageService;
        }
        #endregion
    }
}
