// <copyright file="MenuComponent.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>14-10-2024</date>
// <summary>Implementation of menu component operation</summary>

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

namespace School.Tenant.Service.Services
{
    /// <summary>
    /// Implementation of the Menu Component Service
    /// </summary>
    public class MenuComponentService : VmService<MenuComponent, MenuComponent, Filter, Result<MenuComponent>>, IMenuComponentService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuComponentService
        /// </summary>
        /// <param name="menuComponentRepository"></param>
        /// <param name="callerService"></param>
        public MenuComponentService(IRepository<MenuComponent, TenantContext> menuComponentRepository, ICallerService callerService)
            : base(menuComponentRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the menu component
        /// </summary>
        /// <param name="filter">Object of the filter menu component</param>
        /// <returns>List of the menu component matching filter</returns>
        public override async Task<Result<MenuComponent>> GetListAsync(Filter filter)
        {
            IQueryable<MenuComponent> query = (await GetAll())
                                                .Contains<MenuComponent>(filter, WhereContains)
                                                .Sort<MenuComponent>(filter);

            return new Result<MenuComponent>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<MenuComponent>(filter));
        }

        /// <summary>
        /// Get menu component
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<MenuComponent>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.MenuComponets.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter menu component
        /// </summary>
        /// <param name="query">IQueryable<Medium></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<MenuComponent> WhereContains(IQueryable<MenuComponent> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(MenuComponent model)
        {
            base.ValidateAdd(model);
            CheckForDuplicate(model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre update option trigger
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override void ValidateUpdate(MenuComponent model)
        {
            base.ValidateUpdate(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(MenuComponent entity, MenuComponent model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicate(model, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name & code
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckForDuplicate(MenuComponent entity, Guid? uid = null)
        {
            MenuComponent? duplicateMenuComponentName = _repository.DbContext.MenuComponets.Where(m=> !m.IsDeleted && m.Name!.Equals(entity.Name) && m.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || m.Uid != uid.Value)).FirstOrDefault();
            if (duplicateMenuComponentName != null)
            {
                throw new ValidationException(Message.DuplicateMenuComponentName);
            }

            MenuComponent? duplicateMenuComponentCode = _repository.DbContext.MenuComponets.Where(m => !m.IsDeleted && m.Code!.Equals(entity.Code) && m.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || m.Uid != uid.Value)).FirstOrDefault();
            if (duplicateMenuComponentCode != null)
            {
                throw new ValidationException(Message.DuplicateMenuComponentCode);
            }
        }
        #endregion
    }
}
