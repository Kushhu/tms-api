// <copyright file="IMasterClassService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Interface for master class controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IMasterClassService : IVmService<MasterClass, MasterClass, Filter, Result<MasterClass>>
    {
        Task<Response<List<Student>>> GetStudenstById(Guid classId);
    }
}
