// <copyright file="ReligionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Implementation of religion interface</summary>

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
    /// Implementation of the riligion interface
    /// </summary>
    public class ReligionService : VmService<Religion, Religion, Filter, Result<Religion>>, IReligionService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ReligionService
        /// </summary>
        /// <param name="shiftRepository"></param>
        /// <param name="callerService"></param>
        public ReligionService(IRepository<Religion, TenantContext> shiftRepository, ICallerService callerService)
            : base(shiftRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the religion
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the religion matching filter</returns>
        public override async Task<Result<Religion>> GetListAsync(Filter filter)
        {
            IQueryable<Religion> query = (await GetAll())
                                                .Contains<Religion>(filter, WhereContains)
                                                .Sort<Religion>(filter);

            return new Result<Religion>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Religion>(filter));
        }

        /// <summary>
        /// Get Religion
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Religion>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Religion.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Religion
        /// </summary>
        /// <param name="query">IQueryable<Religion></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Religion> WhereContains(IQueryable<Religion> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k) 
            ));
        }
        #endregion
    }
}
