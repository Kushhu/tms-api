// <copyright file="INotificationsService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2023</date>
// <summary>Interface for notification controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface INotificationsService : IVmService<Notifications, Notifications, Filter, Result<Notifications>>
    {
    }
}
