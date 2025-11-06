// <copyright file="IFeeModeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>15-07-2024</date>
// <summary>Interface for fee mode controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IFeeModeService : IVmService<FeeMode, FeeMode, Filter, Result<FeeMode>>
    {
    }
}
