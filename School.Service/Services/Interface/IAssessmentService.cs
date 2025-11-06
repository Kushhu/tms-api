// <copyright file="IClassFeeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>22-07-2024</date>
// <summary>Interface for assessment controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IAssessmentService : IVmService<Assessment, Assessment, AssessmentFilter, Result<AssessmentResult>>
    {
        Task<Response> GetDashboardExams();
    }
}
