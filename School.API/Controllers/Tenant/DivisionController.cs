// <copyright file="FeeModeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>22-07-2024</date>
// <summary>Division controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Division controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class DivisionController : BaseTenantVmController<Division, Division, Filter, Result<Division>>
    {
        #region 'Initialization'
        /// <summary>
        /// Division Tenant Service Instance 
        /// </summary>
        protected readonly IDivisionService _divisionService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the divivsion controller 
        /// </summary>
        /// <param name="divisionService"></param>
        /// <param name="callerService"></param>
        public DivisionController(IDivisionService divisionService, ICallerService callerService)
            : base(divisionService, callerService)
        {
            _divisionService = divisionService;
        }
        #endregion
    }
}
