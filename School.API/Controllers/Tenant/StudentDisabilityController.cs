// <copyright file="StudentDisabilityController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Student disability controller</summary>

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
    /// Student disability controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class StudentDisabilityController : BaseTenantVmController<StudentDisability, StudentDisability, Filter, Result<StudentDisability>>
    {
        #region 'Initialization'
        /// <summary>
        /// Student Disability Tenant Service Instance 
        /// </summary>
        protected readonly IStudentDisabilityService _studentDisabilityService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student disability controller 
        /// </summary>
        /// <param name="studentDisabilityService"></param>
        /// <param name="callerService"></param>
        public StudentDisabilityController(IStudentDisabilityService studentDisabilityService, ICallerService callerService)
            : base(studentDisabilityService, callerService)
        {
            _studentDisabilityService = studentDisabilityService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Student Disability 
        /// </summary>
        /// <param name="studentId"></param>
        [HttpGet("{studentId}")]
        [ValidateModelState]
        public async Task<Response<StudentDisability>> GetDisabilityById(Guid studentId)
        {
            return await _studentDisabilityService.GetDisabilityById(studentId);
        }
        #endregion
    }
}
