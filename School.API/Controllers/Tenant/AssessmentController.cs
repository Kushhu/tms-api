// <copyright file="AssessmentController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>22-07-2024</date>
// <summary>Assessment controller</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Class controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class AssessmentController : BaseTenantVmController<Assessment, Assessment, AssessmentFilter, Result<AssessmentResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Assessment Tenant Service Instance 
        /// </summary>
        protected readonly IAssessmentService _assessmentService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the assessment controller 
        /// </summary>
        /// <param name="assessmentService"></param>
        /// <param name="callerService"></param>
        public AssessmentController(IAssessmentService assessmentService, ICallerService callerService)
            : base(assessmentService, callerService)
        {
            _assessmentService = assessmentService;
        }
        #endregion

        /// <summary>
        /// returns list of attendance for specified month 
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("dashboard")]
        public async Task<Response> GetMonthlyAttendance() => await _assessmentService.GetDashboardExams();

    }
}
