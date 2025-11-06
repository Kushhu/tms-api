// <copyright file="PayrollsController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>26-09-2024</date>
// <summary>Payrolls controller</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Payrolls controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class PayrollsController : BaseTenantVmController<Payrolls, Payrolls, PayrollFilter, Result<Payrolls>>
    {
        #region 'Initialization'
        /// <summary>
        /// Payrolls Tenant Service Instance 
        /// </summary>
        protected readonly IPayrollService _payrollService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the class Payrolls controller 
        /// </summary>
        /// <param name="payrollService"></param>
        /// <param name="callerService"></param>
        public PayrollsController(IPayrollService payrollService, ICallerService callerService)
            : base(payrollService, callerService)
        {
            _payrollService = payrollService;
        }
        #endregion

        #region payroll employee list controller

        /// <summary>
        /// returns list of employees from generated payroll 
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("employee/list")]
        public async Task<Response<Result<PayrollEmployeeResult>>> GetEmployees([FromBody] PayrollFilter filter) => await _payrollService.GetEmployees(filter);

        #endregion
        #region payroll employee list controller

        /// <summary>
        /// sets status to paid
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("employee/pay")]
        public async Task<Response<IEnumerable<PayrollEmployeeLink>>> PayEmployees([FromBody] PayrollFilter filter) => await _payrollService.PayEmployees(filter);

        #endregion

        #region payslip controller

        /// <summary>
        /// collects all required info and returns it
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("payslip/{uid}")]
        public async Task<Response<PayslipResult>> GetPayslip(Guid uid) => await _payrollService.GeneratePayslipAsync(uid);

        #endregion

        #region my payroll list controller

        /// <summary>
        /// collects all required info and returns it
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpPost("mypayroll/list")]
        public async Task<Response<Result<PayrollVm>>> GetMyPayrolls([FromBody] PayrollFilter filter) => await _payrollService.GetMyPayrolls(filter);

        #endregion

        #region get local calculation payroll component controller

        /// <summary>
        /// get local calculation payroll component controller
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpPost("calculate-salary")]
        public async Task<Response<List<PayrollComponentLink>>> GetSalaryCalculation([FromBody] decimal salary) => await _payrollService.GetSalaryCalculation(salary);

        #endregion
    }
}

