// <copyright file="LeaveStatusController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>leave status controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Leave status controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class LeaveStatusController : BaseTenantVmController<LeaveStatus, LeaveStatus, Filter, Result<LeaveStatus>>
    {
        #region 'Initialization'
        /// <summary>
        /// Leave Status Tenant Service Instance 
        /// </summary>
        protected readonly ILeaveStatusService _leaveStatusService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the leave status controller 
        /// </summary>
        /// <param name="leaveStatusService"></param>
        /// <param name="callerService"></param>
        public LeaveStatusController(ILeaveStatusService leaveStatusService, ICallerService callerService)
            : base(leaveStatusService, callerService)
        {
            _leaveStatusService = leaveStatusService;
        }
        #endregion
    }
}
