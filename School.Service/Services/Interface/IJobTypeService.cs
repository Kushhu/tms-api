// <copyright file="IJobTypeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-07-2024</date>
// <summary>Interface for job type controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IJobTypeService : IVmService<JobType, JobType, Filter, Result<JobType>>
    {
    }
}
