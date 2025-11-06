// <copyright file="StudentEducationController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Student education controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Student education controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class StudentEducationController : BaseTenantVmController<StudentEducation, StudentEducation, Filter, Result<StudentEducation>>
    {
        #region 'Initialization'
        /// <summary>
        /// Student Education Tenant Service Instance 
        /// </summary>
        protected readonly IStudentEducationService _studentEducationService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student education controller 
        /// </summary>
        /// <param name="studentEducationService"></param>
        /// <param name="callerService"></param>
        public StudentEducationController(IStudentEducationService studentEducationService, ICallerService callerService)
            : base(studentEducationService, callerService)
        {
            _studentEducationService = studentEducationService;
        }
        #endregion
    }
}
