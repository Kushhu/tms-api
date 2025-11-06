// <copyright file="PageActionLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Implementation of page action link operation</summary>

using Microsoft.EntityFrameworkCore;
using School.Core.Extention;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the page action Link Service
    /// </summary>
    public class PageActionLinkService : VmService<PageActionLink, PageActionLinkVm, PageFilter, Result<PageActionLinkResult>>, IPageActionLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the PageActionLinkService
        /// </summary>
        /// <param name="pageActionLinkRepository"></param>
        /// <param name="callerService"></param>
        public PageActionLinkService(IRepository<PageActionLink, TenantContext> pageActionLinkRepository, ICallerService callerService)
            : base(pageActionLinkRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the page action Link 
        /// </summary>
        /// <param name="filter">Object of the filter page action link filter</param>
        /// <returns>List of the page action link matching filter</returns>
        public override async Task<Result<PageActionLinkResult>> GetListAsync(PageFilter filter)
        {
            IQueryable<PageActionLink> query = (await GetAll())
                .Filter<PageActionLink, PageFilter>(filter, WhereFilter)
                                                .Contains<PageActionLink>(filter, WhereContains)
                                                .Sort<PageActionLink>(filter);

            Page? page = _repository.DbContext.Page.Where(t => t.Uid.Equals(filter.PageId)).FirstOrDefault();

            return new Result<PageActionLinkResult>(
                        entity: new PageActionLinkResult(page!)
                        {
                            PageActionLink = query.ToList()
                        });
        }

        /// <summary>
        /// Get page action Link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<PageActionLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.PageActionLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter page action Link
        /// </summary>
        /// <param name="query">IQueryable<Medium></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<PageActionLink> WhereContains(IQueryable<PageActionLink> query, string k)
        {
            return query.Where(x => (
                x.PageId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter page action Link
        /// </summary>
        /// <param name="query">IQueryable<PageActionLink></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<PageActionLink> WhereFilter(IQueryable<PageActionLink> query, PageFilter filter)
        {
            query = query.Where(cs => cs.PageId.Equals(filter.PageId));
            return query;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Add bulk data into page action Link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<PageActionLinkResult>> AddAsync(PageActionLinkVm model)
        {
            ValidateAdd(model);
            PageActionLink entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await PageActionLinkServices(model);
            await _repository.SaveAsync();
            entity.PageId = model!.PageId;
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add page action Link services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task PageActionLinkServices(PageActionLinkVm model)
        {
            if (model.PageActionLink == null || !model.PageActionLink.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await PageActionLinkToBeAdded(model);
            await PageActionLinkToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add page action Link services that are added during modify page action link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task PageActionLinkToBeAdded(PageActionLinkVm model)
        {
            var newServicesToBeAdded = model.PageActionLink!.Where(x => Guid.Empty.Equals(x.Uid));

            _repository.DbContext.PageActionLink.AddRange(newServicesToBeAdded!.Select(x => ToPageActionLinkService(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing page action Link service that are modified during page action Link update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task PageActionLinkToBeUpdated(PageActionLinkVm model)
        {
            var existingServicesToBeUpdated = model.PageActionLink!.Where(x => !Guid.Empty.Equals(x.Uid));
            PageActionLink pageActionLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                pageActionLink = (await _repository.DbContext.PageActionLink.FindAsync(item.Uid))!;
                if (pageActionLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(pageActionLink);

                    if (item.IsDeleted)
                    {
                        pageActionLink.IsDeleted = true;
                        pageActionLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        pageActionLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.PageActionLink.Update(updatedEntity);
                    }

                }
            }
        }

        /// <summary>
        /// Get PageActionLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private PageActionLink ToPageActionLinkService(PageActionLink x)
        {
            return new PageActionLink()
            {
                PageId = x.PageId,
                ActionId = x.ActionId,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return page action link to page action link result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<PageActionLinkResult> ToEntityResult(PageActionLink entity)
        {
            PageActionLinkResult pageActionLinkResult = CreatePageActionLinkResult(entity.PageId);
            return new Result<PageActionLinkResult>(pageActionLinkResult);
        }

        /// <summary>
        /// Return page action link to page action link result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override async Task<Result<PageActionLinkResult>> GetByUidAsync(Guid uid)
        {
            PageActionLink? pageActionLink = await _repository.DbContext.PageActionLink.Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.Uid.Equals(uid)).FirstOrDefaultAsync();
            if (pageActionLink == null)
            {
                throw new ValidationException(Message.PageNotFound);
            }
            PageActionLinkResult pageActionLinkResult = CreatePageActionLinkResult(pageActionLink.PageId);
            return new Result<PageActionLinkResult>(pageActionLinkResult);
        }

        /// <summary>
        /// Return a PageActionLinkResult object containing page detail and page action link data
        /// </summary>
        /// <param name="pageId">Unique identifier of the pageId</param>
        /// <returns>Returns an instance of PageActionLinkResult contain page and page action link data</returns>
        public PageActionLinkResult CreatePageActionLinkResult(Guid pageId)
        {
            List<PageActionLink>? pageActionLinks = _repository.DbContext.PageActionLink
                .Where(a => !a.IsDeleted && a.TenantId.Equals(_callerService.TenantId) && a.PageId == pageId)
                .ToList();

            Page? page = _repository.DbContext.Page
                .Where(t => !t.IsDeleted && t.TenantId.Equals(_callerService.TenantId) && t.Uid.Equals(pageId))
                .FirstOrDefault();

            PageActionLinkResult pageActionLinkResult = new PageActionLinkResult(page ?? new Page())
            {
                PageActionLink = pageActionLinks.ToList()
            };
            return pageActionLinkResult;
        }
        #endregion
    }
}
