// <copyright file="ClassStudentLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class student link controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Class student link controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassStudentLinkController : BaseTenantVmController<ClassStudentLink, ClassStudentLink, Filter, Result<ClassStudentLink>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Student Link Tenant Service Instance 
        /// </summary>
        protected readonly IClassStudentLinkService _classStudentLinkService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class student link controller 
        /// </summary>
        /// <param name="classStudentLinkService"></param>
        /// <param name="callerService"></param>
        public ClassStudentLinkController(IClassStudentLinkService classStudentLinkService, ICallerService callerService)
            : base(classStudentLinkService, callerService)
        {
            _classStudentLinkService = classStudentLinkService;
        }
        #endregion

    }
}
