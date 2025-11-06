// <copyright file="SchoolBiometricController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>24-01-2025</date>
// <summary>SchoolBiometric controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Implementation;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant

{    /// <summary>
     /// SchoolBiometric controller
     /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class SchoolBiometricController : BaseTenantVmController<SchoolBiometric, SchoolBiometric, Filter, Result<SchoolBiometric>>
    {
        #region 'Initialization'
        /// <summary>
        /// SchoolBiometric Tenant Service Instance 
        /// </summary>
        protected readonly ISchoolBiometricService _schoolBiometricService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the schoolBiometric controller 
        /// </summary>
        /// <param name="schoolBiometricService"></param>
        /// <param name="callerService"></param>
        public SchoolBiometricController(ISchoolBiometricService schoolBiometricService, ICallerService callerService)
            : base(schoolBiometricService, callerService)
        {
            _schoolBiometricService = schoolBiometricService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Employee Bank Detail 
        /// </summary>
        /// <param name="schoolId"></param>
        [HttpGet("{schoolId}")]
        [ValidateModelState]
        public async Task<Response<SchoolBiometric>> GetBiometricDetailById(Guid schoolId)
        {
            return await _schoolBiometricService.GetBiometricDetailById(schoolId);
        }
        #endregion
    }
}
