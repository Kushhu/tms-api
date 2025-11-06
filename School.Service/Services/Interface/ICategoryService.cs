// <copyright file="ICategoryService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Interface for category controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface ICategoryService : IVmService<Category, Category, Filter, Result<Category>>
    {
    }
}
