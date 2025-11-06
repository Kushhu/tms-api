// <copyright file="INotificationConfigLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2023</date>
// <summary>Interface for notification config link controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface INotificationConfigLinkService : IVmService<NotificationConfigLink, NotificationConfigLinkVm, Filter, Result<NotificationConfigLink>>
    {
    }
}
