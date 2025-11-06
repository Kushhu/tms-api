// <copyright file="AnnouncementController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>17-09-2024</date>
// <summary>Announcement controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Announcement controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class AnnouncementController : BaseTenantVmController<Announcement, Announcement, Filter, Result<Announcement>>
    {
        #region 'Initialization'
        /// <summary>
        /// Announcement Tenant Service Instance 
        /// </summary>
        protected readonly IAnnouncementService _announcementService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the announcement controller 
        /// </summary>
        /// <param name="announcementService"></param>
        /// <param name="callerService"></param>
        public AnnouncementController(IAnnouncementService announcementService, ICallerService callerService)
            : base(announcementService, callerService)
        {
            _announcementService = announcementService;
        }
        #endregion

        
        #region 'Functions'
        /// <summary>
        /// Create new record with image
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost()]
        [ValidateModelState]
        public override async Task<Response<Result<Announcement>>> CreateAsync([FromForm] Announcement model)
        {
            return Succeeded(await _announcementService.AddAsync(model), Message.AddSuccess);
        }

        /// <summary>
        /// Update record with image
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPut("{uid}")]
        [ValidateModelState]
        public override async Task<Response<Result<Announcement>>> UpdateAsync([FromForm] Announcement model, Guid uid)
        {
            return Succeeded(await _announcementService.UpdateAsync(model, uid), Message.UpdateSuccess);
        }
        #endregion
    }
}
