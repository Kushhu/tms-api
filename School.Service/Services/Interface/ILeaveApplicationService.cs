// <copyright file="ILeaveApplicationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Interface for leave application controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface ILeaveApplicationService : IVmService<LeaveApplication, LeaveApplicationVm, Filter, Result<LeaveApplicationResult>>
    {
        Task<Response<LeaveApplication>> ChangeStatus(LeaveStatusVm leaveApplication);
        Task<Response<List<EmployeeWiseLeaveCountResult>>> LeaveCount();
        Task<Response> EmployeeLeavesForManagment(LeaveFilter filter);
    }
}
