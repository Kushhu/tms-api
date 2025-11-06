// <copyright file="EmployeeExperienceController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Employee Experience controller</summary>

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
    /// Employee Experience controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class EmployeeExperienceController : BaseTenantVmController<EmployeeExperience, EmployeeExperience, Filter, Result<EmployeeExperience>>
    {
        #region 'Initialization'
        /// <summary>
        /// Employee experience Tenant Service Instance 
        /// </summary>
        protected readonly IEmployeeExperienceService _employeeExperienceService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the employee experience controller 
        /// </summary>
        /// <param name="employeeExperienceService"></param>
        /// <param name="callerService"></param>
        public EmployeeExperienceController(IEmployeeExperienceService employeeExperienceService, ICallerService callerService)
            : base(employeeExperienceService, callerService)
        {
            _employeeExperienceService = employeeExperienceService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Employee Experiance Detail 
        /// </summary>
        /// <param name="employeeId"></param>
        [HttpGet("{employeeId}")]
        [ValidateModelState]
        public async Task<Response<List<EmployeeExperience>>> GetExperienceById(Guid employeeId)
        {
            return await _employeeExperienceService.GetExperienceById(employeeId);
        }

        /// <summary>
        /// Create new record with image
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost()]
        [ValidateModelState]
        public override async Task<Response<Result<EmployeeExperience>>> CreateAsync([FromForm] EmployeeExperience model)
        {
            return Succeeded(await _employeeExperienceService.AddAsync(model), Message.AddSuccess);
        }

        /// <summary>
        /// Update record with image
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPut("{uid}")]
        [ValidateModelState]
        public override async Task<Response<Result<EmployeeExperience>>> UpdateAsync([FromForm] EmployeeExperience model, Guid uid)
        {
            return Succeeded(await _employeeExperienceService.UpdateAsync(model, uid), Message.UpdateSuccess);
        }
        #endregion
    }
}
