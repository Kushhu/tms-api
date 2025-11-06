// <copyright file="ClassFeeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class fee controller</summary>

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
    /// Class fee controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassFeeController : BaseTenantVmController<ClassFee, ClassFeeVm, ClassFilter, Result<ClassFeeResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Fee Tenant Service Instance 
        /// </summary>
        protected readonly IClassFeeService _classFeeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class fee controller 
        /// </summary>
        /// <param name="classFeeService"></param>
        /// <param name="callerService"></param>
        public ClassFeeController(IClassFeeService classFeeService, ICallerService callerService)
            : base(classFeeService, callerService)
        {
            _classFeeService = classFeeService;
        }
        #endregion
    }
}
