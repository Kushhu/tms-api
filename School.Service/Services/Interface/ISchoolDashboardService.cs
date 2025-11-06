// <copyright file="ISchoolDashboardService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>17-09-2024</date>
// <summary>Interface for school dashboard controller</summary>

using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface ISchoolDashboardService
    {
        Task<Response<SchoolDashboardCount>> GetDashboardCount();

        Task<Response> GetEmployeeAttendanceCounts(int month);
        Task<Response> GetEmployeeMonthlyAttendance(int month);

    }
}
