// <copyright file="SchoolDashboardController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>17-09-2024</date>
// <summary>School Dashboard controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Responses;
using School.Data.Results;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Implementation of the School Dashboard Service
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SchoolDashboardController : Controller
    {
        #region 'Initialization'
        /// <summary>
        /// School Dashboard Service Instance 
        /// </summary>
        protected readonly ISchoolDashboardService _schoolDashboardService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the school dashboard controller 
        /// </summary>
        /// <param name="schoolDashboardService"></param>
        public SchoolDashboardController(ISchoolDashboardService schoolDashboardService)
        {
            _schoolDashboardService = schoolDashboardService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get school count
        /// </summary>
        [HttpGet("counts")]
        public async Task<Response<SchoolDashboardCount>> GetDashboardCount()
        {
            return await _schoolDashboardService.GetDashboardCount();
        }
        /// <summary>
        /// Get employee attendance count
        /// </summary>
        [HttpGet("employee-attendance/{month}")]
        public async Task<Response> GetEmployeeAttendanceCounts(int month)
        {
            return await _schoolDashboardService.GetEmployeeAttendanceCounts(month);
        }

        /// <summary>
        /// Get employee attendance count by employee id 
        /// </summary>
        [HttpGet("employee-attendance-id/{month}")]
        public async Task<Response> GetEmployeeMonthlyAttendance(int month)
        {
            return await _schoolDashboardService.GetEmployeeMonthlyAttendance(month);
        }
        #endregion
    }

}
