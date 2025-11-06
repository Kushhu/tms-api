// <copyright file="ExamReportController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>1-12-2024</date>
// <summary>Exam report controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Filters;
using School.Data.Responses;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Implementation of the Exam Dashboard Service
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ExamReportController : Controller
    {
        #region 'Initialization'
        /// <summary>
        /// Exam Dashboard Service Instance 
        /// </summary>
        protected readonly IExamReportService _examReportService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the exam report controller 
        /// </summary>
        /// <param name="examReportService"></param>
        public ExamReportController(IExamReportService examReportService)
        {
            _examReportService = examReportService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get exam attendance
        /// </summary>
        [HttpPost("exam")]
        [ValidateModelState]
        public async Task<Response> GetExamAttendance([FromBody] ExamReportFilter filter)
        {
            return await _examReportService.GetExamReport(filter);
        }
        #endregion
    }
}
