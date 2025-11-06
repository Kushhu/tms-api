// <copyright file="FeeModeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>15-07-2024</date>
// <summary>Fee mode controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Fee mode controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class FeeModeController : BaseTenantVmController<FeeMode, FeeMode, Filter, Result<FeeMode>>
    {
        #region 'Initialization'
        /// <summary>
        /// Fee Mode Tenant Service Instance 
        /// </summary>
        protected readonly IFeeModeService _feeModeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the fee mode controller 
        /// </summary>
        /// <param name="feeModeService"></param>
        /// <param name="callerService"></param>
        public FeeModeController(IFeeModeService feeModeService, ICallerService callerService)
            : base(feeModeService, callerService)
        {
            _feeModeService = feeModeService;
        }
        #endregion
    }
}
