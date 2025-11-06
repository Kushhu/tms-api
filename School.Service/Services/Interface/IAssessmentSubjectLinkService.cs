// <copyright file="IAssessmentSubjectLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>22-07-2024</date>
// <summary>Interface for assessment subject link controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IAssessmentSubjectLinkService : IVmService<AssessmentSubjectLink, AssessmentSubjectVm, AssessmentFilter, Result<AssessmentSubjectResult>>
    {
        Task<Response<IQueryable<AssessmentSubjectDetailResult>>> GetSubjectDetails(Guid assesmentId);
    }
}
