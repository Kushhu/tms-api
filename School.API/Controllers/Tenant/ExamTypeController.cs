// <copyright file="ExamTypeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>31-03-2025</date>
// <summary>Exam Type controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Exam Type controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ExamTypeController : BaseTenantVmController<ExamType, ExamType, Filter, Result<ExamType>>
    {
        #region 'Initialization'
        /// <summary>
        /// Exam Type Tenant Service Instance 
        /// </summary>
        protected readonly IExamTypeService _examTypeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the exam type controller 
        /// </summary>
        /// <param name="examTypeService"></param>
        /// <param name="callerService"></param>
        public ExamTypeController(IExamTypeService examTypeService, ICallerService callerService)
            : base(examTypeService, callerService)
        {
            _examTypeService = examTypeService;
        }
        #endregion
    }
}
