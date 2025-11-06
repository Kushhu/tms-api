// <copyright file="TenantSmsConfigController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>20-02-2024</date>
// <summary>TenantSmsConfig controller</summary>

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
    /// TenantSmsConfig controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class TenantSmsConfigController : BaseTenantVmController<TenantSmsConfig, TenantSmsConfigLinkVm, Filter, Result<TenantSmsConfigLinkResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Tenant SMS Config Service Instance
        /// </summary>
        protected readonly ITenantSmsConfigService _tenantSmsConfigService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Tenant SMS Config Constructor
        /// </summary>
        /// <param name="tenantSmsConfigService"></param>
        /// <param name="callerService"></param>
        public TenantSmsConfigController(ITenantSmsConfigService tenantSmsConfigService, ICallerService callerService) : base(tenantSmsConfigService, callerService)
        {
            _tenantSmsConfigService = tenantSmsConfigService;
        }
        #endregion
    }
}
