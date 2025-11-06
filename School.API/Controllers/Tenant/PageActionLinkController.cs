// <copyright file="PageActionLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Page Action Link controller</summary>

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
    /// Page Action Link controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class PageActionLinkController : BaseTenantVmController<PageActionLink, PageActionLinkVm, PageFilter, Result<PageActionLinkResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// PageActionLinkController Tenant Service Instance 
        /// </summary>
        protected readonly IPageActionLinkService _pageActionLinkLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the PageActionLinkController controller 
        /// </summary>
        /// <param name="pageActionLinkService"></param>
        /// <param name="callerService"></param>
        public PageActionLinkController(IPageActionLinkService pageActionLinkService, ICallerService callerService) : base(pageActionLinkService, callerService)
        {
            _pageActionLinkLinkService = pageActionLinkService;
        }
        #endregion
    }
}
