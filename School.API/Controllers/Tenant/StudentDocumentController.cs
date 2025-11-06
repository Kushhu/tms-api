// <copyright file="StudentDocumentController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-06-2024</date>
// <summary>Student document controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Student document controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class StudentDocumentController : BaseTenantVmController<StudentDocument, StudentDocument, Filter, Result<StudentDocument>>
    {
        #region 'Initialization'
        /// <summary>
        /// Student Document Tenant Service Instance 
        /// </summary>
        protected readonly IStudentDocumentService _studentDocumentService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student document controller 
        /// </summary>
        /// <param name="studentDocumentService"></param>
        /// <param name="callerService"></param>
        public StudentDocumentController(IStudentDocumentService studentDocumentService, ICallerService callerService)
            : base(studentDocumentService, callerService)
        {
            _studentDocumentService = studentDocumentService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Student Document 
        /// </summary>
        /// <param name="studentId"></param>
        [HttpGet("{studentId}")]
        [ValidateModelState]
        public async Task<Response<StudentDocument>> GetDocumentById(Guid studentId)
        {
            return await _studentDocumentService.GetDocumentById(studentId);
        }

        /// <summary>
        /// Create new record
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost()]
        [ValidateModelState]
        public async override Task<Response<Result<StudentDocument>>> CreateAsync([FromForm] StudentDocument model)
        {
            return Succeeded(await _studentDocumentService.AddAsync(model), Message.AddSuccess);
        }
        
        ///<summary>
        /// Update existing document form
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPut("{uid}")]
        [ValidateModelState]
        public async override Task<Response<Result<StudentDocument>>> UpdateAsync([FromForm] StudentDocument model,Guid uid)
        {
            return Succeeded(await _studentDocumentService.UpdateAsync(model,uid), Message.UpdateSuccess);
        }
        #endregion

    }
}
