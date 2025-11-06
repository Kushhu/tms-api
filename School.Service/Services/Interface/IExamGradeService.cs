// <copyright file="IExamGradeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>31-03-2025</date>
// <summary>Interface for exam grade controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IExamGradeService : IVmService<ExamGrade, ExamGrade, Filter, Result<ExamGrade>>
    {
    }
}
