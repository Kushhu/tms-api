// <copyright file="PageComponentLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Implementation of page component link operation</summary>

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
    /// Implementation of the page component Link Service
    /// </summary>
    public class PageComponentLinkService : VmService<PageComponentLink, PageComponentLinkVm, PageFilter, Result<PageComponentLinkResult>>, IPageComponentLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the PageComponentLinkService
        /// </summary>
        /// <param name="pageComponentLinkRepository"></param>
        /// <param name="callerService"></param>
        public PageComponentLinkService(IRepository<PageComponentLink, TenantContext> pageComponentLinkRepository, 
                ICallerService callerService)
            : base(pageComponentLinkRepository, callerService)
        {
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the page component Link 
        /// </summary>
        /// <param name="filter">Object of the filter page component link filter</param>
        /// <returns>List of the page component link matching filter</returns>
        public override async Task<Result<PageComponentLinkResult>> GetListAsync(PageFilter filter)
        {
            IQueryable<PageComponentLink> query = (await GetAll())
                .Filter<PageComponentLink, PageFilter>(filter, WhereFilter)
                                                .Contains<PageComponentLink>(filter, WhereContains)
                                                .Sort<PageComponentLink>(filter);

            Page? page = _repository.DbContext.Page.Where(t => t.Uid.Equals(filter.PageId)).FirstOrDefault();

            return new Result<PageComponentLinkResult>(
                        entity: new PageComponentLinkResult(page!)
                        {
                            PageComponentLink = query.ToList()
                        });
        }

        /// <summary>
        /// Get page component Link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<PageComponentLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.PageComponentLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter page component Link
        /// </summary>
        /// <param name="query">IQueryable<Medium></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<PageComponentLink> WhereContains(IQueryable<PageComponentLink> query, string k)
        {
            return query.Where(x => (
                x.PageId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter page component Link
        /// </summary>
        /// <param name="query">IQueryable<PageComponentLink></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<PageComponentLink> WhereFilter(IQueryable<PageComponentLink> query, PageFilter filter)
        {
            query = query.Where(cs => cs.PageId.Equals(filter.PageId));
            return query;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Add bulk data into page component Link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<PageComponentLinkResult>> AddAsync(PageComponentLinkVm model)
        {
            ValidateAdd(model);
            PageComponentLink entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await PageComponentLinkServices(model);
            await _repository.SaveAsync();
            entity.PageId = model!.PageId;
            return ToEntityResult(entity);
        }
        #endregion


        #region 'Private Functions'
        /// <summary>
        /// Add page component Link services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task PageComponentLinkServices(PageComponentLinkVm model)
        {
            if (model.PageComponentLink == null || !model.PageComponentLink.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await PageComponentLinkToBeAdded(model);
            await PageComponentLinkToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add page component Link services that are added during modify page component link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task PageComponentLinkToBeAdded(PageComponentLinkVm model)
        {
            var newServicesToBeAdded = model.PageComponentLink!.Where(x => Guid.Empty.Equals(x.Uid));

            _repository.DbContext.PageComponentLink.AddRange(newServicesToBeAdded!.Select(x => ToPageComponentLinkService(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing page component Link service that are modified during page component Link update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task PageComponentLinkToBeUpdated(PageComponentLinkVm model)
        {
            var existingServicesToBeUpdated = model.PageComponentLink!.Where(x => !Guid.Empty.Equals(x.Uid));
            PageComponentLink pageComponentLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                pageComponentLink = (await _repository.DbContext.PageComponentLink.FindAsync(item.Uid))!;
                if (pageComponentLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(pageComponentLink);

                    if (item.IsDeleted)
                    {
                        pageComponentLink.IsDeleted = true;
                        pageComponentLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        pageComponentLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.PageComponentLink.Update(updatedEntity);
                    }

                }
            }
        }

        /// <summary>
        /// Get PageComponentLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private PageComponentLink ToPageComponentLinkService(PageComponentLink x)
        {
            return new PageComponentLink()
            {
                PageId = x.PageId,
                PageComponentId = x.PageComponentId,
                Uid = x.Uid,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return page component link to page component link result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<PageComponentLinkResult> ToEntityResult(PageComponentLink entity)
        {
            PageComponentLinkResult pageComponentLinkResult = CreatePageComponentLinkResult(entity.PageId);
            return new Result<PageComponentLinkResult>(pageComponentLinkResult);
        }

        /// <summary>
        /// Return page component link to page component link result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override async Task<Result<PageComponentLinkResult>> GetByUidAsync(Guid uid)
        {
            PageComponentLink? pageComponetLink = await _repository.DbContext.PageComponentLink.Where(c => c.Uid.Equals(uid)).FirstOrDefaultAsync();
            if (pageComponetLink == null)
            {
                throw new ValidationException(Message.PageNotFound);
            }
            PageComponentLinkResult pageComponentLinkResult = CreatePageComponentLinkResult(pageComponetLink.PageId);
            return new Result<PageComponentLinkResult>(pageComponentLinkResult);
        }

        /// <summary>
        /// Return a PageComponentLinkResult object containing page detail and page component link data
        /// </summary>
        /// <param name="pageId">Unique identifier of the pageId</param>
        /// <returns>Returns an instance of PageComponentLinkResult contain page and page component link data</returns>
        public PageComponentLinkResult CreatePageComponentLinkResult(Guid pageId)
        {
            List<PageComponentLink>? pageComponentLinks = _repository.DbContext.PageComponentLink
                .Where(a => !a.IsDeleted && a.TenantId.Equals(_callerService.TenantId) && a.PageId == pageId)
                .ToList();

            Page? page = _repository.DbContext.Page
                .Where(t => !t.IsDeleted && t.TenantId.Equals(_callerService.TenantId) && t.Uid.Equals(pageId))
                .FirstOrDefault();

            PageComponentLinkResult pageComponentLinkResult = new PageComponentLinkResult(page ?? new Page())
            {
                PageComponentLink = pageComponentLinks.ToList()
            };
            return pageComponentLinkResult;
        }
        #endregion
    }
}
