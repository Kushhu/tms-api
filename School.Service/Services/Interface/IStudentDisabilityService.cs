// <copyright file="IStudentDisabilityService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-06-2024</date>
// <summary>Interface for student disability controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IStudentDisabilityService : IVmService<StudentDisability, StudentDisability, Filter, Result<StudentDisability>>
    {
        Task<Response<StudentDisability>> GetDisabilityById(Guid studentId);
    }
}
