// <copyright file="IEmployeeDisabilityService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>20-09-2024</date>
// <summary>Interface for employee disability controller</summary>



using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IEmployeeDisabilityService : IVmService<EmployeeDisability, EmployeeDisability,Filter,Result<EmployeeDisability>>
    {
        Task<Response<EmployeeDisability>> GetDisabilityById(Guid employeeId);
    }
}

