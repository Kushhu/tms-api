// <copyright file="CastController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Cast controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Cast controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class CastController : BaseTenantVmController<Cast, Cast, Filter, Result<Cast>>
    {
        #region 'Initialization'
        /// <summary>
        /// Cast Tenant Service Instance 
        /// </summary>
        protected readonly ICastService _castService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the cast controller 
        /// </summary>
        /// <param name="castService"></param>
        /// <param name="callerService"></param>
        public CastController(ICastService castService, ICallerService callerService)
            : base(castService, callerService)
        {
            _castService = castService;
        }
        #endregion
    }
}
