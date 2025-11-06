// <copyright file="CityController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>City controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// City controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class CityController : BaseTenantVmController<City, City, Filter, Result<City>>
    {
        #region 'Initialization'
        /// <summary>
        /// City Tenant Service Instance 
        /// </summary>
        protected readonly ICityService _cityService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the city controller 
        /// </summary>
        /// <param name="cityService"></param>
        /// <param name="callerService"></param>
        public CityController(ICityService cityService, ICallerService callerService)
            : base(cityService, callerService)
        {
            _cityService = cityService;
        }
        #endregion
    }
}
