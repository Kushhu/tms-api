// <copyright file="IPayrollService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>26-09-2024</date>
// <summary>Interface for payroll controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IPayrollService : IVmService<Payrolls, Payrolls, PayrollFilter, Result<Payrolls>>
    {
        public Task<Response<Result<PayrollEmployeeResult>>> GetEmployees(PayrollFilter filter);
        public Task<Response<IEnumerable<PayrollEmployeeLink>>> PayEmployees(PayrollFilter filter);
        public Task<Response<PayslipResult>> GeneratePayslipAsync(Guid uid);
        public Task<Response<Result<PayrollVm>>> GetMyPayrolls(PayrollFilter filter);
        public Task<Response<List<PayrollComponentLink>>> GetSalaryCalculation(decimal salary);
    }
}
