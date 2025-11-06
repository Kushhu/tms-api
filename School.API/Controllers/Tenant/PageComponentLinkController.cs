// <copyright file="PageComponentLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Page component Link controller</summary>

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
    /// Page Component Link controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class PageComponentLinkController : BaseTenantVmController<PageComponentLink, PageComponentLinkVm, PageFilter, Result<PageComponentLinkResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// PageComponentLinkController Tenant Service Instance 
        /// </summary>
        protected readonly IPageComponentLinkService _pageComponentLinkLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the PageComponentLinkController controller 
        /// </summary>
        /// <param name="pageComponentLinkService"></param>
        /// <param name="callerService"></param>
        public PageComponentLinkController(IPageComponentLinkService pageComponentLinkService, ICallerService callerService) : base(pageComponentLinkService, callerService)
        {
            _pageComponentLinkLinkService = pageComponentLinkService;
        }
        #endregion
    }
}
