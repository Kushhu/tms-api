// <copyright file="MasterClassController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Master class controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Master class controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MasterClassController : BaseTenantVmController<MasterClass, MasterClass, Filter, Result<MasterClass>>
    {
        #region 'Initialization'
        /// <summary>
        /// Master Class Tenant Service Instance 
        /// </summary>
        protected readonly IMasterClassService _masterClassService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the master class controller 
        /// </summary>
        /// <param name="masterClassService"></param>
        /// <param name="callerService"></param>
        public MasterClassController(IMasterClassService masterClassService, ICallerService callerService)
            : base(masterClassService, callerService)
        {
            _masterClassService = masterClassService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get student list based on class id 
        /// </summary>
        /// <param name="classId"></param>
        [HttpGet("{classId}/students")]
        [ValidateModelState]
        public async Task<Response<List<Student>>> GetStudenstById(Guid classId)
        {
            return await _masterClassService.GetStudenstById(classId);
        }
        #endregion
    }
}
