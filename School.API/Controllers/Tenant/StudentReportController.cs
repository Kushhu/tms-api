// <copyright file="StudentReportController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-10-2024</date>
// <summary>Student report controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Implementation of the Student Dashboard Service
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class StudentReportController : Controller
    {
        #region 'Initialization'
        /// <summary>
        /// Student Dashboard Service Instance 
        /// </summary>
        protected readonly IStudentReportService _studentReportService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student dashboard controller 
        /// </summary>
        /// <param name="studentReportService"></param>
        public StudentReportController(IStudentReportService studentReportService)
        {
            _studentReportService = studentReportService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get student attendance
        /// </summary>
        [HttpPost("sessionattendance")]
        [ValidateModelState]
        public async Task<Response<Result<ClassAttendanceReportResult>>> GetStudentAttendance([FromBody] StudentReportFilter filter)
        {
            return await _studentReportService.GetStudentAttendance(filter);
        }

        /// <summary>
        /// Get student exam
        /// </summary>
        [HttpPost("exam")]
        [ValidateModelState]
        public async Task<Response<Result<StudentExamReportResult>>> GetStudentExamReport([FromBody] StudentReportFilter filter)
        {
            return await _studentReportService.GetStudentExamReport(filter);
        }

        /// <summary>
        /// Get student fee report
        /// </summary>
        [HttpPost("fee")]
        [ValidateModelState]
        public async Task<Response<Result<ClassFeeReportReult>>> GetStudentFeeReport([FromBody] StudentReportFilter filter)
        {
            return await _studentReportService.GetStudentFeeReport(filter);
        }

        /// <summary>
        /// Get student session
        /// </summary>
        [HttpPost("session")]
        [ValidateModelState]
        public async Task<Response> GetStudentTodaysSession([FromBody] StudentReportFilter filter)
        {
            return await _studentReportService.GetStudentTodaysSession(filter);
        }
        #endregion
    }
}
