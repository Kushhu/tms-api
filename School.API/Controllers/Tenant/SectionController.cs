// <copyright file="SectionController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Section controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Division controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class SectionController : BaseTenantVmController<Section, Section, Filter, Result<Section>>
    {
        #region 'Initialization'
        /// <summary>
        /// Section Tenant Service Instance 
        /// </summary>
        protected readonly ISectionService _sectionService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the section controller 
        /// </summary>
        /// <param name="sectionService"></param>
        /// <param name="callerService"></param>
        public SectionController(ISectionService sectionService, ICallerService callerService)
            : base(sectionService, callerService)
        {
            _sectionService = sectionService;
        }
        #endregion
    }
}
