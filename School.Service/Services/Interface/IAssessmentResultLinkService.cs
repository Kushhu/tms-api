// <copyright file="IAssessmentResultLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>08-08-2024</date>
// <summary>Interface for assessment result link controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IAssessmentResultLinkService : IVmService<AssessmentResultLink, AssessmentResultLinkVm, AssessmentFilter, Result<AssessmentResultLinkResult>>
    {
    }
}
