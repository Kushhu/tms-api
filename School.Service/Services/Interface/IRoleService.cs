// <copyright file="IRoleService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-10-2024</date>
// <summary>Interface for role controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IRoleService : IVmService<Role, Role, Filter, Result<Role>>
    {
    }
}
