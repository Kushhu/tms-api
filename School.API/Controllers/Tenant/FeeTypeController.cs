// <copyright file="FeeTypeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>15-07-2024</date>
// <summary>Fee type controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Fee type controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class FeeTypeController : BaseTenantVmController<FeeType, FeeType, Filter, Result<FeeType>>
    {
        #region 'Initialization'
        /// <summary>
        /// Fee Type Tenant Service Instance 
        /// </summary>
        protected readonly IFeeTypeService _feeTypeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the fee type controller 
        /// </summary>
        /// <param name="feeTypeService"></param>
        /// <param name="callerService"></param>
        public FeeTypeController(IFeeTypeService feeTypeService, ICallerService callerService)
            : base(feeTypeService, callerService)
        {
            _feeTypeService = feeTypeService;
        }
        #endregion
    }
}
