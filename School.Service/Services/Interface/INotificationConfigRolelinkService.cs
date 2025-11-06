// <copyright file="INotificationConfigRoleLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>06-02-2023</date>
// <summary>Interface for notification config role link controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface INotificationConfigRolelinkService : IVmService<NotificationConfigRoleLink, NotificationConfigRoleLink, Filter, Result<NotificationConfigRoleLink>>
    {
    }
}
