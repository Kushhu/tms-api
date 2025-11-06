// <copyright file="IAnnouncementService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>17-09-2024</date>
// <summary>Interface for Announcement controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IAnnouncementService : IVmService<Announcement, Announcement, Filter, Result<Announcement>>
    {
    }
}
