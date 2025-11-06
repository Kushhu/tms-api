// <copyright file="ExamGradeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>31-03-2025</date>
// <summary>Exam Grade controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Exam grade controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ExamGradeController : BaseTenantVmController<ExamGrade, ExamGrade, Filter, Result<ExamGrade>>
    {
        #region 'Initialization'
        /// <summary>
        /// Exma Grade Tenant Service Instance 
        /// </summary>
        protected readonly IExamGradeService _examGradeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the exam grade controller 
        /// </summary>
        /// <param name="examGradeService"></param>
        /// <param name="callerService"></param>
        public ExamGradeController(IExamGradeService examGradeService, ICallerService callerService)
            : base(examGradeService, callerService)
        {
            _examGradeService = examGradeService;
        }
        #endregion
    }
}
