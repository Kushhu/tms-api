// <copyright file="AccountTypeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>12-07-2024</date>
// <summary>Implementation of AccountTypeService interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the AccountType interface
    /// </summary>
    public class AccountTypeService : VmService<AccountType, AccountType, Filter, Result<AccountType>>, IAccountTypeService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the AccountTypeService
        /// </summary>
        /// <param name="accountTypeRepository"></param>
        /// <param name="callerService"></param>
        public AccountTypeService(IRepository<AccountType, TenantContext> accountTypeRepository, ICallerService callerService)
            : base(accountTypeRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the AccountTypeService
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the AccountTypeService matching filter</returns>
        public override async Task<Result<AccountType>> GetListAsync(Filter filter)
        {
            IQueryable<AccountType> query = (await GetAll())
                                                .Filter<AccountType, Filter>(filter, WhereFilter)
                                                .Contains<AccountType>(filter, WhereContains)
                                                .Sort<AccountType>(filter);

            return new Result<AccountType>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<AccountType>(filter));
        }

        /// <summary>
        /// Get AccountType
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<AccountType>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.AccountType.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter AccountType
        /// </summary>
        /// <param name="query">IQueryable<AccountType></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<AccountType> WhereContains(IQueryable<AccountType> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }

        /// <summary>
        /// Filter customer
        /// </summary>
        /// <param name="query">IQueryable<Customer></param>
        /// <param name="filter">Object of the filter class<Customer></param>
        /// <returns></returns>
        public override IQueryable<AccountType> WhereDate(IQueryable<AccountType> query, Filter filter)
        {
            if (filter.DateFilterEnum == Data.Enums.DateFilter.All)
            {
                return query;
            }

            return query.Where(Utility.GetDateFilterExpression<AccountType>(filter));
        }

        /// <summary>
        /// Filter entity records
        /// </summary>
        /// <param name="query"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        public override IQueryable<AccountType> WhereFilter(IQueryable<AccountType> query, Filter filter)
        {
            return query;
        }
        #endregion
    }
}
