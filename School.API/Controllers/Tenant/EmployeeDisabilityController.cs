// <copyright file="EmployeeDisabilityController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>10-06-2024</date>
// <summary>Employee disability controller</summary>


using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Data.Responses;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Employee disability controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class EmployeeDisabilityController : BaseTenantVmController<EmployeeDisability, EmployeeDisability , Filter , Result<EmployeeDisability>>
    {

        #region 'Initialization'
        /// <summary>
        /// Employee Disability Tenant Service Instance 
        /// </summary>
        protected readonly IEmployeeDisabilityService _employeeDisabilityService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the employee disability controller 
        /// </summary>
        /// <param name="employeeDisabilityService"></param>
        /// <param name="callerService"></param>
        public EmployeeDisabilityController(IEmployeeDisabilityService employeeDisabilityService, ICallerService callerService)
            : base(employeeDisabilityService, callerService)
        {
            _employeeDisabilityService = employeeDisabilityService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Employee Disability 
        /// </summary>
        /// <param name=employeeId"></param>
        [HttpGet("{employeeId}")]
        [ValidateModelState]
        public async Task<Response<EmployeeDisability>> GetDisabilityById(Guid employeeId)
        {
            return await _employeeDisabilityService.GetDisabilityById(employeeId);
        }
        #endregion


    }
}
