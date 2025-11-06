// <copyright file="MediumController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>18-06-2024</date>
// <summary>Medium controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Medium controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MediumController : BaseTenantVmController<Medium, Medium, Filter, Result<Medium>>
    {
        #region 'Initialization'
        /// <summary>
        /// Medium Tenant Service Instance 
        /// </summary>
        protected readonly IMediumService _mediumService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the medium controller 
        /// </summary>
        /// <param name="mediumService"></param>
        /// <param name="callerService"></param>
        public MediumController(IMediumService mediumService, ICallerService callerService)
            : base(mediumService, callerService)
        {
            _mediumService = mediumService;
        }
        #endregion
    }
}
