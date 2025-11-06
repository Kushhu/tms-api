// <copyright file="ILeaveTypeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Interface for leave type controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface ILeaveTypeService : IVmService<LeaveType, LeaveType, Filter, Result<LeaveType>>
    {
    }
}
