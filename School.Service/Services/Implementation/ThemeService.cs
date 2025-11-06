// <copyright file="ThemeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-07-2024</date>
// <summary>Implementation of theme operation</summary>

using Microsoft.EntityFrameworkCore;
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
using static School.Data.Queries.QueryBase;
using School.Core.Extention;
using School.Data.ViewModels;
using School.Core.Extentions;
using School.Data.Helpers;
using School.Data.Enums;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Theme Service
    /// </summary>
    public class ThemeService : VmService<Themes, ThemeComponentLinkVm, Filter, Result<ThemeResult>>, IThemeService
    {
        #region 'Declaration'
        private readonly IThemeComponentLinkService _themeComponentLinkService;
        private readonly ISchoolService _schoolService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the ThemeService
        /// </summary>
        /// <param name="themeRepository"></param>
        /// <param name="callerService"></param>
        public ThemeService(IRepository<Themes, TenantContext> themeRepository, ICallerService callerService, IThemeComponentLinkService themeComponentLinkService,ISchoolService schoolService)
            : base(themeRepository, callerService)
        {
            _themeComponentLinkService = themeComponentLinkService;
            _schoolService = schoolService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the theme 
        /// </summary>
        /// <param name="filter">Object of the filter theme</param>
        /// <returns>List of the theme matching filter</returns>
        public override async Task<Result<ThemeResult>> GetListAsync(Filter filter)
        {
            IQueryable<Themes> query = (await GetAll())
                                                .Contains<Themes>(filter, WhereContains)
                                                .Sort<Themes>(filter);

            IQueryable<ThemeComponentLink> queryComponentLink = _repository.DbContext.ThemeComponentLink.Where(x=>!x.IsDeleted);

            if (nameof(Roles.Kwiq)!= _callerService.Role)
            {
                School.Data.Entities.School school = (await _schoolService.GetAllAsync()).Where(x => !x.IsDeleted && x.Uid.Equals(_callerService.TenantId)).FirstOrDefault();
                query = query.Where(y => !y.IsDeleted && y.Uid.Equals(school.ThemeId));
            }

            return new Result<ThemeResult>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: from item in query
                         join cq in queryComponentLink on item.Uid equals cq.ThemeId into themeGroup
                         select new ThemeResult(item)
                         {
                             ThemeComponents = themeGroup.ToThemeComponentLinkList()
                         });
        }

        /// <summary>
        /// Get themes
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Themes>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Themes.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter theme
        /// </summary>
        /// <param name="query">IQueryable<Themes></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Themes> WhereContains(IQueryable<Themes> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }

        /// <summary>
        /// Return Class to class result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override Task<Result<ThemeResult>> GetByUidAsync(Guid uid)
        {
            Themes? theme = _repository.DbContext.Themes.Where(c => c.Uid.Equals(uid)).FirstOrDefault();
            if (theme == null)
            {
                throw new ValidationException(Message.NotFound);
            }

            return Task.FromResult(ToEntityResult(theme));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>

        public override async Task<Result<ThemeResult>> AddAsync(ThemeComponentLinkVm model)
        {
            ValidateAdd(model);

            await _repository.BeginTransaction();

            Themes entity = ToEntity(model);

            await PreAddOperations(entity, model);

            entity = await _repository.AddWithoutSaveAsync(entity);

            await _repository.CommitAsync();

            await PostAddOperations(entity, model);

            return ToEntityResult(entity);
        }

        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(ThemeComponentLinkVm model)
        {
            base.ValidateAdd(model);
            CheckValidationThemeAsync(model).Wait();
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<ThemeResult>> UpdateAsync(ThemeComponentLinkVm model, Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id));
            }

            ValidateUpdate(model);

            await _repository.BeginTransaction();

            Themes entity = await _repository.GetAsync(id) ?? throw new ValidationException(Message.NotFound);

            await PreUpdateOperations(entity, model);

            entity = await _repository.UpdateWithoutSaveAsync(model.ToEntity(entity), id);

            ArgumentNullException.ThrowIfNull(entity, nameof(Themes));

            await _repository.CommitAsync();

            await PostUpdateOperations(entity, model);

            await ThemeComponentLinkServices(model);

            return ToEntityResult(entity);
        }

        /// <summary>
        /// Validate entity before update
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(ThemeComponentLinkVm model)
        {
            base.ValidateUpdate(model);
            CheckValidationThemeAsync(model, model.Uid).Wait();
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Check requred validation
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task CheckValidationThemeAsync(ThemeComponentLinkVm model, Guid? uid = null)
        {
            Themes? duplicateNameTheme = await _repository.DbContext.Themes
                                                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)
                                                    && x.Name == model.Name && (uid == null || x.Uid != uid));
            if (duplicateNameTheme != null)
            {
                throw new ValidationException(Message.DuplicateThemeName);
            }
            Themes? duplicateCodeTheme = await _repository.DbContext.Themes
                                                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)
                                                    && x.Code == model.Code && (uid == null || x.Uid != uid));
            if (duplicateCodeTheme != null)
            {
                throw new ValidationException(Message.DuplicateThemeCode);
            }
            Themes? isDefaultTheme = await _repository.DbContext.Themes
                                                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId) && x.IsDefault
                                                    && model.IsDefault && (uid == null || x.Uid != uid));
            if (isDefaultTheme != null)
            {
                throw new ValidationException(Message.DuplicateDefaultTheme);
            }
        }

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
        public override Result<ThemeResult> ToEntityResult(Themes entity)
        {
            IQueryable<ThemeComponentLink>? themeComponentLink = _repository.DbContext.ThemeComponentLink
                   .AsQueryable()
                   .Where(a => a.ThemeId == entity.Uid && !a.IsDeleted);

            ThemeResult themeComponentResult = new(entity!)
            {
                ThemeComponents = themeComponentLink.ToList(),
            };

            return new Result<ThemeResult>(themeComponentResult);
        }
        #endregion
    }
}
