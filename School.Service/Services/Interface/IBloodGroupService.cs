// <copyright file="IBloodGroupService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Interface for blood group controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IBloodGroupService : IVmService<BloodGroup, BloodGroup, Filter, Result<BloodGroup>>
    {
    }
}
