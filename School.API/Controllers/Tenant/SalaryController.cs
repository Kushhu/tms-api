// <copyright file="SalaryController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>25-09-2024</date>
// <summary>Salary controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Salary controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class SalaryController : BaseTenantVmController<Salary, Salary, Filter, Result<Salary>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Session Tenant Service Instance 
        /// </summary>
        protected readonly ISalaryService _salaryService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class session controller 
        /// </summary>
        /// <param name="salaryService"></param>
        /// <param name="callerService"></param>
        public SalaryController(ISalaryService salaryService, ICallerService callerService)
            : base(salaryService, callerService)
        {
            _salaryService = salaryService;
        }
        #endregion
    }
}
