// <copyright file="SessionAttendanceController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class session attendance controller</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Class session attendance controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class SessionAttendanceController : BaseTenantVmController<SessionAttendance, SessionAttendanceVm, SessionAttendanceFilter, Result<SessionAttendanceResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Session Attendance Tenant Service Instance 
        /// </summary>
        protected readonly ISessionAttendanceService _sessionAttendanceService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class session attendance controller 
        /// </summary>
        /// <param name="sessionAttendanceService"></param>
        /// <param name="callerService"></param>
        public SessionAttendanceController(ISessionAttendanceService sessionAttendanceService, ICallerService callerService)
            : base(sessionAttendanceService, callerService)
        {
            _sessionAttendanceService = sessionAttendanceService;
        }
        #endregion

        #region Mobile Use

        /// <summary>
        /// returns list of attendance for specified month 
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("monthly")]
        public async Task<Response> GetMonthlyAttendance([FromBody] ClassFilter filter) => await _sessionAttendanceService.GetMonthlyAttendance(filter);

        /// <summary>
        /// returns current month attendance summery
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpPost("dashboard")]
        public async Task<Response> GetDashboardAttendance([FromBody] ClassFilter filter) => await _sessionAttendanceService.GetDashboardAttedance(filter);
        #endregion
    }
}
