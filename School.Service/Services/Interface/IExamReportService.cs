// <copyright file="IExamReportService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>1-12-2024</date>
// <summary>Implementation of exam reports operation</summary>

using School.Data.Filters;
using School.Data.Responses;

namespace School.Tenant.Service.Services.Interface
{
    public interface IExamReportService
    {
        Task<Response> GetExamReport(ExamReportFilter filter);
    }
}
