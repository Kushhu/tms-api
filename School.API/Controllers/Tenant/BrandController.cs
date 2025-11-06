// <copyright file="BrandController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>14-10-2024</date>
// <summary>Brand controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Brand controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class BrandController : BaseTenantVmController<Brand, Brand, Filter, Result<Brand>>
    {
        #region 'Initialization'
        /// <summary>
        /// Brand Tenant Service Instance 
        /// </summary>
        protected readonly IBrandService _brandService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the brand controller 
        /// </summary>
        /// <param name="brandService"></param>
        /// <param name="callerService"></param>
        public BrandController(IBrandService brandService, ICallerService callerService)
            : base(brandService, callerService)
        {
            _brandService = brandService;
        }
        #endregion
    }
}
