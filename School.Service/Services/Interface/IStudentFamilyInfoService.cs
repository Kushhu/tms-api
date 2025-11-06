// <copyright file=" IStudentFamilyInfoService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>20-09-2024</date>
// <summary>Interface for student family info controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IStudentFamilyInfoService : IVmService <StudentFamilyInfo,StudentFamilyInfo, Filter,Result<StudentFamilyInfo>>
    {
        Task<Response<List<StudentFamilyInfo>>> GetFamilyById(Guid studentId);
    }
}
