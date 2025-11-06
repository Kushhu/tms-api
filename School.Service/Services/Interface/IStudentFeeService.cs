// <copyright file="IStudentFeeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Interface for student fee controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IStudentFeeService : IVmService<StudentFee, StudentFee, Filter, Result<StudentFeeResult>>
    {
        Task<Response> GetDashboardFees(ClassFilter filter);
        Task<IActionResult> StudentFeePdf(Guid uid);
    }
}
