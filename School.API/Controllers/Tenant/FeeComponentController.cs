// <copyright file="FeeComponentController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Fee Component Controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Fee component controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class FeeComponentController : BaseTenantVmController<FeeComponent, FeeComponent, Filter, Result<FeeComponent>>
    {
        #region 'Initialization'
        /// <summary>
        /// Fee Component Tenant Service Instance 
        /// </summary>
        protected readonly IFeeComponentService _feeComponentService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the fee component controller 
        /// </summary>
        /// <param name="feeComponentService"></param>
        /// <param name="callerService"></param>
        public FeeComponentController(IFeeComponentService feeComponentService, ICallerService callerService)
            : base(feeComponentService, callerService)
        {
            _feeComponentService = feeComponentService;
        }
        #endregion
    }
}
