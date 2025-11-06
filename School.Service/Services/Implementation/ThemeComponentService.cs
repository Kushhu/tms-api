// <copyright file="ThemeComponentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Implementation of theme component operation</summary>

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

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Theme Component Service
    /// </summary>
    public class ThemeComponentService : VmService<ThemeComponent, ThemeComponent, Filter, Result<ThemeComponent>>, IThemeComponentService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ThemeComponentService
        /// </summary>
        /// <param name="themeComponentRepository"></param>
        /// <param name="callerService"></param>
        public ThemeComponentService(IRepository<ThemeComponent, TenantContext> themeComponentRepository, ICallerService callerService)
            : base(themeComponentRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the theme component 
        /// </summary>
        /// <param name="filter">Object of the filter theme component</param>
        /// <returns>List of the theme component matching filter</returns>
        public override async Task<Result<ThemeComponent>> GetListAsync(Filter filter)
        {
            IQueryable<ThemeComponent> query = (await GetAll())
                                                .Contains<ThemeComponent>(filter, WhereContains)
                                                .Sort<ThemeComponent>(filter);

            return new Result<ThemeComponent>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ThemeComponent>(filter));
        }

        /// <summary>
        /// Get theme components
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ThemeComponent>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ThemeComponent.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter theme component
        /// </summary>
        /// <param name="query">IQueryable<Themes></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ThemeComponent> WhereContains(IQueryable<ThemeComponent> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

        #region 'Post'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(ThemeComponent model)
        {
            base.ValidateAdd(model);
            CheckValidationThemeComponentAsync(model).Wait();
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before update
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(ThemeComponent model)
        {
            base.ValidateUpdate(model);
            CheckValidationThemeComponentAsync(model, model.Uid).Wait();
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Check requred validation
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task CheckValidationThemeComponentAsync(ThemeComponent model, Guid? uid = null)
        {
            ThemeComponent? duplicateNameThemeComponent = await _repository.DbContext.ThemeComponent
                                                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)
                                                    && x.Name == model.Name && (uid == null || x.Uid != uid));
            if (duplicateNameThemeComponent != null)
            {
                throw new ValidationException(Message.DuplicateThemeName);
            }
            ThemeComponent? duplicateCodeThemeComponent = await _repository.DbContext.ThemeComponent
                                                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)
                                                    && x.Code == model.Code && (uid == null || x.Uid != uid));
            if (duplicateCodeThemeComponent != null)
            {
                throw new ValidationException(Message.DuplicateThemeComponentCode);
            }
        }
        #endregion
    }
}
