// <copyright file="ClassFeeStructureController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class fee structure controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Class fee structure controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassFeeStructureController : BaseTenantVmController<ClassFeeStructure, ClassFeeStructure, Filter, Result<ClassFeeStructure>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Fee Structure Tenant Service Instance 
        /// </summary>
        protected readonly IClassFeeStructureService _classFeeStructureService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class fee structure controller 
        /// </summary>
        /// <param name="classFeeStructureService"></param>
        /// <param name="callerService"></param>
        public ClassFeeStructureController(IClassFeeStructureService classFeeStructureService, ICallerService callerService)
            : base(classFeeStructureService, callerService)
        {
            _classFeeStructureService = classFeeStructureService;
        }
        #endregion
    }
}
