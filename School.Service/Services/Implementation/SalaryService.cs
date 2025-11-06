// <copyright file="SalaryService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>25-09-2024</date>
// <summary>Implementation of Salary interface</summary>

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
    /// Implementation of the Salary Component Service
    /// </summary>
    public class SalaryService : VmService<Salary, Salary, Filter, Result<Salary>>, ISalaryService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the Salary Service
        /// </summary>
        /// <param name="salaryRepository"></param>
        /// <param name="callerService"></param>
        public SalaryService(IRepository<Salary, TenantContext> salaryRepository, ICallerService callerService)
            : base(salaryRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the salary
        /// </summary>
        /// <param name="filter">Object of the filter salary</param>
        /// <returns>List of the salary matching filter</returns>
        public override async Task<Result<Salary>> GetListAsync(Filter filter)
        {
            IQueryable<Salary> query = (await GetAll())
                                                .Contains<Salary>(filter, WhereContains)
                                                .Sort<Salary>(filter);

            return new Result<Salary>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Salary>(filter));
        }

        /// <summary>
        /// Get salary
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Salary>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Salary.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter salary
        /// </summary>
        /// <param name="query">IQueryable<Salary></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Salary> WhereContains(IQueryable<Salary> query, string k)
        {
            return query.Where(x => (
                x.EmployeeId.ToString().Contains(k)
            ));
        }

        public override async Task<Result<Salary>> GetByUidAsync(Guid uid)
        {
            return new Result<Salary>(await _repository.DbContext.Salary.FirstOrDefaultAsync(e => e.EmployeeId == uid) ?? new Salary());
        }
        #endregion
    }
}
