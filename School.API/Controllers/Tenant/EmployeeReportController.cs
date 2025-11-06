// <copyright file="EmployeeReportController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>19-11-2024</date>
// <summary>Employee report controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Responses;
using School.Tenant.Service.Services.Interface;
using School.API.Filters;
using School.Data.Filters;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Implementation of the Student Dashboard Service
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeReportController : Controller
    {
        #region 'Initialization'
        /// <summary>
        /// Student Dashboard Service Instance 
        /// </summary>
        protected readonly IEmployeeReportService _employeeReportService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student dashboard controller 
        /// </summary>
        /// <param name="employeeReportService"></param>
        public EmployeeReportController(IEmployeeReportService employeeReportService)
        {
            _employeeReportService = employeeReportService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get employee attendance
        /// </summary>
        [HttpPost("attendance")]
        [ValidateModelState]
        public async Task<Response> GetEmployeeAttendance([FromBody] EmployeeReportFilter filter)
        {
            return await _employeeReportService.GetEmployeeAttendance(filter);
        }

        /// <summary>
        /// Get employee session
        /// </summary>
        [HttpGet("sessions")]
        [ValidateModelState]
        public async Task<Response> GetEmployeeSessions()
        {
            return await _employeeReportService.GetEmployeeSessions();
        }
        #endregion
    }

}
