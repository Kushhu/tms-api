// <copyright file="LeaveDurationController.cs" company="Kwiqwork Tech Studio LLP">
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
    public class LeaveDurationController : BaseTenantVmController<LeaveDuration, LeaveDuration, Filter, Result<LeaveDuration>>
    {
        #region 'Initialization'
        /// <summary>
        /// Leave Duration Tenant Service Instance 
        /// </summary>
        protected readonly ILeaveDurationService _leaveDurationService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the leave duration controller 
        /// </summary>
        /// <param name="leaveDurationService"></param>
        /// <param name="callerService"></param>
        public LeaveDurationController(ILeaveDurationService leaveDurationService, ICallerService callerService)
            : base(leaveDurationService, callerService)
        {
            _leaveDurationService = leaveDurationService;
        }
        #endregion
    }
}
