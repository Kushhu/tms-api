// <copyright file="ClassShiftController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Class shift controller</summary>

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
    /// Class shift controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassShiftController : BaseTenantVmController<ClassShift, ClassShiftVm, ClassFilter, Result<ClassShiftResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Shift Tenant Service Instance 
        /// </summary>
        protected readonly IClassShiftService _classShiftService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class shift controller 
        /// </summary>
        /// <param name="classShiftService"></param>
        /// <param name="callerService"></param>
        public ClassShiftController(IClassShiftService classShiftService, ICallerService callerService)
            : base(classShiftService, callerService)
        {
            _classShiftService = classShiftService;
        }
        #endregion
    }
}
