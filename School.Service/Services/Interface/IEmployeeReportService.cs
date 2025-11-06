// <copyright file="IEmployeeReportService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>19-11-2024</date>
// <summary>Implementation of employee reports operation</summary>

using School.Data.Filters;
using School.Data.Responses;

namespace School.Tenant.Service.Services.Interface
{
    public interface IEmployeeReportService
    {
        Task<Response> GetEmployeeAttendance(EmployeeReportFilter filter);
        Task<Response> GetEmployeeSessions();
    }

}
