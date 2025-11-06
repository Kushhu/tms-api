// <copyright file="BloodGroupController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>BloodGroup controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Blood Group controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class BloodGroupController : BaseTenantVmController<BloodGroup, BloodGroup, Filter, Result<BloodGroup>>
    {
        #region 'Initialization'
        /// <summary>
        /// BloodGroup Tenant Service Instance 
        /// </summary>
        protected readonly IBloodGroupService _bloodGroupService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the blood group controller 
        /// </summary>
        /// <param name="bloodGroupService"></param>
        /// <param name="callerService"></param>
        public BloodGroupController(IBloodGroupService bloodGroupService, ICallerService callerService)
            : base(bloodGroupService, callerService)
        {
            _bloodGroupService = bloodGroupService;
        }
        #endregion
    }
}
