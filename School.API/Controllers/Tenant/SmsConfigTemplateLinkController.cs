// <copyright file="SmsConfigTemplateLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>20-02-2024</date>
// <summary>SmsConfigTemplateLink controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// SmsConfigTemplateLink controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class SmsConfigTemplateLinkController : BaseTenantVmController<SmsConfigTemplateLink, SmsConfigTemplateLink, Filter, Result<SmsConfigTemplateLink>>
    {
        #region 'Initialization'
        /// <summary>
        /// SMS config Template Link Service Instance
        /// </summary>
        protected readonly ISmsConfigTemplateLinkService _smsConfigTemplateLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// SMS Config Template Link Constructor
        /// </summary>
        /// <param name="smsConfigTemplateLinkService"></param>
        /// <param name="callerService"></param>
        public SmsConfigTemplateLinkController(ISmsConfigTemplateLinkService smsConfigTemplateLinkService, ICallerService callerService) : base(smsConfigTemplateLinkService, callerService)
        {
            _smsConfigTemplateLinkService = smsConfigTemplateLinkService;
        }
        #endregion
    }
}
