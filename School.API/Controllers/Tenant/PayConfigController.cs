// <copyright file="PayConfigController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>08-09-2024</date>
// <summary>pay config controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Payroll Config controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class PayConfigController : BaseTenantVmController<PayConfig, PayConfigVm, Filter, Result<PayConfig>>
    {
        #region 'Initialization'
        /// <summary>
        /// pay configuration Tenant Service Instance 
        /// </summary>
        protected readonly IPayConfigService _payConfig;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the pay configuration controller 
        /// </summary>
        /// <param name="payConfig"></param>
        /// <param name="callerService"></param>
        public PayConfigController(IPayConfigService payConfig, ICallerService callerService) 
            : base(payConfig, callerService)
        {
            _payConfig = payConfig;
        }
        #endregion
    }
}
