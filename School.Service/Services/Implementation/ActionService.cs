// <copyright file="ActionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Implementation of action interface</summary>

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
    /// Implementation of the action interface
    /// </summary>
    public class ActionService : VmService<Data.Entities.Action, Data.Entities.Action, Filter, Result<Data.Entities.Action>>, IActionService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ActionService
        /// </summary>
        /// <param name="actionRepository"></param>
        /// <param name="callerService"></param>
        public ActionService(IRepository<Data.Entities.Action, TenantContext> actionRepository, ICallerService callerService)
            : base(actionRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the action
        /// </summary>
        /// <param name="filter">Object of the filter action</param>
        /// <returns>List of the action matching filter</returns>
        public override async Task<Result<Data.Entities.Action>> GetListAsync(Filter filter)
        {
            IQueryable<Data.Entities.Action> query = (await GetAll())
                                                .Contains<Data.Entities.Action>(filter, WhereContains)
                                                .Sort<Data.Entities.Action>(filter);

            return new Result<Data.Entities.Action>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Data.Entities.Action>(filter));
        }

        /// <summary>
        /// Get action
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Data.Entities.Action>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Action.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter action
        /// </summary>
        /// <param name="query">IQueryable<Action></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Data.Entities.Action> WhereContains(IQueryable<Data.Entities.Action> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
