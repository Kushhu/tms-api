// <copyright file="IActionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Interface for action controller</summary>

using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IActionService : IVmService<Data.Entities.Action, Data.Entities.Action, Filter, Result<Data.Entities.Action>>
    {
    }
}
