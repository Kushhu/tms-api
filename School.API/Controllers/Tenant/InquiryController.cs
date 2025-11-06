// <copyright file="InquiryController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>20-3-2025</date>
// <summary>Inquiry controller</summary>


using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Inquiry controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class InquiryController : BaseTenantVmController<Inquiry, Inquiry, InquiryFilter, Result<Inquiry>>
    {
        #region 'Initialization'
        /// <summary>
        /// Inquiry Tenant Service Instance 
        /// </summary>
        protected readonly IInquiryService _inquiryService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Inquiry controller 
        /// </summary>
        /// <param name="inquiryService"></param>
        /// <param name="callerService"></param>
        public InquiryController(IInquiryService inquiryService, ICallerService callerService)
            : base(inquiryService, callerService)
        {
            _inquiryService = inquiryService;
        }
        #endregion
    }
}
