// <copyright file="INotificationConfigService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2023</date>
// <summary>Interface fornotification config controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface INotificationConfigService : IVmService<NotificationConfig, NotificationConfigVm, Filter, Result<NotificationConfigResult>>
    {
        public Task<NotificationConfig> GetConfigByCode(string code);
    }
}
