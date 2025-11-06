// <copyright file="ResignationApplicationController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>28-10-2024</date>
// <summary>Resignation controller</summary>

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
    /// Resignation controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ResignationApplicationController : BaseTenantVmController<ResignationApplication, ResignationApplication, Filter, Result<ResignationResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Resignation Tenant Service Instance 
        /// </summary>
        protected readonly IResignationApplicationService _resignationApplicationService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the resignation controller 
        /// </summary>
        /// <param name="resignationApplicationService"></param>
        /// <param name="callerService"></param>
        public ResignationApplicationController(IResignationApplicationService resignationApplicationService, ICallerService callerService)
            : base(resignationApplicationService, callerService)
        {
            _resignationApplicationService = resignationApplicationService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Resignation data
        /// </summary>
        [HttpGet("preview")]
        [ValidateModelState]
        public async Task<Response<ResignationApplication>> GetResignationPreview()
        {
            return await _resignationApplicationService.GetResignationPreview();
        }

        /// <summary>
        /// Update status of resignation application
        /// </summary>
        /// <param name="resignation"></param>
        /// <returns></returns>
        [HttpPost("status")]
        [ValidateModelState]
        public async Task<Response<ResignationApplication>> ChangeStatus([FromBody] ResignationApplication resignation)
        {
            return await _resignationApplicationService.ChangeStatus(resignation);
        }

        #endregion
    }
}
