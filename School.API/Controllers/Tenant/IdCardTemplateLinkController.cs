// <copyright file="IdCardTemplateLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>07-03-2025</date>
// <summary>IdCardTemplateLink controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// ID Card Template Link controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class IdCardTemplateLinkController : BaseTenantVmController<IdCardTemplateLink, IdCardTemplateLink, Filter, Result<IdCardTemplateLink>>
    {
        #region 'Initialization'
        /// <summary>
        /// ID Card Template Link Service Instance
        /// </summary>
        protected readonly IIdCardTemplateLinkService _idCardTemplateLinkService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor for ID Card Template Link Controller
        /// </summary>
        /// <param name="idCardTemplateLinkService"></param>
        /// <param name="callerService"></param>
        public IdCardTemplateLinkController(IIdCardTemplateLinkService idCardTemplateLinkService, ICallerService callerService)
            : base(idCardTemplateLinkService, callerService)
        {
            _idCardTemplateLinkService = idCardTemplateLinkService;
        }
        #endregion
    }
}
