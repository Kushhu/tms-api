// <copyright file="ClassShiftLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-06-2024</date>
// <summary>Class shift link controller</summary>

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
    public class ClassShiftLinkController : BaseTenantVmController<ClassShiftLink, ClassShiftLink, Filter, Result<ClassShiftLink>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Subject Tenant Service Instance 
        /// </summary>
        protected readonly IClassShiftLinkService _classShiftLinkService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class subject controller 
        /// </summary>
        /// <param name="classShiftLinkService"></param>
        /// <param name="callerService"></param>
        public ClassShiftLinkController(IClassShiftLinkService classShiftLinkService, ICallerService callerService)
            : base(classShiftLinkService, callerService)
        {
            _classShiftLinkService = classShiftLinkService;
        }
        #endregion
    }
}
