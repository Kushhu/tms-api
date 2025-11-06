// <copyright file="IEmployeeBankDetailService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Interface for employee bank controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IEmployeeBankDetailService : IVmService<EmployeeBankDetail, EmployeeBankDetail, Filter, Result<EmployeeBankDetail>>
    {
        Task<Response<List<EmployeeBankDetail>>> GetBankDetailById(Guid employeeId);
    }
}
