// <copyright file="DegreeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>10-07-2024</date>
// <summary>Implementation of Degree interface</summary>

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
    /// Implementation of the degree interface
    /// </summary>
    public class DegreeService : VmService<Degree, Degree, Filter, Result<Degree>>, IDegreeService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the DegreeService
        /// </summary>
        /// <param name="degreeRepository"></param>
        /// <param name="callerService"></param>
        public DegreeService(IRepository<Degree, TenantContext> degreeRepository, ICallerService callerService)
            : base(degreeRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the Degree
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the Degree matching filter</returns>
        public override async Task<Result<Degree>> GetListAsync(Filter filter)
        {
            IQueryable<Degree> query = (await GetAll())
                                                .Contains<Degree>(filter, WhereContains)
                                                .Sort<Degree>(filter);

            return new Result<Degree>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Degree>(filter));
        }

        /// <summary>re
        /// Get degree
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Degree>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Degree.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Degree
        /// </summary>
        /// <param name="query">IQueryable<Degree></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Degree> WhereContains(IQueryable<Degree> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
