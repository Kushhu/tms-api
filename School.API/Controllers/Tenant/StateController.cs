// <copyright file="StateController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>State controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// State controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class StateController : BaseTenantVmController<State, State, Filter, Result<State>>
    {
        #region 'Initialization'
        /// <summary>
        /// State Tenant Service Instance 
        /// </summary>
        protected readonly IStateService _stateService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the State controller 
        /// </summary>
        /// <param name="stateService"></param>
        /// <param name="callerService"></param>
        public StateController(IStateService stateService, ICallerService callerService)
            : base(stateService, callerService)
        {
            _stateService = stateService;
        }
        #endregion
    }
}
