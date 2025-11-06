// <copyright file="PayrollComponentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>29-09-2024</date>
// <summary>Implementation of payroll components interface</summary>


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
    /// Implementation of the Payrolls Component Service
    /// </summary>
    public class PayrollComponentService : VmService<PayrollComponentLink, PayrollComponentLink, PayrollFilter, Result<PayrollComponentLink>>, IPayrollComponentService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the PayrollsComponentService
        /// </summary>
        /// <param name="salaryComponentRepository"></param>
        /// <param name="callerService"></param>
        public PayrollComponentService(IRepository<PayrollComponentLink, TenantContext> salaryComponentRepository, ICallerService callerService)
            : base(salaryComponentRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the payrolls components
        /// </summary>
        /// <param name="filter">Object of the filter payrolls components</param>
        /// <returns>List of the payrolls components matching filter</returns>
        public override async Task<Result<PayrollComponentLink>> GetListAsync(PayrollFilter filter)
        {
            IQueryable<PayrollComponentLink> query = (await GetAll())
                                                .Filter<PayrollComponentLink, PayrollFilter>(filter, WhereFilter)
                                                .Contains<PayrollComponentLink>(filter, WhereContains)
                                                .Sort<PayrollComponentLink>(filter);

            return new Result<PayrollComponentLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<PayrollComponentLink>(filter));
        }

        /// <summary>
        /// Get salary components
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<PayrollComponentLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.PayrollComponentLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter salary components
        /// </summary>
        /// <param name="query">IQueryable<PayrollsComponent></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<PayrollComponentLink> WhereContains(IQueryable<PayrollComponentLink> query, string k)
        {
            return query.Where(x => (
                x.Amount.ToString()!.Contains(k)
            ));
        }

        /// <summary>
        /// filters according employee
        /// </summary>
        /// <param name="query"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        public override IQueryable<PayrollComponentLink> WhereFilter(IQueryable<PayrollComponentLink> query, PayrollFilter filter)
        {
            if (filter.PayrollEmployeeLinkId.HasValue)
            {
                query = query.Where(cs => cs.PayrollEmployeeLinkId.Equals(filter.PayrollEmployeeLinkId));
            }

            return query;
        }
        #endregion

    }
}
