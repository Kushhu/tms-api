// <copyright file="StudentPreviousSchoolController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-06-2024</date>
// <summary>Student previus school controller</summary>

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
    /// Student previus school controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class StudentPreviousSchoolController : BaseTenantVmController<StudentPreviousSchool, StudentPreviousSchool, Filter, Result<StudentPreviousSchool>>
    {
        #region 'Initialization'
        /// <summary>
        /// Student Previus School Service Instance 
        /// </summary>
        protected readonly IStudentPreviousSchoolService _studentPreviusSchoolService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student previus school controller 
        /// </summary>
        /// <param name="studentPreeviusSchoolService"></param>
        /// <param name="callerService"></param>
        public StudentPreviousSchoolController(IStudentPreviousSchoolService studentPreeviusSchoolService, ICallerService callerService)
            : base(studentPreeviusSchoolService, callerService)
        {
            _studentPreviusSchoolService = studentPreeviusSchoolService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Student Previous school 
        /// </summary>
        /// <param name="studentId"></param>
        [HttpGet("{studentId}")]
        [ValidateModelState]
        public async Task<Response<List<StudentPreviousSchool>>> GetPreviousSchoolById(Guid studentId)
        {
            return await _studentPreviusSchoolService.GetPreviousSchoolById(studentId);
        }
        #endregion
    }
}
