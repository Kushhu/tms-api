// <copyright file="StudentController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Student guardian controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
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
    public class StudentGuardianController : BaseTenantVmController<StudentGuardian, StudentGuardian, Filter, Result<StudentGuardian>>
    {
        #region 'Initialization'
        /// <summary>
        /// Student Guardian Tenant Service Instance 
        /// </summary>
        protected readonly IStudentGuardianService _studentGuardianService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student guardian controller 
        /// </summary>
        /// <param name="studentGuardianService"></param>
        /// <param name="callerService"></param>
        public StudentGuardianController(IStudentGuardianService studentGuardianService, ICallerService callerService)
            : base(studentGuardianService, callerService)
        {
            _studentGuardianService = studentGuardianService;
        }
        #endregion
    }
}
