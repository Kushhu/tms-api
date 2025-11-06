// <copyright file="ClassController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Class controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Implementation;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Class controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ClassController : BaseTenantVmController<Class, Class, ClassListFilter, Result<Class>>
    {
        #region 'Initialization'
        /// <summary>
        /// Class Tenant Service Instance 
        /// </summary>
        protected readonly IClassService _classService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class controller 
        /// </summary>
        /// <param name="classService"></param>
        /// <param name="callerService"></param>
        public ClassController(IClassService classService, ICallerService callerService)
            : base(classService, callerService)
        {
            _classService = classService;
        }
        #endregion

        /// <summary>
        /// Get list of class shift section combination
        /// </summary>
        [HttpGet("class-shift-sections/{educationYearId}")]
        [ValidateModelState]
        public async Task<Response<ClassSelectResult>> GetClassShiftSectionCombinations(Guid educationYearId)
        {
            return await _classService.GetClassShiftSectionCombinations(educationYearId);
        }
    }
}
