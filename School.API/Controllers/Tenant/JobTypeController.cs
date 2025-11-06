// <copyright file="JobTypeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-07-2024</date>
// <summary>Job type controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Job type controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class JobTypeController : BaseTenantVmController<JobType, JobType, Filter, Result<JobType>>
    {
        #region 'Initialization'
        /// <summary>
        /// Job Type Tenant Service Instance 
        /// </summary>
        protected readonly IJobTypeService _jobTypeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Job Type controller 
        /// </summary>
        /// <param name="jobTypeService"></param>
        /// <param name="callerService"></param>
        public JobTypeController(IJobTypeService jobTypeService, ICallerService callerService)
            : base(jobTypeService, callerService)
        {
            _jobTypeService = jobTypeService;
        }
        #endregion
    }
}
