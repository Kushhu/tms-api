// <copyright file="CastService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Implementation of cast interface</summary>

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
    /// Implementation of the cast interface
    /// </summary>
    public class CastService : VmService<Cast, Cast, Filter, Result<Cast>>, ICastService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the CastService
        /// </summary>
        /// <param name="castRepository"></param>
        /// <param name="callerService"></param>
        public CastService(IRepository<Cast, TenantContext> castRepository, ICallerService callerService)
            : base(castRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the cast
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the cast matching filter</returns>
        public override async Task<Result<Cast>> GetListAsync(Filter filter)
        {
            IQueryable<Cast> query = (await GetAll())
                                                .Contains<Cast>(filter, WhereContains)
                                                .Sort<Cast>(filter);

            return new Result<Cast>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Cast>(filter));
        }

        /// <summary>
        /// Get Class
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Cast>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Cast.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Cast
        /// </summary>
        /// <param name="query">IQueryable<Cast></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Cast> WhereContains(IQueryable<Cast> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k) 
            ));
        }
        #endregion
    }
}
