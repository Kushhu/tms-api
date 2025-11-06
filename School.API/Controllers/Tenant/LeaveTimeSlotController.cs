// <copyright file="LeaveTimeSlotController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>leave duration controller</summary>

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
    public class LeaveTimeSlotController : BaseTenantVmController<LeaveTimeSlot, LeaveTimeSlot, Filter, Result<LeaveTimeSlot>>
    {
        #region 'Initialization'
        /// <summary>
        /// Leave Time slot Tenant Service Instance 
        /// </summary>
        protected readonly ILeaveTimeSlotService _leaveTimeSlotService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the leave time slot controller 
        /// </summary>
        /// <param name="leaveTimeSlotService"></param>
        /// <param name="callerService"></param>
        public LeaveTimeSlotController(ILeaveTimeSlotService leaveTimeSlotService, ICallerService callerService)
            : base(leaveTimeSlotService, callerService)
        {
            _leaveTimeSlotService = leaveTimeSlotService;
        }
        #endregion
    }
}
