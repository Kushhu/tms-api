// <copyright file="EmployeeBankDetailController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Employee Bank Detail controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Employee Bank Detail controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class EmployeeBankDetailController : BaseTenantVmController<EmployeeBankDetail, EmployeeBankDetail, Filter, Result<EmployeeBankDetail>>
    {
        #region 'Initialization'
        /// <summary>
        /// Employee Bank Detail Tenant Service Instance 
        /// </summary>
        protected readonly IEmployeeBankDetailService _employeeBankDetailService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the employee bank detail controller 
        /// </summary>
        /// <param name="employeeBankDetailService"></param>
        /// <param name="callerService"></param>
        public EmployeeBankDetailController(IEmployeeBankDetailService employeeBankDetailService, ICallerService callerService)
            : base(employeeBankDetailService, callerService)
        {
            _employeeBankDetailService = employeeBankDetailService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Employee Bank Detail 
        /// </summary>
        /// <param name="employeeId"></param>
        [HttpGet("{employeeId}")]
        [ValidateModelState]
        public async Task<Response<List<EmployeeBankDetail>>> GetBankDetailById(Guid employeeId)
        {
            return await _employeeBankDetailService.GetBankDetailById(employeeId);
        }
        #endregion
    }

}
