// <copyright file="PayrollEmployeeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>25-09-2024</date>
// <summary>Implementation of PayrollEmployeeLink interface</summary>

using Microsoft.EntityFrameworkCore;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the PayrollEmployeeLink Component Service
    /// </summary>
    public class PayrollEmployeeService : VmService<PayrollEmployeeLink, PayrollEmployeeLink, PayrollFilter, Result<PayrollEmployeeLink>>, IPayrollEmployeeService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the Payrol lEmployee Link Service
        /// </summary>
        /// <param name="payrollEmployeeLinkService"></param>
        /// <param name="callerService"></param>
        public PayrollEmployeeService(IRepository<PayrollEmployeeLink, TenantContext> payrollEmployeeLinkService, ICallerService callerService)
            : base(payrollEmployeeLinkService, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the salary
        /// </summary>
        /// <param name="filter">Object of the filter salary</param>
        /// <returns>List of the salary matching filter</returns>
        public override async Task<Result<PayrollEmployeeLink>> GetListAsync(PayrollFilter filter)
        {
            IQueryable<PayrollEmployeeLink> query = (await GetAll())
                                                .Contains<PayrollEmployeeLink>(filter, WhereContains)
                                                .Sort<PayrollEmployeeLink>(filter);

            return new Result<PayrollEmployeeLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<PayrollEmployeeLink>(filter));
        }

        /// <summary>
        /// Get salary
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<PayrollEmployeeLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.PayrollEmployeeLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter salary
        /// </summary>
        /// <param name="query">IQueryable<PayrollEmployeeLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<PayrollEmployeeLink> WhereContains(IQueryable<PayrollEmployeeLink> query, string k)
        {
            return query.Where(x => (
                x.EmployeeId.ToString().Contains(k)
            ));
        }
        #endregion
    }
}
