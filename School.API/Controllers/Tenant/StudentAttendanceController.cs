// <copyright file="StudentAttendanceController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-02-2025</date>
// <summary>Student attendance controller</summary>

using KW.FaceAuth.Models;
using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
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
    /// Student Attendance controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class StudentAttendanceController : BaseTenantVmController<StudentAttendance, StudentAttendance, StudentAttendanceFilter, Result<StudentAttendance>>
    {
        #region 'Initialization'
        /// <summary>
        /// Student Attendance Tenant Service Instance 
        /// </summary>
        protected readonly IStudentAttendanceService _studentAttendanceService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student attendance controller 
        /// </summary>
        /// <param name="studentAttendaceService"></param>
        /// <param name="callerService"></param>
        public StudentAttendanceController(IStudentAttendanceService studentAttendaceService, ICallerService callerService)
            : base(studentAttendaceService, callerService)
        {
            _studentAttendanceService = studentAttendaceService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Create new record with image
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("Student-Recognition")]
        [ValidateModelState]
        public async Task<Response<StudentFaceDetactionResult>> StudentRecognition([FromBody] FaceRecognitionRequest model)
        {
            return await _studentAttendanceService.StudentRecognition(model);
        }

        #endregion

    }
}
