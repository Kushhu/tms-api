// <copyright file="PublicHolidaysController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-09-2024</date>
// <summary>Holiday controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Holiday controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class PublicHolidaysController : BaseTenantVmController<PublicHolidays, PublicHolidays, Filter, Result<PublicHolidays>>
    {
        #region 'Initialization'
        /// <summary>
        /// Public Holiday Tenant Service Instance 
        /// </summary>
        protected readonly IPublicHolidaysService _publicHolidayService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the holiday controller 
        /// </summary>
        /// <param name="publicHolidayService"></param>
        /// <param name="callerService"></param>
        public PublicHolidaysController(IPublicHolidaysService publicHolidayService, ICallerService callerService)
            : base(publicHolidayService, callerService)
        {
            _publicHolidayService = publicHolidayService;
        }
        #endregion
    }
}
