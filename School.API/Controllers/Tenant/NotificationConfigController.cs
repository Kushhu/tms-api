// <copyright file="NotificationConfigController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2025</date>
// <summary>Notification config controller</summary>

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
    /// Notification config controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class NotificationConfigController : BaseTenantVmController<NotificationConfig, NotificationConfigVm, Filter, Result<NotificationConfigResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// Notification Config Tenant Service Instance 
        /// </summary>
        protected readonly INotificationConfigService _notificationConfigService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the notification config controller 
        /// </summary>
        /// <param name="notificationConfigService"></param>
        /// <param name="callerService"></param>
        public NotificationConfigController(INotificationConfigService notificationConfigService, ICallerService callerService)
            : base(notificationConfigService, callerService)
        {
            _notificationConfigService = notificationConfigService;
        }
        #endregion
    }
}
