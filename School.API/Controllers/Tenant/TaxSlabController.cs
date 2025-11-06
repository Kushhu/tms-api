// <copyright file="TaxSlabController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>08-09-2024</date>
// <summary>tax slabs controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Tax Slabs controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class TaxSlabController : BaseTenantVmController<TaxSlabs, TaxSlabs, Filter, Result<TaxSlabs>>
    {
        #region 'Initialization'
        /// <summary>
        /// tax slabs Tenant Service Instance 
        /// </summary>
        protected readonly ITaxSlabService _taxSlabService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the tax slabs controller 
        /// </summary>
        /// <param name="taxSlabService"></param>
        /// <param name="callerService"></param>
        public TaxSlabController(ITaxSlabService taxSlabService, ICallerService callerService) 
            : base(taxSlabService, callerService)
        {
            _taxSlabService = taxSlabService;
        }
        #endregion
    }
}
