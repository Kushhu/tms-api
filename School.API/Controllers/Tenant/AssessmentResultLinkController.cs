// <copyright file="AssessmentResultLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>09-08-2024</date>
// <summary>Assessment result link controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Assessment result controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class AssessmentResultLinkController : BaseTenantVmController<AssessmentResultLink, AssessmentResultLinkVm, AssessmentFilter, Result<AssessmentResultLinkResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Assessment Result Tenant Service Instance 
        /// </summary>
        protected readonly IAssessmentResultLinkService _assessmentResultLinkService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the assessment result controller 
        /// </summary>
        /// <param name="assessmentResultLinkService"></param>
        /// <param name="callerService"></param>
        public AssessmentResultLinkController(IAssessmentResultLinkService assessmentResultLinkService, ICallerService callerService)
            : base(assessmentResultLinkService, callerService)
        {
            _assessmentResultLinkService = assessmentResultLinkService;
        }
        #endregion
    }
}
