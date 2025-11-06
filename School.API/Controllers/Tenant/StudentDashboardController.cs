// <copyright file="StudentDashboardController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>19-12-2024</date>
// <summary>Student Dashboard controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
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
    public class StudentDashboardController : Controller
    {
        #region 'Initialization'
        /// <summary>
        /// Student Dashboard Service Instance 
        /// </summary>
        protected readonly IStudentDashboardService _studentDashboardService;


        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student dashboard controller 
        /// </summary>
        /// <param name="studentDashboardService"></param>
        public StudentDashboardController(IStudentDashboardService studentDashboardService)
        {
            _studentDashboardService = studentDashboardService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get student attendance count for a specific education year and month
        /// </summary>
        [HttpGet("attendance/{educationYearId}/{monthId}")]
        public async Task<Response<StudentAttendanceResult>> GetStudentAttendanceCounts(Guid educationYearId, int monthId)
        {
            return await _studentDashboardService.GetStudentAttendanceCounts(educationYearId, monthId, null);
        }

        /// <summary>
        /// Get student attendance count for a specific education year , month, and studentId
        /// </summary>
        [HttpGet("attendance/{educationYearId}/{monthId}/{studentId}")]
        public async Task<Response<StudentAttendanceResult>> GetStudentAttendance(Guid educationYearId, int monthId, Guid? studentId)
        {
            return await _studentDashboardService.GetStudentAttendanceCounts(educationYearId, monthId, studentId);
        }

        /// <summary>
        /// Get student attendance count
        /// </summary>
        [HttpGet("counts/{educationYearId}")]
        public async Task<Response<StudentCountResult>> GetCounts(Guid educationYearId)
        {
            return await _studentDashboardService.GetCounts(educationYearId);
        }
        /// <summary>
        /// Get student fee count
        /// </summary>
        [HttpGet("fee/{educationYearId}")]
        public async Task<Response<Result<ClassFeeReportReult>>> GetStudentFees(Guid educationYearId)
        {
            return await _studentDashboardService.GetStudentFees(educationYearId);
        }

        /// <summary>
        /// Get student exam list
        /// </summary>
        [HttpGet("exam/{educationYearId}")]
        public async Task<Response<Result<AssessmentResult>>> GetStudentExam(Guid educationYearId)
        {
            return await _studentDashboardService.GetStudentExam(educationYearId);
        }

        /// <summary>
        /// Get student session list
        /// </summary>
        [HttpGet("session/{educationYearId}")]
        public async Task<Result<ClassSessionResult>> GetStudentSession(Guid educationYearId)
        {
            return await _studentDashboardService.GetStudentSession(educationYearId);
        }

        /// <summary>
        ///  result of the student exam report with status.
        /// </summary>
        [HttpPost("examreport")]
        public async Task<Response<Result<StudentExamReportResult>>> GetStudentExamReportWithStatus(StudentExamReportFilter filter)
        {
            return await _studentDashboardService.GetStudentExamReportWithStatus(filter);
        }

        /// Get student subjectWise attendance list
        /// </summary>
        [HttpGet("subject/{educationYearId}/{monthId}")]
        public async Task<Response<StudentSubjectWiseResult>> GetStudentSubjectAttendanceCounts(Guid educationYearId, int monthId)
        {
            return await _studentDashboardService.GetStudentSubjectAttendanceCounts(educationYearId, monthId);
        }
        #endregion
    }
}

