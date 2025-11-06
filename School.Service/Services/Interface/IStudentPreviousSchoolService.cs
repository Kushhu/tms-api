// <copyright file="IStudentPreviousSchoolService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-06-2024</date>
// <summary>Interface for student previus school controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IStudentPreviousSchoolService : IVmService<StudentPreviousSchool, StudentPreviousSchool, Filter, Result<StudentPreviousSchool>>
    {
        Task<Response<List<StudentPreviousSchool>>> GetPreviousSchoolById(Guid studentId);
    }
}
