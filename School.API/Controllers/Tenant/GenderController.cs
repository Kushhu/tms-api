// <copyright file="GenderController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>04-07-2024</date>
// <summary>Gender controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Gender controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class GenderController : BaseTenantVmController<Gender, Gender, Filter, Result<Gender>>
    {
        #region 'Initialization'
        /// <summary>
        /// Gender Tenant Service Instance 
        /// </summary>
        protected readonly IGenderService _genderService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Gender controller 
        /// </summary>
        /// <param name="genderService"></param>
        /// <param name="callerService"></param>
        public GenderController(IGenderService genderService, ICallerService callerService)
            : base(genderService, callerService)
        {
            _genderService = genderService;
        }
        #endregion
    }
}
