// <copyright file="NotificationConfigLinkController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2025</date>
// <summary>Notification config link controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Notification config link controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class NotificationConfigLinkController : BaseTenantVmController<NotificationConfigLink, NotificationConfigLinkVm, Filter, Result<NotificationConfigLink>>
    {
        #region 'Initialization'
        /// <summary>
        /// Notification Config Link Tenant Service Instance 
        /// </summary>
        protected readonly INotificationConfigLinkService _notificationConfigLinkService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the notification config link controller 
        /// </summary>
        /// <param name="notificationConfigLinkService"></param>
        /// <param name="callerService"></param>
        public NotificationConfigLinkController(INotificationConfigLinkService notificationConfigLinkService, ICallerService callerService)
            : base(notificationConfigLinkService, callerService)
        {
            _notificationConfigLinkService = notificationConfigLinkService;
        }
        #endregion
    }
}
