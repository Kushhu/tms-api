// <copyright file="PolicyController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-09-2024</date>
// <summary>Policy controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Policy controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class PolicyController : BaseTenantVmController<Policies, Policies, Filter, Result<Policies>>
    {
        #region 'Initialization'
        /// <summary>
        /// Policy Tenant Service Instance 
        /// </summary>
        protected readonly IPolicyService _policyService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the policy controller 
        /// </summary>
        /// <param name="policyService"></param>
        /// <param name="callerService"></param>
        public PolicyController(IPolicyService policyService, ICallerService callerService)
            : base(policyService, callerService)
        {
            _policyService = policyService;
        }
        #endregion
    }
}
