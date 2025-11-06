// <copyright file="IStudentReportService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-10-2024</date>
// <summary>Implementation of student reports operation</summary>

using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IStudentReportService
    {
        Task<Response<Result<ClassAttendanceReportResult>>> GetStudentAttendance(StudentReportFilter filter);
        Task<Response<Result<StudentExamReportResult>>> GetStudentExamReport(StudentReportFilter filter);
        Task<Response<Result<ClassFeeReportReult>>> GetStudentFeeReport(StudentReportFilter filter);
        Task<Response> GetStudentTodaysSession(StudentReportFilter filter);
        Task<object> GetStudentClassDetail(StudentReportFilter filter, decimal total);
    }
}
