//< copyright file = "MenuItemService.cs" company = "Kwiqwork Tech Studio LLP" >
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>yash</author>
// <date>07-10-2024</date>
// <summary>Implementation of menu item operation</summary>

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
    /// Implementation of the Menu Item Service
    /// </summary>
    public class MenuItemService : VmService<MenuItem, MenuItem, MenuItemFilter, Result<MenuItem>>, IMenuItemService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuItemService
        /// </summary>
        /// <param name="menuItemRepository"></param>
        /// <param name="callerService"></param>
        public MenuItemService(IRepository<MenuItem, TenantContext> menuItemRepository, ICallerService callerService)
            : base(menuItemRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the Menu Item
        /// </summary>
        /// <param name="filter">Object of the filter Menu Item</param>
        /// <returns>List of the menu item matching filter</returns>
        public override async Task<Result<MenuItem>> GetListAsync(MenuItemFilter filter)
        {
            IQueryable<MenuItem> query = (await GetAll())
                                                .Filter<MenuItem, MenuItemFilter>(filter, WhereFilter)
                                                .Contains<MenuItem>(filter, WhereContains)
                                                .Sort<MenuItem>(filter);

            return new Result<MenuItem>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<MenuItem>(filter));
        }

        /// <summary>
        /// Get menu items
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<MenuItem>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.MenuItems.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter menu item
        /// </summary>
        /// <param name="query">IQueryable<MenuItem></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<MenuItem> WhereContains(IQueryable<MenuItem> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }

        public override IQueryable<MenuItem> WhereFilter(IQueryable<MenuItem> query, MenuItemFilter filter)
        {
            if(filter.MenuId.HasValue)
            {
                query = query.Where(m => m.MenuId.Equals(filter.MenuId));
            }
            return query;
        }
        #endregion

        #region Post
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(MenuItem model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateAsync(model);
        }
        #endregion

        #region Update
        /// <summary>
        /// Pre update option trigger
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override void ValidateUpdate(MenuItem model)
        {
            base.ValidateUpdate(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(MenuItem entity, MenuItem model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicateAsync(model, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckForDuplicateAsync(MenuItem entity, Guid? uid = null)
        {
            MenuItem? duplicateMenuItemCode = _repository.DbContext.MenuItems.Where(f => !f.IsDeleted && f.Code!.Equals(entity.Code) && f.MenuId.Equals(entity.MenuId) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (duplicateMenuItemCode != null)
            {
                throw new ValidationException(Message.DuplicateMenuItemCode);
            }
            MenuItem? duplicateMenuItemSort = _repository.DbContext.MenuItems.Where(f => !f.IsDeleted && f.Sort!.Equals(entity.Sort) && f.MenuId.Equals(entity.MenuId) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if(duplicateMenuItemSort != null)
            {
                throw new ValidationException(Message.DuplicateMenuItemSort);
            }
            MenuItem? duplicateMenuItemName = _repository.DbContext.MenuItems.Where(f => !f.IsDeleted && f.Name!.Equals(entity.Name) && f.MenuId.Equals(entity.MenuId) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (duplicateMenuItemName != null)
            {
                throw new ValidationException(Message.DuplicateMenuItemName);
            }
        }
        #endregion
    }
}