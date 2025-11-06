// <copyright file="DegreeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>10-07-2024</date>
// <summary>Degree controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Degree controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class DegreeController : BaseTenantVmController<Degree, Degree, Filter, Result<Degree>>
    {
        #region 'Initialization'
        /// <summary>
        /// Degree Tenant Service Instance 
        /// </summary>
        protected readonly IDegreeService _degreeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Degree controller 
        /// </summary>
        /// <param name="degreeService"></param>
        /// <param name="callerService"></param>
        public DegreeController(IDegreeService degreeService, ICallerService callerService)

            : base(degreeService, callerService)
        {
            _degreeService = degreeService;
        }
        #endregion
    }
}
