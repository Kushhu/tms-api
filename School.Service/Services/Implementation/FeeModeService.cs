// <copyright file="FeeModeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>15-07-2024</date>
// <summary>Implementation of fee mode interface</summary>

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
    public class FeeModeService : VmService<FeeMode, FeeMode, Filter, Result<FeeMode>>, IFeeModeService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the FeeModeService
        /// </summary>
        /// <param name="feeModeRepository"></param>
        /// <param name="callerService"></param>
        public FeeModeService(IRepository<FeeMode, TenantContext> feeModeRepository, ICallerService callerService)
            : base(feeModeRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the fee mode
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the fee mode matching filter</returns>
        public override async Task<Result<FeeMode>> GetListAsync(Filter filter)
        {
            IQueryable<FeeMode> query = (await GetAll())
                                                .Contains<FeeMode>(filter, WhereContains)
                                                .Sort<FeeMode>(filter);

            return new Result<FeeMode>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<FeeMode>(filter));
        }

        /// <summary>
        /// Get fee mode
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<FeeMode>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.FeeMode.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter Fee mode
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<FeeMode> WhereContains(IQueryable<FeeMode> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
