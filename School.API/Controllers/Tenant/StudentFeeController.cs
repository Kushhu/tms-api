// <copyright file="StudentFeeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Student fee controller</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Student fee controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class StudentFeeController : BaseTenantVmController<StudentFee, StudentFee, Filter, Result<StudentFeeResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Student Fee Tenant Service Instance 
        /// </summary>
        protected readonly IStudentFeeService _studentFeeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student fee controller 
        /// </summary>
        /// <param name="studentFeeService"></param>
        /// <param name="callerService"></param>
        public StudentFeeController(IStudentFeeService studentFeeService, ICallerService callerService)
            : base(studentFeeService, callerService)
        {
            _studentFeeService = studentFeeService;
        }
        #endregion

        
        /// <summary>
        /// Gets dashboard student fees 
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("dashboard")]
        public async Task<Response> GetDashboardFees([FromBody] ClassFilter filter) => await _studentFeeService.GetDashboardFees(filter);

        /// <summary>
        /// Get student fee pdf  
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        [Authorize]
        [HttpGet("{uid}/pdf")]
        public async Task<IActionResult> StudentFeePdf(Guid uid) => await _studentFeeService.StudentFeePdf(uid);

    }
}
