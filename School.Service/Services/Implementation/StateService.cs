// <copyright file="StateService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Implementation of state interface</summary>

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
    /// Implementation of the state interface
    /// </summary>
    public class StateService : VmService<State, State, Filter, Result<State>>, IStateService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the StateService
        /// </summary>
        /// <param name="stateRepository"></param>
        /// <param name="callerService"></param>
        public StateService(IRepository<State, TenantContext> stateRepository, ICallerService callerService)
            : base(stateRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the state
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the state matching filter</returns>
        public override async Task<Result<State>> GetListAsync(Filter filter)
        {
            IQueryable<State> query = (await GetAll())
                                                .Contains<State>(filter, WhereContains)
                                                .Sort<State>(filter);

            return new Result<State>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<State>(filter));
        }

        /// <summary>
        /// Get State
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<State>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.State.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter state
        /// </summary>
        /// <param name="query">IQueryable<State></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<State> WhereContains(IQueryable<State> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
