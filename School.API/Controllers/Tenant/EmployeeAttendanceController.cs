// <copyright file="EmployeeAttendanceController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-09-2024</date>
// <summary>Employee attendance controller</summary>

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
    /// Employee Attendance controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class EmployeeAttendanceController : BaseTenantVmController<EmployeeAttendance, EmployeeAttendance, Filter, Result<EmployeeAttendance>>
    {
        #region 'Initialization'
        /// <summary>
        /// Employee Attendance Tenant Service Instance 
        /// </summary>
        protected readonly IEmployeeAttendanceService _employeeAttendanceService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the employee attendance controller 
        /// </summary>
        /// <param name="employeeAttendaceService"></param>
        /// <param name="callerService"></param>
        public EmployeeAttendanceController(IEmployeeAttendanceService employeeAttendaceService, ICallerService callerService)
            : base(employeeAttendaceService, callerService)
        {
            _employeeAttendanceService = employeeAttendaceService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Daily Attendance data
        /// </summary>
        [HttpGet("daily-attendance")]
        [ValidateModelState]
        public async Task<Response<List<EmployeeAttendance>>> DailyAttendance()
        {
            return await _employeeAttendanceService.DailyAttendance(); 
        }

        /// <summary>
        /// Get Monthly Attendance data
        /// </summary>
        [HttpGet("monthly-attendance")]
        [ValidateModelState]
        public async Task<Response<List<EmployeeAttendance>>> MonthlyAttendance()
        {
            return await _employeeAttendanceService.MonthlyAttendance(); 
        }
        #endregion

    }
}
