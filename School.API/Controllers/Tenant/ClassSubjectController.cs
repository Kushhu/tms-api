// <copyright file="ClassSubjectController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class subject controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Class subject controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassSubjectController : BaseTenantVmController<ClassSubject, ClassSubjectVm, ClassFilter, Result<ClassSubjectResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Subject Tenant Service Instance 
        /// </summary>
        protected readonly IClassSubjectService _classSubjectService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class subject controller 
        /// </summary>
        /// <param name="classSubjectService"></param>
        /// <param name="callerService"></param>
        public ClassSubjectController(IClassSubjectService classSubjectService, ICallerService callerService)
            : base(classSubjectService, callerService)
        {
            _classSubjectService = classSubjectService;
        }
        #endregion
    }
}
