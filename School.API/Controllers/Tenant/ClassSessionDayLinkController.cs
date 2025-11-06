// <copyright file="ClassSessionDayLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class session daily link controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Class Session Daily Link controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassSessionDayLinkController : BaseTenantVmController<ClassSessionDayLink, ClassSessionDayLink, Filter, Result<ClassSessionDayLink>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Session Daily Link Tenant Service Instance 
        /// </summary>
        protected readonly IClassSessionDayLinkService _classSessionDailyLinkService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class session daily link controller 
        /// </summary>
        /// <param name="classSessionDailyLinkService"></param>
        /// <param name="callerService"></param>
        public ClassSessionDayLinkController(IClassSessionDayLinkService classSessionDailyLinkService, ICallerService callerService)
            : base(classSessionDailyLinkService, callerService)
        {
            _classSessionDailyLinkService = classSessionDailyLinkService;
        }
        #endregion
    }
}
