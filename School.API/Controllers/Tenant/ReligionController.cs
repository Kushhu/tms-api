// <copyright file="ReligionController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Religion controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Religion controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ReligionController : BaseTenantVmController<Religion, Religion, Filter, Result<Religion>>
    {
        #region 'Initialization'
        /// <summary>
        /// Religion Tenant Service Instance 
        /// </summary>
        protected readonly IReligionService _religionService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the religion controller 
        /// </summary>
        /// <param name="religionService"></param>
        /// <param name="callerService"></param>
        public ReligionController(IReligionService religionService, ICallerService callerService)
            : base(religionService, callerService)
        {
            _religionService = religionService;
        }
        #endregion
    }
}
