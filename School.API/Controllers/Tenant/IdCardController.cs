// <copyright file="IdCardController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>24-01-2025</date>
// <summary>IdCard controller</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant

{ /// <summary>
  /// Idcard controller
  /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class IdCardController :Controller
    {
        #region 'Initialization'
        /// <summary>
        /// Student Tenant Service Instance
        /// </summary>
        protected readonly IStudentService _studentService;
        
        /// <summary>
        /// Visitor Tenant Service Instance
        /// </summary>
        protected readonly IVisitorBookService _visitorService;

        #endregion


        #region 'Constructor'
        /// <summary>
        /// Constructor of the student controller
        /// </summary>
        /// <param name="studentService"></param>
        /// <param name="visitorBookService"></param>
        /// <param name="callerService"></param>
        public IdCardController(IStudentService studentService, ICallerService callerService,IVisitorBookService visitorBookService)
           
        {
            _studentService = studentService;
            _visitorService = visitorBookService;
        }

        /// <summary>
        /// Get ID Card details (either Employee or Student)
        /// </summary>
        /// <param name="id">The ID of the Employee or Student</param>
        /// <param name="type">The type of the ID (either 'employee' or 'student' or 'visitor')</param>
        [HttpGet("{type}/{id}")]
        [ValidateModelState]
        [AllowAnonymous]
        public async Task<Response> GetIdCardDetail(Guid id, string type)
        {
            return await _studentService.GetIdCardDetails(id, type);
        }

        /// <summary>
        /// Get All Student Id Card detail
        /// </summary>
        [HttpPost("all-students")]
        [ValidateModelState]
        public async Task<Response> getAllStudentIdCardDetails([FromBody] Filter filter)
        {
            return await _studentService.getAllStudentIdCardDetails(filter);
        }

        /// <summary>
        /// Get All Employee Id Card detail
        /// </summary>
        [HttpPost("all-employees")]
        [ValidateModelState]
        public async Task<Response> getAllEmployeeIdCardDetails([FromBody] Filter filter)
        {
            return await _studentService.getAllEmployeeIdCardDetails(filter);
        }

        /// <summary>
        /// Get All Visitors Id Card detail
        /// </summary>
        [HttpPost("all-visitors")]
        [ValidateModelState]
        public async Task<Response> getAllVisitorIdCardDetails([FromBody] Filter filter)
        {
            return await _studentService.getAllVisitorIdCardDetails(filter);
        }

        #endregion

    }
}
