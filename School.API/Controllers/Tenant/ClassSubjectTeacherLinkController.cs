// <copyright file="ClassSubjectTeacherLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class subject teacher link controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Class subject teacher link controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassSubjectTeacherLinkController : BaseTenantVmController<ClassSubjectTeacherLink, ClassSubjectTeacherLink, Filter, Result<ClassSubjectTeacherLink>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Subject Teacher Link Tenant Service Instance 
        /// </summary>
        protected readonly IClassSubjectTeacherLinkService _classSubjectTeacherLinkService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class subject teacher link controller 
        /// </summary>
        /// <param name="classSubjectTeacherLinkService"></param>
        /// <param name="callerService"></param>
        public ClassSubjectTeacherLinkController(IClassSubjectTeacherLinkService classSubjectTeacherLinkService, ICallerService callerService)
            : base(classSubjectTeacherLinkService, callerService)
        {
            _classSubjectTeacherLinkService = classSubjectTeacherLinkService;
        }
        #endregion
    }
}
