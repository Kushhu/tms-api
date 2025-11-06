// <copyright file="ActionController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Action controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Action controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ActionController : BaseTenantVmController<Data.Entities.Action, Data.Entities.Action, Filter, Result<Data.Entities.Action>>
    {
        #region 'Initialization'
        /// <summary>
        /// Action Tenant Service Instance 
        /// </summary>
        protected readonly IActionService _actionService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the action controller 
        /// </summary>
        /// <param name="actionService"></param>
        /// <param name="callerService"></param>
        public ActionController(IActionService actionService, ICallerService callerService)
            : base(actionService, callerService)
        {
            _actionService = actionService;
        }
        #endregion
    }
}
