// <copyright file="IStudentEducationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Interface for student education controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IStudentEducationService : IVmService<StudentEducation, StudentEducation, Filter, Result<StudentEducation>>
    {
    }
}
