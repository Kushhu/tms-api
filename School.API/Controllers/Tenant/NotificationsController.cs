// <copyright file="NotificationsController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2025</date>
// <summary>Notification controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Notifications controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class NotificationsController : BaseTenantVmController<Notifications, Notifications, Filter, Result<Notifications>>
    {
        #region 'Initialization'
        /// <summary>
        /// Notification Tenant Service Instance 
        /// </summary>
        protected readonly INotificationsService _notificationsService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the notification controller 
        /// </summary>
        /// <param name="notificationsService"></param>
        /// <param name="callerService"></param>
        public NotificationsController(INotificationsService notificationsService, ICallerService callerService)
            : base(notificationsService, callerService)
        {
            _notificationsService = notificationsService;
        }
        #endregion
    }
}
