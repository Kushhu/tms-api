// <copyright file="IdCardTemplateController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>11-03-2025</date>
// <summary>IdCardTemplate controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;
using School.API.Filters;
using School.Data.Responses;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// ID Card Template controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class IdCardTemplateController : BaseTenantVmController<IdCardTemplate, IdCardTemplate, Filter, Result<IdCardTemplate>>
    {
        #region 'Initialization'
        /// <summary>
        /// ID Card Template Service Instance
        /// </summary>
        protected readonly IIdCardTemplateService _idCardTemplateService;
      
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor for ID Card Template Controller
        /// </summary>
        /// <param name="idCardTemplateService"></param>
        /// <param name="callerService"></param>
        public IdCardTemplateController(IIdCardTemplateService idCardTemplateService, ICallerService callerService)
            : base(idCardTemplateService, callerService)
        {
            _idCardTemplateService = idCardTemplateService;
        }
        #endregion

        #region 'GetFileContent'
        /// <summary>
        /// Get the content of the ID Card Template file
        /// </summary>
        /// <returns>File content as a string</returns>
        [HttpPost("template")]
        [ValidateModelState]
        public async Task<Response> GetFileContent([FromBody] TemplateFilter filter)
        {
           return await _idCardTemplateService.GetFileContent(filter);
        }
        #endregion
    }
}
