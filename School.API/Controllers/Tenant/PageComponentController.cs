// <copyright file="PageComponentController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Page component controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Page Coponent controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class PageComponentController : BaseTenantVmController<PageComponent, PageComponent, Filter, Result<PageComponent>>
    {
        #region 'Initialization'
        /// <summary>
        /// Page Component Tenant Service Instance 
        /// </summary>
        protected readonly IPageComponentService _pageComponentService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the page component controller 
        /// </summary>
        /// <param name="pageComponentService"></param>
        /// <param name="callerService"></param>
        public PageComponentController(IPageComponentService pageComponentService, ICallerService callerService)
            : base(pageComponentService, callerService)
        {
            _pageComponentService = pageComponentService;
        }
        #endregion
    }
}
