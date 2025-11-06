// <copyright file="MailConfigsController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-09-2024</date>
// <summary>mail config controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Mail Config controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MailConfigsController : BaseTenantVmController<MailConfigs, MailConfigs, Filter, Result<MailConfigs>>
    {
        #region 'Initialization'
        /// <summary>
        /// Mail config Tenant Service Instance 
        /// </summary>
        protected readonly IMailConfigsService _mailConfigService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the mail config controller 
        /// </summary>
        /// <param name="mailConfigService"></param>
        /// <param name="callerService"></param>
        public MailConfigsController(IMailConfigsService mailConfigService, ICallerService callerService)
            : base(mailConfigService, callerService)
        {
            _mailConfigService = mailConfigService;
        }
        #endregion
    }
}
