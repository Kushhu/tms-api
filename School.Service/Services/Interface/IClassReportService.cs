// <copyright file="IClassReportService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>28-11-2024</date>
// <summary>Implementation of student reports operation</summary>

using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IClassReportService
    {
        Task<Response<Result<ClassAttendanceReportResult>>> GetClassAttendance(ClassFilter filter);
        Task<Response<Result<ClassFeeReportReult>>> GetClassFee(ClassFilter filter);
        Task<Response<Result<ClassStudentReportResult>>> GetClassStudent(ClassFilter filter);
    }
}
