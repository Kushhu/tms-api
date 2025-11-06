// <copyright file="ThemeComponentLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>08-08-2024</date>
// <summary>Implementation of theme component link operation</summary>

using Microsoft.EntityFrameworkCore;
using School.Core.Extention;
using School.Core.Extentions;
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
    /// Implementation of the Theme Component Link Service
    /// </summary>
    public class ThemeComponentLinkService : VmService<ThemeComponentLink, ThemeComponentLinkVm, ThemeFilter, Result<ThemeComponentLinkResult>>, IThemeComponentLinkService
    {
        #region 'Declaration'
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the ThemeComponentLinkService
        /// </summary>
        /// <param name="themeComponentLinkRepository"></param>
        /// <param name="callerService"></param>
        public ThemeComponentLinkService(IRepository<ThemeComponentLink, TenantContext> themeComponentLinkRepository, ICallerService callerService)
            : base(themeComponentLinkRepository, callerService)
        {
            
        }
        #endregion

        #region 'Get'
        public override async Task<Result<ThemeComponentLinkResult>> GetListAsync(ThemeFilter filter)
        {
            IQueryable<ThemeComponentLink> query = (await GetAll())
                                                .Filter<ThemeComponentLink, ThemeFilter>(filter, WhereFilter)
                                                .Contains<ThemeComponentLink>(filter, WhereContains)
                                                .Sort<ThemeComponentLink>(filter);

            Themes? theme = _repository.DbContext.Themes.Where(t => t.Uid.Equals(filter.ThemeId)).FirstOrDefault();

            return new Result<ThemeComponentLinkResult>(
                        entity: new ThemeComponentLinkResult(theme!)
                        {
                            Components = query.ToThemeComponentLinkList()
                        });
        }

        /// <summary>
        /// Get theme component link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ThemeComponentLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ThemeComponentLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter theme component link
        /// </summary>
        /// <param name="query">IQueryable<ThemeComponentLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ThemeComponentLink> WhereContains(IQueryable<ThemeComponentLink> query, string k)
        {
            return query.Where(x => (
                x.Value!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter theme component link
        /// </summary>
        /// <param name="query">IQueryable<ThemeComponentLink></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<ThemeComponentLink> WhereFilter(IQueryable<ThemeComponentLink> query, ThemeFilter filter)
        {
            if (filter.ThemeId.HasValue)
            {
                query = query.Where(cs => cs.ThemeId.Equals(filter.ThemeId));
            }
            return query;
        }

        #endregion

        #region 'Post'
        /// <summary>
        /// Add bulk data into theme component link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<ThemeComponentLinkResult>> AddAsync(ThemeComponentLinkVm model)
        {
            ValidateAdd(model);
            ThemeComponentLink entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await ThemeComponentLinkServices(model);
            await _repository.SaveAsync();
            entity.ThemeId = model!.Uid;
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add theme component services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ThemeComponentLinkServices(ThemeComponentLinkVm model)
        {
            if (model.ThemeComponents == null || !model.ThemeComponents.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await ThemeComponentLinkToBeAdded(model);
            await ThemeComponentToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add theme component services that are added during modify theme
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ThemeComponentLinkToBeAdded(ThemeComponentLinkVm model)
        {
            var newServicesToBeAdded = model.ThemeComponents!.Where(x => Guid.Empty.Equals(x.Uid));
            
            _repository.DbContext.ThemeComponentLink.AddRange(newServicesToBeAdded!.Select(x => ToThemeComponentLinkServiceLink(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing theme component link service that are modified during theme component update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ThemeComponentToBeUpdated(ThemeComponentLinkVm model)
        {
            var existingServicesToBeUpdated = model.ThemeComponents!.Where(x => !Guid.Empty.Equals(x.Uid));
            ThemeComponentLink themeComponentLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                themeComponentLink = (await _repository.DbContext.ThemeComponentLink.FindAsync(item.Uid))!;
                if (themeComponentLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(themeComponentLink);

                    if (item.IsDeleted)
                    {
                        themeComponentLink.IsDeleted = true;
                        themeComponentLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        themeComponentLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.ThemeComponentLink.Update(updatedEntity);
                    }

                }
            }
        }

        /// <summary>
        /// Get ThemeComponentLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private ThemeComponentLink ToThemeComponentLinkServiceLink(ThemeComponentLink x)
        {
            return new ThemeComponentLink()
            {
                ThemeId = x.ThemeId,
                ThemeComponentId = x.ThemeComponentId,
                Value = x.Value,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return theme component link to theme component result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<ThemeComponentLinkResult> ToEntityResult(ThemeComponentLink entity)
        {
            IQueryable<ThemeComponentLink>? themeComponentLink = _repository.DbContext.ThemeComponentLink
                   .AsQueryable()
                   .Where(a => a.ThemeId == entity.ThemeId);
            Themes? theme = _repository.DbContext.Themes.Where(t => t.Uid.Equals(entity.ThemeId)).FirstOrDefault();

            ThemeComponentLinkResult themeComponentResult = new(theme!)
            {
                Components = themeComponentLink.ToList(),
            };

            return new Result<ThemeComponentLinkResult>(themeComponentResult);
        }

        /// <summary>
        /// Return theme compoent to them component result result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override async Task<Result<ThemeComponentLinkResult>> GetByUidAsync(Guid uid)
        {
            Themes? theme = await _repository.DbContext.Themes.Where(c => c.Uid.Equals(uid)).FirstOrDefaultAsync();
            IQueryable<ThemeComponentLink>? themeComponentLink = _repository.DbContext.ThemeComponentLink.Where(c => c.ThemeId.Equals(uid) && !c.IsDeleted);

            if (theme == null)
            {
                throw new ValidationException(Message.NoThemeAvl);
            }

            ThemeComponentLinkResult themeComponentResult = new ThemeComponentLinkResult(theme)
            {
                Components = themeComponentLink.ToThemeComponentLinkList()
            };
            return new Result<ThemeComponentLinkResult>(themeComponentResult);
        }
        #endregion
    }
}
