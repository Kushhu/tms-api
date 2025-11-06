// <copyright file="EmployeeIdentityController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Employee identity controller</summary>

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
    /// Employee identity controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class EmployeeIdentityController : BaseTenantVmController<EmployeeIdentity, EmployeeIdentity, Filter, Result<EmployeeIdentity>>
    {
        #region 'Initialization'
        /// <summary>
        /// Employee Identity Tenant Service Instance 
        /// </summary>
        protected readonly IEmployeeIdentityService _employeeIdentityService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the employee identity controller 
        /// </summary>
        /// <param name="employeeIdentityService"></param>
        /// <param name="callerService"></param>
        public EmployeeIdentityController(IEmployeeIdentityService employeeIdentityService, ICallerService callerService)
            : base(employeeIdentityService, callerService)
        {
            _employeeIdentityService = employeeIdentityService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Employee Document Detail 
        /// </summary>
        /// <param name="employeeId"></param>
        [HttpGet("{employeeId}")]
        [ValidateModelState]
        public async Task<Response<List<EmployeeIdentity>>> GetDocumentById(Guid employeeId)
        {
            return await _employeeIdentityService.GetDocumentById(employeeId);
        }

        /// <summary>
        /// Create new record with image
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost()]
        [ValidateModelState]
        public override async Task<Response<Result<EmployeeIdentity>>> CreateAsync([FromForm] EmployeeIdentity model)
        {
            return Succeeded(await _employeeIdentityService.AddAsync(model), Message.AddSuccess);
        }

        /// <summary>
        /// Update record with image
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPut("{uid}")]
        [ValidateModelState]
        public override async Task<Response<Result<EmployeeIdentity>>> UpdateAsync([FromForm] EmployeeIdentity model, Guid uid)
        {
            return Succeeded(await _employeeIdentityService.UpdateAsync(model, uid), Message.UpdateSuccess);
        }
        #endregion
    }
}
