// <copyright file="ClassStudentLinkHistoryController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class student link history controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Class student link history controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassStudentLinkHistoryController : BaseTenantVmController<ClassStudentLinkHistory, ClassStudentLinkHistory, Filter, Result<ClassStudentLinkHistory>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Student Link History Tenant Service Instance 
        /// </summary>
        protected readonly IClassStudentLinkHistoryService _classStudentLinkHistoryService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class student link history controller 
        /// </summary>
        /// <param name="classStudentLinkHistoryService"></param>
        /// <param name="callerService"></param>
        public ClassStudentLinkHistoryController(IClassStudentLinkHistoryService classStudentLinkHistoryService, ICallerService callerService)
            : base(classStudentLinkHistoryService, callerService)
        {
            _classStudentLinkHistoryService = classStudentLinkHistoryService;
        }
        #endregion
    }
}
