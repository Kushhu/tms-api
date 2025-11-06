// <copyright file="IEmployeeAttendanceService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-09-2024</date>
// <summary>Interface for employee attendance controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.Responses;

namespace School.Tenant.Service.Services.Interface
{
    public interface IEmployeeAttendanceService : IVmService<EmployeeAttendance, EmployeeAttendance, Filter, Result<EmployeeAttendance>>
    {
        Task<Response<List<EmployeeAttendance>>> DailyAttendance();
        Task<Response<List<EmployeeAttendance>>> MonthlyAttendance();
        Task<List<EmployeeAttendance>> GetAttendanceByEmployeeId(Guid employeeId);
    }
}
