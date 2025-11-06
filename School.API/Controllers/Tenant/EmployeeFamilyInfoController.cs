// <copyright file="EmployeeFamilyInfoController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Employee Family Info Controller</summary>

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
    /// Employee family info controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class EmployeeFamilyInfoController : BaseTenantVmController<EmployeeFamilyInfo, EmployeeFamilyInfo, Filter, Result<EmployeeFamilyInfo>>
    {
        #region 'Initialization'
        /// <summary>
        /// Employee Family Info Tenant Service Instance 
        /// </summary>
        protected readonly IEmployeeFamilyInfoService _employeeFamilyInfoService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the employee family info controller 
        /// </summary>
        /// <param name="employeeFamilyInfoService"></param>
        /// <param name="callerService"></param>
        public EmployeeFamilyInfoController(IEmployeeFamilyInfoService employeeFamilyInfoService, ICallerService callerService)
            : base(employeeFamilyInfoService, callerService)
        {
            _employeeFamilyInfoService = employeeFamilyInfoService;
        }
        #endregion

        #region
        /// <summary>
        /// Get Employee Guardian Detail 
        /// </summary>
        /// <param name="employeeId"></param>
        [HttpGet("{employeeId}")]
        [ValidateModelState]
        public async Task<Response<List<EmployeeFamilyInfo>>> GetFamilyById(Guid employeeId)
        {
            return await _employeeFamilyInfoService.GetFamilyById(employeeId);
        }
        #endregion
    }
}
