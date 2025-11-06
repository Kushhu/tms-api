// <copyright file="LeaveApplicationController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>leave application controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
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
    /// Leave application controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class LeaveApplicationController : BaseTenantVmController<LeaveApplication, LeaveApplicationVm, Filter, Result<LeaveApplicationResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Leave Application Tenant Service Instance 
        /// </summary>
        protected readonly ILeaveApplicationService _leaveApplicationService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the leave application controller 
        /// </summary>
        /// <param name="leaveApplicationService"></param>
        /// <param name="callerService"></param>
        public LeaveApplicationController(ILeaveApplicationService leaveApplicationService, ICallerService callerService)
            : base(leaveApplicationService, callerService)
        {
            _leaveApplicationService = leaveApplicationService;
        }
        #endregion

        #region 'Function'
        /// <summary>
        /// Update status of leave application
        /// </summary>
        /// <param name="leaveStatus"></param>
        /// <returns></returns>
        [HttpPost("status")]
        [ValidateModelState]
        public async Task<Response<LeaveApplication>> ChangeStatus([FromBody] LeaveStatusVm leaveStatus) => await _leaveApplicationService.ChangeStatus(leaveStatus);

        /// <summary>
        /// Get leave counts
        /// </summary>
        /// <returns></returns>
        [HttpGet("count")]
        [ValidateModelState]
        public async Task<Response<List<EmployeeWiseLeaveCountResult>>> LeaveCount()
        {
            return await _leaveApplicationService.LeaveCount();
        }

        /// <summary>
        /// Get list of leave application for admin
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost("leave")]
        [ValidateModelState]
        public async Task<Response> EmployeeLeavesForManagment([FromBody] LeaveFilter filter)
        {
            return await _leaveApplicationService.EmployeeLeavesForManagment(filter);
        }
        #endregion
    }
}
