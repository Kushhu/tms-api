// <copyright file="EmployeeEducationController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Employee Education controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Employee Education controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class EmployeeEducationController : BaseTenantVmController<EmployeeEducation, EmployeeEducation, Filter, Result<EmployeeEducation>>
    {
        #region 'Initialization'
        /// <summary>
        /// Employee Education Tenant Service Instance 
        /// </summary>
        protected readonly IEmployeeEducationService _employeeEducationService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the employee education controller 
        /// </summary>
        /// <param name="employeeEducationService"></param>
        /// <param name="callerService"></param>
        public EmployeeEducationController(IEmployeeEducationService employeeEducationService, ICallerService callerService)
            : base(employeeEducationService, callerService)
        {
            _employeeEducationService = employeeEducationService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Employee Education 
        /// </summary>
        /// <param name="employeeId"></param>
        [HttpGet("{employeeId}")]
        [ValidateModelState]
        public async Task<Response<List<EmployeeEducation>>> GetEducationById(Guid employeeId)
        {
            return await _employeeEducationService.GetEducationById(employeeId);
        }

        /// <summary>
        /// Create new record with image
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost()]
        [ValidateModelState]
        public override async Task<Response<Result<EmployeeEducation>>> CreateAsync([FromForm] EmployeeEducation model)
        {
            return Succeeded(await _employeeEducationService.AddAsync(model), Message.AddSuccess);
        }

        /// <summary>
        /// Update record with image
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPut("{uid}")]
        [ValidateModelState]
        public override async Task<Response<Result<EmployeeEducation>>> UpdateAsync([FromForm] EmployeeEducation model, Guid uid)
        {
            return Succeeded(await _employeeEducationService.UpdateAsync(model, uid), Message.UpdateSuccess);
        }
        #endregion
    }
}
