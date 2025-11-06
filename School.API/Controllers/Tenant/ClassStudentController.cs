// <copyright file="ClassStudentController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-07-2024</date>
// <summary>Class student controller</summary>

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
    /// Class student controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassStudentController : BaseTenantVmController<ClassStudent, ClassStudentVm, ClassFilter, Result<ClassStudentResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Student Tenant Service Instance 
        /// </summary>
        protected readonly IClassStudentService _classStudentService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class student controller 
        /// </summary>
        /// <param name="classStudentService"></param>
        /// <param name="callerService"></param>
        public ClassStudentController(IClassStudentService classStudentService, ICallerService callerService)
            : base(classStudentService, callerService)
        {
            _classStudentService = classStudentService;
        }
        #endregion

        /// <summary>
        /// returns current month attendance summery
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("available/class")]
        public async Task<Response<IQueryable<ClassDetailResult>>> GetDashboardAttendance() => await _classStudentService.GetAssociatedClassDetails();

    }
}
