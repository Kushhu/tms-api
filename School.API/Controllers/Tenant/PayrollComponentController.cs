// <copyright file="PayrollComponentController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>29-09-2024</date>
// <summary>Payroll Components controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Payroll Components controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class PayrollComponentController : BaseTenantVmController<PayrollComponentLink, PayrollComponentLink, PayrollFilter, Result<PayrollComponentLink>>
    {
        #region 'Initialization'
        /// <summary>
        /// Payroll Components Tenant Service Instance 
        /// </summary>
        protected readonly IPayrollComponentService _payrollComponentService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the payroll Componet controller 
        /// </summary>
        /// <param name="payrollComponentService"></param>
        /// <param name="callerService"></param>
        public PayrollComponentController(IPayrollComponentService payrollComponentService, ICallerService callerService)
            : base(payrollComponentService, callerService)
        {
            _payrollComponentService = payrollComponentService;
        }
        #endregion
    }
}
