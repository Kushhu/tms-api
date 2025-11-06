// <copyright file="ClassSessionController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class session controller</summary>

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
    /// Class session controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassSessionController : BaseTenantVmController<ClassSession, ClassSessionVm, ClassFilter, Result<ClassSessionResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Session Tenant Service Instance 
        /// </summary>
        protected readonly IClassSessionService _classSessionService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class session controller 
        /// </summary>
        /// <param name="classSessionService"></param>
        /// <param name="callerService"></param>
        public ClassSessionController(IClassSessionService classSessionService, ICallerService callerService)
            : base(classSessionService, callerService)
        {
            _classSessionService = classSessionService;
        }
        #endregion

        /// <summary>
        /// collects all required info and returns it
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpPost("all/sessions")]
        public async Task<Response<Result<SessionCardResult>>> GetAllClassSessions([FromBody] ClassFilter filter) => await _classSessionService.GetAllClassSessions(filter);

    }
}
