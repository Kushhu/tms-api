// <copyright file="ShiftController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Shift controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Shift controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ShiftController : BaseTenantVmController<Shift, Shift, Filter, Result<Shift>>
    {
        #region 'Initialization'
        /// <summary>
        /// Shift Tenant Service Instance 
        /// </summary>
        protected readonly IShiftService _shiftService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the shift controller 
        /// </summary>
        /// <param name="shiftService"></param>
        /// <param name="callerService"></param>
        public ShiftController(IShiftService shiftService, ICallerService callerService)
            : base(shiftService, callerService)
        {
            _shiftService = shiftService;
        }
        #endregion
    }
}
