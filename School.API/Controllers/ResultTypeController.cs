// <copyright file="ResultTypeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerakl</author>
// <date>25-11-2024</date>
// <summary>result type controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// result type controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ResultTypeController : BaseTenantVmController<ResultType, ResultType,Filter,Result<ResultType>>
    {
        #region 'Initialization'
        /// <summary>
        /// Job Type Tenant Service Instance 
        /// </summary>
        protected readonly IResultTypeService _resultTypeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Job Type controller 
        /// </summary>
        /// <param name="resultTypeService"></param>
        /// <param name="callerService"></param>
        public ResultTypeController(IResultTypeService resultTypeService, ICallerService callerService)
            : base(resultTypeService, callerService)
        {
            _resultTypeService = resultTypeService;
        }
        #endregion
    }
}
