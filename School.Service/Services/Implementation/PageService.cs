// <copyright file="PageService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-03-2025</date>
// <summary>Implementation of page interface</summary>

using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the page interface
    /// </summary>
    public class PageService : VmService<Page, Page, Filter, Result<PageResult>>, IPageService
    {
        #region 'Declaration'
        private readonly IPageActionLinkService _pageActionLinkService;
        private readonly IPageComponentLinkService _pageComponentLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the PageService
        /// </summary>
        /// <param name="pageRepository"></param>
        /// <param name="callerService"></param>
        public PageService(IRepository<Page, TenantContext> pageRepository, ICallerService callerService,
            IPageActionLinkService pageActionLinkService, IPageComponentLinkService pageComponentLinkService)
            : base(pageRepository, callerService)
        {
            _pageActionLinkService = pageActionLinkService;
            _pageComponentLinkService = pageComponentLinkService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the page
        /// </summary>
        /// <param name="filter">Object of the filter page</param>
        /// <returns>List of the page matching filter</returns>
        public override async Task<Result<PageResult>> GetListAsync(Filter filter)
        {
            IQueryable<Page> query = (await GetAll())
                                                .Contains<Page>(filter, WhereContains)
                                                .Sort<Page>(filter);

            IQueryable<PageComponentLink> pageComponentLinks = (await _pageComponentLinkService.GetAllAsync()).Where(p => !p.IsDeleted).AsQueryable();
            IQueryable<PageActionLink> pageActionLinks = (await _pageActionLinkService.GetAllAsync()).Where(p => !p.IsDeleted).AsQueryable();

            List<Page> pagedPages = query.Paging<Page>(filter).ToList();

            return new Result<PageResult>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: from item in pagedPages
                         join pc in pageComponentLinks on item.Uid equals pc.PageId into pageComponentGroup
                         join pa in pageActionLinks on item.Uid equals pa.PageId into pageActionGroup
                         select new PageResult(item)
                         {
                             PageComponentLinks = pageComponentGroup.ToList(),
                             PageActionLinks = pageActionGroup.ToList()
                         });
        }

        /// <summary>
        /// Get page
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Page>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Page.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Return Class to class result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override Task<Result<PageResult>> GetByUidAsync(Guid uid)
        {
            Page? menu = _repository.DbContext.Page.Where(c => c.Uid.Equals(uid)).FirstOrDefault();
            if (menu == null)
            {
                throw new ValidationException(Message.NotFound);
            }

            return Task.FromResult(ToEntityResult(menu));
        }

        /// <summary>
        /// Filter page
        /// </summary>
        /// <param name="query">IQueryable<Page></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Page> WhereContains(IQueryable<Page> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Return page to page result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<PageResult> ToEntityResult(Page entity)
        {
            IQueryable<PageComponentLink> pageComponentLinks = _repository.DbContext.PageComponentLink.Where(p => !p.IsDeleted && p.PageId.Equals(entity.Uid));
            IQueryable<PageActionLink> pageActionLinks = _repository.DbContext.PageActionLink.Where(p => !p.IsDeleted && p.PageId.Equals(entity.Uid));

            PageResult page = new(entity)
            {
                PageActionLinks = pageActionLinks.ToList(),
                PageComponentLinks = pageComponentLinks.ToList()
            };

            return new Result<PageResult>(page);
        }
        #endregion
    }
}
