// <copyright file="LeaveTypeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>leave type controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Leave type controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class LeaveTypeController : BaseTenantVmController<LeaveType, LeaveType, Filter, Result<LeaveType>>
    {
        #region 'Initialization'
        /// <summary>
        /// Leave Type Tenant Service Instance 
        /// </summary>
        protected readonly ILeaveTypeService _leaveTypeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the leave type controller 
        /// </summary>
        /// <param name="leaveTypeService"></param>
        /// <param name="callerService"></param>
        public LeaveTypeController(ILeaveTypeService leaveTypeService, ICallerService callerService)
            : base(leaveTypeService, callerService)
        {
            _leaveTypeService = leaveTypeService;
        }
        #endregion
    }
}
