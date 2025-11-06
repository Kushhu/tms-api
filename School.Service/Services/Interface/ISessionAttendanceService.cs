// <copyright file="ISessionAttendanceService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Interface for class session attendance controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface ISessionAttendanceService : IVmService<SessionAttendance, SessionAttendanceVm, SessionAttendanceFilter, Result<SessionAttendanceResult>>
    {
        Task<Response> GetMonthlyAttendance(ClassFilter filter);
        Task<Response> GetDashboardAttedance(ClassFilter filter);
    }
}
