// <copyright file="IClassStudentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-07-2024</date>
// <summary>Interface for class student controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IClassStudentService : IVmService<ClassStudent, ClassStudentVm, ClassFilter, Result<ClassStudentResult>>
    {
        Task<Response<IQueryable<ClassDetailResult>>> GetAssociatedClassDetails();
    }
}
