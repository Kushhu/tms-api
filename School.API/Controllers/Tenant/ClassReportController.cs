// <copyright file="ClassReportController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>29-11-2024</date>
// <summary>Class report controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Implementation of the Class Dashboard Service
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ClassReportController : Controller
    {
        #region 'Initialization'
        /// <summary>
        /// Class report Service Instance 
        /// </summary>
        protected readonly IClassReportService _classReportService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class report controller 
        /// </summary>
        /// <param name="classReportService"></param>
        public ClassReportController(IClassReportService classReportService)
        {
            _classReportService = classReportService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get class attendance
        /// </summary>
        [HttpPost("attendance")]
        [ValidateModelState]
        public async Task<Response<Result<ClassAttendanceReportResult>>> GetClassAttendance([FromBody] ClassFilter filter)
        {
            return await _classReportService.GetClassAttendance(filter);
        }

        /// <summary>
        /// Get class fee
        /// </summary>
        [HttpPost("fee")]
        [ValidateModelState]
        public async Task<Response<Result<ClassFeeReportReult>>> GetClassFee([FromBody] ClassFilter filter)
        {
            return await _classReportService.GetClassFee(filter);
        }
        
        /// <summary>
        /// Get class students
        /// </summary>
        [HttpPost("students")]
        [ValidateModelState]
        public async Task<Response<Result<ClassStudentReportResult>>> GetClassStudent([FromBody] ClassFilter filter)
        {
            return await _classReportService.GetClassStudent(filter);
        }
        #endregion
    }
}
