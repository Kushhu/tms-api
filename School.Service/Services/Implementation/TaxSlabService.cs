// <copyright file="TaxSlabService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>08-10-2024</date>
// <summary>Tax slabs service implementation </summary>

using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the TaxSlabs Service
    /// </summary>
    public class TaxSlabService : VmService<TaxSlabs, TaxSlabs, Filter, Result<TaxSlabs>>, ITaxSlabService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the Tax slabs Service
        /// </summary>
        /// <param name="taxSlabRepository"></param>
        /// <param name="callerService"></param>
        public TaxSlabService(IRepository<TaxSlabs, TenantContext> taxSlabRepository, ICallerService callerService)
            : base(taxSlabRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the Tax slabs
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the taxSlabs matching filter</returns>
        public override async Task<Result<TaxSlabs>> GetListAsync(Filter filter)
        {
            IQueryable<TaxSlabs> query = (await GetAll())
                                                                .Contains<TaxSlabs>(filter, WhereContains)
                                                                .Sort<TaxSlabs>(filter);
            return new Result<TaxSlabs>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<TaxSlabs>(filter));
        }

        /// <summary>
        /// Get Tax slabs
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<TaxSlabs>> GetAll()
        {
            return await Task.Run(() =>
             {
                 return Task.FromResult(_repository.DbContext.TaxSlabs.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
             });
        }

        /// <summary>
        /// Filter Tax Slabs Year, PS currently dont need to filter.
        /// </summary>
        /// <param name="query">IQueryable<TaxSlabs></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<TaxSlabs> WhereContains(IQueryable<TaxSlabs> query, string k)
        {
            return query;
        }
        #endregion
    }
}
