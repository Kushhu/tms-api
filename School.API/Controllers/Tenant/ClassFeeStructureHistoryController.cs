// <copyright file="ClassFeeStructureHistoryController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class fee structure history controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Class fee structure history controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassFeeStructureHistoryController : BaseTenantVmController<ClassFeeStructureHistory, ClassFeeStructureHistory, Filter, Result<ClassFeeStructureHistory>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Fee Structure History Tenant Service Instance 
        /// </summary>
        protected readonly IClassFeeStructureHistoryService _classFeeStructureHistryService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class fee structure history controller 
        /// </summary>
        /// <param name="classFeeStructureHistoryService"></param>
        /// <param name="callerService"></param>
        public ClassFeeStructureHistoryController(IClassFeeStructureHistoryService classFeeStructureHistoryService, ICallerService callerService)
            : base(classFeeStructureHistoryService, callerService)
        {
            _classFeeStructureHistryService = classFeeStructureHistoryService;
        }
        #endregion
    }
}
