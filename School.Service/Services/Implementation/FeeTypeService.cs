// <copyright file="FeeTypeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>15-07-2024</date>
// <summary>Implementation of fee type interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the fee mode interface
    /// </summary>
    public class FeeTypeService : VmService<FeeType, FeeType, Filter, Result<FeeType>>, IFeeTypeService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the FeeTypeService
        /// </summary>
        /// <param name="feeTypeRepository"></param>
        /// <param name="callerService"></param>
        public FeeTypeService(IRepository<FeeType, TenantContext> feeTypeRepository, ICallerService callerService)
            : base(feeTypeRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the fee type
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the fee type matching filter</returns>
        public override async Task<Result<FeeType>> GetListAsync(Filter filter)
        {
            IQueryable<FeeType> query = (await GetAll())
                                                .Contains<FeeType>(filter, WhereContains)
                                                .Sort<FeeType>(filter);

            return new Result<FeeType>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<FeeType>(filter));
        }

        /// <summary>
        /// Get fee type
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<FeeType>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.FeeType.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter Fee type
        /// </summary>
        /// <param name="query">IQueryable<FeeType></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<FeeType> WhereContains(IQueryable<FeeType> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
