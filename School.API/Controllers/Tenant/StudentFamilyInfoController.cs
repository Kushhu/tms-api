// <copyright file="StudentFamilyInfoController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>20-09-2024</date>
// <summary>Student Family Info Controller</summary>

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
    /// Student family info controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class StudentFamilyInfoController : BaseTenantVmController<StudentFamilyInfo,StudentFamilyInfo,Filter,Result<StudentFamilyInfo>>
    {
        #region 'Initialization'
        /// <summary>
        /// Student Family Info Tenant Service Instance 
        /// </summary>
        protected readonly IStudentFamilyInfoService _studentFamilyInfoService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student family info controller 
        /// </summary>
        /// <param name="studentFamilyInfoService"></param>
        /// <param name="callerService"></param>
        public StudentFamilyInfoController(IStudentFamilyInfoService studentFamilyInfoService, ICallerService callerService)
            : base(studentFamilyInfoService, callerService)
        {
            _studentFamilyInfoService = studentFamilyInfoService;
        }
        #endregion

        #region
        /// <summary>
        /// Get Student Guardian Detail 
        /// </summary>
        /// <param name="studentId"></param>
        [HttpGet("{studentId}")]
        [ValidateModelState]
        public async Task<Response<List<StudentFamilyInfo>>> GetFamilyById(Guid studentId)
        {
            return await _studentFamilyInfoService.GetFamilyById(studentId);
        }
        #endregion

    }
}
