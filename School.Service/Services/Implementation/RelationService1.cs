// <copyright file="RelationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>10-07-2024</date>
// <summary>Implementation of Relation interface</summary>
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
    /// Implementation of the relation interface
    /// </summary>
    public class RelationService : VmService<Relation, Relation, Filter, Result<Relation>>, IRelationService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the RelationService
        /// </summary>
        /// <param name="relationRepository"></param>
        /// <param name="callerService"></param>
        public RelationService(IRepository<Relation, TenantContext> relationRepository, ICallerService callerService)
            : base(relationRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the Relation
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the Relation matching filter</returns>
        public override async Task<Result<Relation>> GetListAsync(Filter filter)
        {
            IQueryable<Relation> query = (await GetAll())
                                                .Contains<Relation>(filter, WhereContains)
                                                .Sort<Relation>(filter);

            return new Result<Relation>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Relation>(filter));
        }

        /// <summary>
        /// Get relation
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Relation>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Relation.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter Relation
        /// </summary>
        /// <param name="query">IQueryable<Relation></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Relation> WhereContains(IQueryable<Relation> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}

