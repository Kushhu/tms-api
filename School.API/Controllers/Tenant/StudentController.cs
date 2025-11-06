// <copyright file="StudentController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Student controller</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Constants;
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
    /// Student controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class StudentController : BaseTenantVmController<Student, Student, StudentFilter, Result<Student>>
    {
        #region 'Initialization'
        /// <summary>
        /// Student Tenant Service Instance
        /// </summary>
        protected readonly IStudentService _studentService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student controller
        /// </summary>
        /// <param name="studentService"></param>
        /// <param name="callerService"></param>
        public StudentController(IStudentService studentService, ICallerService callerService)
            : base(studentService, callerService)
        {
            _studentService = studentService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Create new record
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost()]
        [ValidateModelState]
        public async override Task<Response<Result<Student>>> CreateAsync([FromForm] Student model)
        {
            return Succeeded(await _studentService.AddAsync(model), Message.AddSuccess);
        }

        /// <summary>
        /// Update record with image
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPut("{uid}")]
        [ValidateModelState]
        public override async Task<Response<Result<Student>>> UpdateAsync([FromForm] Student model, Guid uid)
        {
            return Succeeded(await _studentService.UpdateAsync(model, uid), Message.UpdateSuccess);
        }

        /// <summary>
        /// Get student detail
        /// </summary>
        /// <param name="studentId"></param>
        [HttpGet("detail/{studentId}")]
        [ValidateModelState]
        public async Task<Response> GetStudentDetail(Guid studentId)
        {
            return await _studentService.GetStudentDetail(studentId);
        }

        /// <summary>
        /// Get ID Card details (either Employee or Student)
        /// </summary>
        /// <param name="id">The ID of the Employee or Student</param>
        /// <param name="type">The type of the ID (either 'employee' or 'student' or 'visitor')</param>
        [HttpGet("id-card/{type}/{id}")]
        [ValidateModelState]
        [AllowAnonymous]
        public async Task<Response> GetIdCardDetail(Guid id, string type)
        {
            return await _studentService.GetIdCardDetails(id, type);
        }


        /// <summary>
        /// Get student that not linked with class
        /// </summary>
        [HttpPost("students")]
        [ValidateModelState]
        public async Task<Response<Result<Student>>> getUnlinkedStudentsWithClass([FromBody] ClassFilter filter)
        {
            return await _studentService.getUnlinkedStudentsWithClass(filter);
        }

        /// <summary>
        /// Get student fee detail
        /// </summary>
        [HttpPost("fees-details")]
        [ValidateModelState]
        public async Task<Response<Result<StudentFeeResult>>> GetStudentFeeDetail([FromBody] StudentFeeFilter filter)
        {
            return await _studentService.GetStudentFeeDetail(filter);
        }

        /// <summary>
        /// Get student list based on school
        /// </summary>
        [HttpPost("school-students")]
        [ValidateModelState]
        public async Task<Response<Result<Student>>> GetBySchoolId([FromBody] UserFilter filter)
        {
            return await _studentService.GetBySchoolId(filter);
        }

        /// <summary>
        /// Get students that are linked with class
        /// </summary>
        [HttpPost("students/linked")]
        [ValidateModelState]
        public async Task<Response<Result<Student>>> getAllLinkedStudents([FromBody] ClassFilter filter)
        {
            return await _studentService.getAllLinkedStudents(filter);
        }

        /// <summary>
        /// Uploads an Excel file and adds valid Student records.
        /// </summary>
        [HttpPost("upload")]
        public async Task<Response<List<Student>>> UploadExcel([FromBody] List<StudentExcelInputVm> data)
        {
            return await _studentService.ProcessStudentExcelFileAsync(data);
        }

        /// <summary>
        /// Get student class detail
        /// </summary>
        /// <param name="id"></param>
        [HttpGet("class/{id}")]
        [ValidateModelState]
        public async Task<Response<Result<StudentClassDetailResult>>> GetStudentClassDetail(Guid id)
        {
            return await _studentService.GetStudentClassDetail(id);
        }

        /// <summary>
        /// Get perticular students class subjects
        /// </summary>
        [HttpPost("subject")]
        [ValidateModelState]
        public async Task<Response<Result<StudentSubjectResult>>> GetStudentSubjects([FromBody] ClassFilter filter)
        {
            return await _studentService.GetStudentSubjects(filter);
        }
        #endregion
    }
}