// <copyright file="SchoolSettingsController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>05-04-2025</date>
// <summary>School Settings controller</summary>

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
    /// School Settings controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class SchoolSettingsController : BaseTenantVmController<SchoolSettings, SchoolSettingsVm, Filter, Result<SchoolSettings>>
    {
        #region 'Initialization'
        /// <summary>
        /// School Settings Service Instance 
        /// </summary>
        protected readonly ISchoolSettingsService _schoolSettingsService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the school settings controller 
        /// </summary>
        /// <param name="schoolSettingsService"></param>
        /// <param name="callerService"></param>
        public SchoolSettingsController(ISchoolSettingsService schoolSettingsService, ICallerService callerService)
            : base(schoolSettingsService, callerService)
        {
            _schoolSettingsService = schoolSettingsService;
        }
        #endregion

        #region 
        /// <summary>
        /// Get all school settings
        /// </summary>
        [HttpPost("upsert")]
        public async Task<Response<SchoolSettings>> UpsertSetting([FromBody] SchoolSettingsVm vm)
        {
            return Succeeded(await _schoolSettingsService.HandleSchoolSettingsAsync(vm));
        }

        /// <summary>
        /// Create or update school settings
        /// </summary>
        [HttpGet("get")]
        public async Task<Response<Result<SchoolSettingsVm>>> Get()
        {

            return Succeeded(await _schoolSettingsService.GetAllSchoolSettingsAsync());
        }
        #endregion
    }
}
