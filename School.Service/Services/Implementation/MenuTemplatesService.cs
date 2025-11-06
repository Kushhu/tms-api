// <copyright file="MenuTemplatesService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Implementation of menu template interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Constants;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the menu template interface
    /// </summary>
    public class MenuTemplatesService : VmService<MenuTemplates, MenuTemplates, Filter, Result<MenuTemplates>>, IMenuTemplatesService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuTemplatesService
        /// </summary>
        /// <param name="menuTemplateRepository"></param>
        /// <param name="callerService"></param>
        public MenuTemplatesService(IRepository<MenuTemplates, TenantContext> menuTemplateRepository, ICallerService callerService)
            : base(menuTemplateRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the menu template
        /// </summary>
        /// <param name="filter">Object of the filter menu template</param>
        /// <returns>List of the menu template matching filter</returns>
        public override async Task<Result<MenuTemplates>> GetListAsync(Filter filter)
        {
            IQueryable<MenuTemplates> query = (await GetAll())
                                                .Contains<MenuTemplates>(filter, WhereContains)
                                                .Sort<MenuTemplates>(filter);

            return new Result<MenuTemplates>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<MenuTemplates>(filter));
        }

        /// <summary>
        /// Get menu template
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<MenuTemplates>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.MenuTemplates.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter menu template
        /// </summary>
        /// <param name="query">IQueryable<MenuTemplates></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<MenuTemplates> WhereContains(IQueryable<MenuTemplates> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

        #region Post
        /// <summary>
        /// Validate entity before post
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(MenuTemplates model)
        {
            base.ValidateAdd(model);
            ValidateMenuTemplate(model).Wait();
        }
        #endregion

        #region Put
        /// <summary>
        /// Validate entity before update
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(MenuTemplates model)
        {
            base.ValidateUpdate(model);
            ValidateMenuTemplate(model, model.Uid).Wait();
        }
        #endregion

        #region Private Functions
        /// <summary>
        /// Validate data before add or update to remove duplications
        /// </summary>
        /// <param name="menuTemplate"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        private async Task ValidateMenuTemplate(MenuTemplates template, Guid? uid = null)
        {
            List<MenuTemplates>? menuTemplates = _repository.DbContext.MenuTemplates.Where(m => !m.IsDeleted && (uid == null || m.Uid != uid)).ToList();

            if (menuTemplates.Any(m => m.IsDefault) && template.IsDefault)
            {
                throw new ValidationException(Message.DefaultMenuTemplate);
            }

            if (menuTemplates.Any(m => m.Name.Equals(template.Name)))
            {
                throw new ValidationException(Message.DuplicateMenuTemplateName);
            }

            if(menuTemplates.Any(m => m.Code.Equals(template.Code)))
            {
                throw new ValidationException(Message.DuplicateMenuTemplateCode);
            }
        }
        #endregion
    }
}
