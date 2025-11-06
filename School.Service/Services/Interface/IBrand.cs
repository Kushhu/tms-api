// <copyright file="IBrandService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>14-10-2024</date>
// <summary>Interface for brand controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IBrandService : IVmService<Brand, Brand, Filter, Result<Brand>>
    {
    }
}
