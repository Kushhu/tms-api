// <copyright file="IResultTypeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>25-11-2024</date>
// <summary>Interface for Result type controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IResultTypeService : IVmService<ResultType, ResultType,Filter,Result<ResultType>>
    {
    }
}
