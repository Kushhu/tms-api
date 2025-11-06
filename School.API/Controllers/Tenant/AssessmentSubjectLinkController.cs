// <copyright file="AssessmentSubjectLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>22-07-2024</date>
// <summary>Assessment subject controller</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Assessment subject controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class AssessmentSubjectLinkController : BaseTenantVmController<AssessmentSubjectLink, AssessmentSubjectVm, AssessmentFilter, Result<AssessmentSubjectResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Tenant Service Instance 
        /// </summary>
        protected readonly IAssessmentSubjectLinkService _assessmentSubjectService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the assessment subject controller 
        /// </summary>
        /// <param name="assessmentSubjectService"></param>
        /// <param name="callerService"></param>
        public AssessmentSubjectLinkController(IAssessmentSubjectLinkService assessmentSubjectService, ICallerService callerService)
            : base(assessmentSubjectService, callerService)
        {
            _assessmentSubjectService = assessmentSubjectService;
        }
        #endregion


        /// <summary>
        /// Mobile use
        /// retrives subject with details by assesment id
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("assesment/{uid}")]
        public async Task<Response<IQueryable<AssessmentSubjectDetailResult>>> GetSubjectsById(Guid uid) => await _assessmentSubjectService.GetSubjectDetails(uid);
    }
}
