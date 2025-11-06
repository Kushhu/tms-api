// <copyright file="SalaryComponentsController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>24-09-2024</date>
// <summary>Salary Components controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Salary Components controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class SalaryComponentsController : BaseTenantVmController<SalaryComponents, SalaryComponents, Filter, Result<SalaryComponents>>
    {
        #region 'Initialization'
        /// <summary>
        /// Salary Components Tenant Service Instance 
        /// </summary>
        protected readonly ISalaryComponentService _salaryComponentService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the salary Componet controller 
        /// </summary>
        /// <param name="salaryComponentService"></param>
        /// <param name="callerService"></param>
        public SalaryComponentsController(ISalaryComponentService salaryComponentService, ICallerService callerService)
            : base(salaryComponentService, callerService)
        {
            _salaryComponentService = salaryComponentService;
        }
        #endregion
    }
}
