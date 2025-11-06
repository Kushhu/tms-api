// <copyright file="IMenuTemplatesService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Interface for menu templates controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IMenuTemplatesService : IVmService<MenuTemplates, MenuTemplates, Filter, Result<MenuTemplates>>
    {
    }
}
