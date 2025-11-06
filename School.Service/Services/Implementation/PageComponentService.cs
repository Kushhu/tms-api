// <copyright file="PageComponentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Implementation of page component interface</summary>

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
    /// Implementation of the page component interface
    /// </summary>
    public class PageComponentService : VmService<PageComponent, PageComponent, Filter, Result<PageComponent>>, IPageComponentService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the PageComponentService
        /// </summary>
        /// <param name="actionRepository"></param>
        /// <param name="callerService"></param>
        public PageComponentService(IRepository<PageComponent, TenantContext> actionRepository, ICallerService callerService)
            : base(actionRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the page component
        /// </summary>
        /// <param name="filter">Object of the filter page component</param>
        /// <returns>List of the page component matching filter</returns>
        public override async Task<Result<PageComponent>> GetListAsync(Filter filter)
        {
            IQueryable<PageComponent> query = (await GetAll())
                                                .Contains<PageComponent>(filter, WhereContains)
                                                .Sort<PageComponent>(filter);

            return new Result<PageComponent>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<PageComponent>(filter));
        }

        /// <summary>
        /// Get page component
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<PageComponent>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.PageComponent.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter page component
        /// </summary>
        /// <param name="query">IQueryable<PageComponent></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<PageComponent> WhereContains(IQueryable<PageComponent> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
