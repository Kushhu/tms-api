// <copyright file="Menu.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>07-10-2024</date>
// <summary>Implementation of menu operation</summary>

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

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Menu Service
    /// </summary>
    public class MenuService : VmService<Menu, MenuItemVm, Filter, Result<MenuResult>>, IMenuService
    {
        #region 'Declaration'
        private readonly IMenuItemService _menuItemService;
        #endregion

        #region Constructor
        /// <summary>
        /// Constructor of the MenuService
        /// </summary>
        /// <param name="menuRepository"></param>
        /// <param name="callerService"></param>
        public MenuService(IRepository<Menu, TenantContext> menuRepository, ICallerService callerService, IMenuItemService menuItemService) : base(menuRepository, callerService)
        {
            _menuItemService = menuItemService;
        }
        #endregion

        #region Get
        /// <summary>
        /// Get list of the menu 
        /// </summary>
        /// <param name="filter">Object of the filter menu</param>
        /// <returns>List of the menu matching filter</returns>
        public override async Task<Result<MenuResult>> GetListAsync(Filter filter)
        {
            IQueryable<Menu> menus = (await GetAll()).Contains<Menu>(filter, WhereContains).Sort<Menu>(filter);

            IQueryable<MenuItem> menuItems = (await _menuItemService.GetAllAsync()).AsQueryable();

            return new Result<MenuResult>(
                totalCount: menus.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: from item in menus
                         join cq in menuItems on item.Uid equals cq.MenuId into menuGroup
                         select new MenuResult(item)
                         {
                             MenuItems = menuGroup.ToMenuItem()
                         });
        }

        /// <summary>
        /// Get menus
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Menu>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Menus.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Return Class to class result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override Task<Result<MenuResult>> GetByUidAsync(Guid uid)
        {
            Menu? menu = _repository.DbContext.Menus.Where(c => c.Uid.Equals(uid)).FirstOrDefault();
            if (menu == null)
            {
                throw new ValidationException(Message.NotFound);
            }

            return Task.FromResult(ToEntityResult(menu));
        }

        /// <summary>
        /// Filter menu
        /// </summary>
        /// <param name="query">IQueryable<menu></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Menu> WhereContains(IQueryable<Menu> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

        #region Add
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override async Task<Result<MenuResult>> AddAsync(MenuItemVm model)
        {
            ValidateAdd(model);

            await _repository.BeginTransaction();

            Menu entity = ToEntity(model);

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
        public override void ValidateAdd(MenuItemVm model)
        {
            base.ValidateAdd(model);
            CheckValidationMenuAsync(model).Wait();
        }
        #endregion

        #region Update
        /// <summary>
        /// Pre update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<MenuResult>> UpdateAsync(MenuItemVm model, Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id));
            }

            ValidateUpdate(model);

            await _repository.BeginTransaction();

            Menu entity = await _repository.GetAsync(id) ?? throw new ValidationException(Message.NotFound);

            await PreUpdateOperations(entity, model);

            entity = await _repository.UpdateWithoutSaveAsync(model.ToEntity(entity), id);

            ArgumentNullException.ThrowIfNull(entity, nameof(Menu));

            await _repository.CommitAsync();

            await PostUpdateOperations(entity, model);

            await MenuItemServices(model);

            return ToEntityResult(entity);
        }

        /// <summary>
        /// Validate entity before update
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(MenuItemVm model)
        {
            base.ValidateUpdate(model);
            CheckValidationMenuAsync(model, model.Uid).Wait();
        }

        #endregion

        #region Private functions
        /// <summary>
        /// Check requred validation
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task CheckValidationMenuAsync(MenuItemVm model, Guid? uid = null)
        {
            Menu? duplicateNameMenu = await _repository.DbContext.Menus
                                                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)
                                                    && x.Name == model.Name && (uid == null || x.Uid != uid));
            if (duplicateNameMenu != null)
            {
                throw new ValidationException(Message.DuplicateMenuName);
            }
            Menu? duplicateCodeMenu = await _repository.DbContext.Menus
                                                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)
                                                    && x.Code == model.Code && (uid == null || x.Uid != uid));
            if (duplicateCodeMenu != null)
            {
                throw new ValidationException(Message.DuplicateMenuCode);
            }
            Menu? isDefaultMenu = await _repository.DbContext.Menus
                                                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId) && x.IsDefault
                                                    && model.IsDefault && (uid == null || x.Uid != uid));
            if (isDefaultMenu != null)
            {
                throw new ValidationException(Message.DuplicateDefaultMenu);
            }
            Menu? duplicateSortMenu = await _repository.DbContext.Menus
                                                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)
                                                    && x.Sort == model.Sort && (uid == null || x.Uid != uid));
            if(duplicateSortMenu != null)
            {
                throw new ValidationException(Message.DuplicateMenuSort);
            }
        }

        /// <summary>
        /// Add Menu Item services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuItemServices(MenuItemVm model)
        {
            if (model.MenuItems == null || !model.MenuItems.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await MenuItemsToBeAdded(model);
            await MenuItemsToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add menu item services that are added during modify Menu
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuItemsToBeAdded(MenuItemVm model)
        {
            var newServicesToBeAdded = model.MenuItems!.Where(x => Guid.Empty.Equals(x.Uid));

            _repository.DbContext.MenuItems.AddRange(newServicesToBeAdded!.Select(x => ToMenuItemService(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing menu items service that are modified during menu item update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuItemsToBeUpdated(MenuItemVm model)
        {
            var existingServicesToBeUpdated = model.MenuItems!.Where(x => !Guid.Empty.Equals(x.Uid));
            MenuItem menuItem;

            foreach (var item in existingServicesToBeUpdated)
            {
                menuItem = (await _repository.DbContext.MenuItems.FindAsync(item.Uid))!;
                if (menuItem != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(menuItem);

                    if (item.IsDeleted)
                    {
                        menuItem.IsDeleted = true;
                        menuItem.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        menuItem.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.MenuItems.Update(menuItem);
                    }

                }
            }
        }

        /// <summary>
        /// Get MenuItem object
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        private MenuItem ToMenuItemService(MenuItem x)
        {
            return new MenuItem()
            {
                Name = x.Name,
                Label = x.Label,
                MenuId = x.MenuId,
                Code = x.Code,
                Icon = x.Icon,
                Url = x.Url,
                Sort = x.Sort,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return menu to menu result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<MenuResult> ToEntityResult(Menu entity)
        {
            IQueryable<MenuItem>? menuItems = _repository.DbContext.MenuItems
                   .AsQueryable()
                   .Where(a => a.MenuId == entity.Uid && !a.IsDeleted);

            MenuResult menuResult = new(entity!)
            {
                MenuItems = menuItems.ToList(),
            };

            return new Result<MenuResult>(menuResult);
        }
        #endregion
    }
}