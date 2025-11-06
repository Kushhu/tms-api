// <copyright file="FinancialYearController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>08-09-2024</date>
// <summary>Financial Year controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// School controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class FinancialYearController : BaseTenantVmController<FinancialYear, FinancialYear, Filter, Result<FinancialYear>>
    {
        #region 'Initialization'
        /// <summary>
        /// Financial year Tenant Service Instance 
        /// </summary>
        protected readonly IFinancialYearService _financialYearService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Financial year controller 
        /// </summary>
        /// <param name="financialYearService"></param>
        /// <param name="callerService"></param>
        public FinancialYearController(IFinancialYearService financialYearService, ICallerService callerService) 
            : base(financialYearService, callerService)
        {
            _financialYearService = financialYearService;
        }
        #endregion
    }
}
