// <copyright file="IMediumService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>18-06-2024</date>
// <summary>Interface for medium controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IMediumService : IVmService<Medium, Medium, Filter, Result<Medium>>
    {
    }
}
