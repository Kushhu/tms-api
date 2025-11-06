// <copyright file="MenuItemComponentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>15-10-2024</date>
// <summary>Implementation of menu item component link operation</summary>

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
    /// Implementation of the Menu Item Component Link Service
    /// </summary>
    public class MenuItemComponentLinkService : VmService<MenuItemComponentLink, MenuItemComponentLinkVm, MenuItemFilter, Result<MenuItemComponentLinkResult>>, IMenuItemComponentLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuItemComponentLinkService
        /// </summary>
        /// <param name="menuItemComponentLinkRepository"></param>
        /// <param name="callerService"></param>
        public MenuItemComponentLinkService(IRepository<MenuItemComponentLink, TenantContext> menuItemComponentLinkRepository, ICallerService callerService)
            : base(menuItemComponentLinkRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the menu item component link 
        /// </summary>
        /// <param name="filter">Object of the filter menu component</param>
        /// <returns>List of the menu  item component link matching filter</returns>
        public override async Task<Result<MenuItemComponentLinkResult>> GetListAsync(MenuItemFilter filter)
        {
            IQueryable<MenuItemComponentLink> query = (await GetAll())
                .Filter<MenuItemComponentLink, MenuItemFilter>(filter, WhereFilter)
                                                .Contains<MenuItemComponentLink>(filter, WhereContains)
                                                .Sort<MenuItemComponentLink>(filter);

            MenuItem? menuItem = _repository.DbContext.MenuItems.Where(t => t.Uid.Equals(filter.MenuItemId)).FirstOrDefault();

            return new Result<MenuItemComponentLinkResult>(
                        entity: new MenuItemComponentLinkResult(menuItem!)
                        {
                            Components = query.ToList()
                        });
        }

        /// <summary>
        /// Get menu item component link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<MenuItemComponentLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.MenuItemComponentLinks.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter menu item component
        /// </summary>
        /// <param name="query">IQueryable<Medium></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<MenuItemComponentLink> WhereContains(IQueryable<MenuItemComponentLink> query, string k)
        {
            return query.Where(x => (
                x.MenuItemId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter menu item component link
        /// </summary>
        /// <param name="query">IQueryable<MenuItemComponentLink></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<MenuItemComponentLink> WhereFilter(IQueryable<MenuItemComponentLink> query, MenuItemFilter filter)
        {
            if (filter.MenuItemId.HasValue)
            {
                query = query.Where(cs => cs.MenuItemId.Equals(filter.MenuItemId));
            }
            return query;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Add bulk data into menu item component link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<MenuItemComponentLinkResult>> AddAsync(MenuItemComponentLinkVm model)
        {
            ValidateAdd(model);
            MenuItemComponentLink entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await MenuItemComponentLinkServices(model);
            await _repository.SaveAsync();
            entity.MenuItemId = model!.MenuItemId;
            return ToEntityResult(entity);
        }


        #endregion


        #region 'Private Functions'
        /// <summary>
        /// Add menu item component services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuItemComponentLinkServices(MenuItemComponentLinkVm model)
        {
            if (model.Components == null || !model.Components.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await MenuItemComponentLinkToBeAdded(model);
            await MenuItemComponentToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add menu item component services that are added during modify menu
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuItemComponentLinkToBeAdded(MenuItemComponentLinkVm model)
        {
            var newServicesToBeAdded = model.Components!.Where(x => Guid.Empty.Equals(x.Uid));

            _repository.DbContext.MenuItemComponentLinks.AddRange(newServicesToBeAdded!.Select(x => ToMenuItemComponentLinkService(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing menu item component link service that are modified during menu item component update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuItemComponentToBeUpdated(MenuItemComponentLinkVm model)
        {
            var existingServicesToBeUpdated = model.Components!.Where(x => !Guid.Empty.Equals(x.Uid));
            MenuItemComponentLink menuItemComponentLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                menuItemComponentLink = (await _repository.DbContext.MenuItemComponentLinks.FindAsync(item.Uid))!;
                if (menuItemComponentLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(menuItemComponentLink);

                    if (item.IsDeleted)
                    {
                        menuItemComponentLink.IsDeleted = true;
                        menuItemComponentLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        menuItemComponentLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.MenuItemComponentLinks.Update(updatedEntity);
                    }

                }
            }
        }

        /// <summary>
        /// Get MenuItemComponentLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private MenuItemComponentLink ToMenuItemComponentLinkService(MenuItemComponentLink x)
        {
            return new MenuItemComponentLink()
            {
                MenuItemId = x.MenuItemId,
                MenuComponentId = x.MenuComponentId,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return menu item component link to menu item component result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<MenuItemComponentLinkResult> ToEntityResult(MenuItemComponentLink entity)
        {
            IQueryable<MenuItemComponentLink>? menuItemComponentLinks = _repository.DbContext.MenuItemComponentLinks
                   .AsQueryable()
                   .Where(a => a.MenuItemId == entity.MenuItemId);
            MenuItem? menuItem = _repository.DbContext.MenuItems.Where(t => t.Uid.Equals(entity.MenuItemId)).FirstOrDefault();

            MenuItemComponentLinkResult menuItemComponentLinkResult = new(menuItem!)
            {
                Components = menuItemComponentLinks.ToList(),
            };

            return new Result<MenuItemComponentLinkResult>(menuItemComponentLinkResult);
        }

        /// <summary>
        /// Return menu item compoent to them component result result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override async Task<Result<MenuItemComponentLinkResult>> GetByUidAsync(Guid uid)
        {
            MenuItem? menuItem = await _repository.DbContext.MenuItems.Where(c => c.Uid.Equals(uid)).FirstOrDefaultAsync();
            IQueryable<MenuItemComponentLink>? menuItemComponentLink = _repository.DbContext.MenuItemComponentLinks.Where(c => c.MenuItemId.Equals(uid) && !c.IsDeleted);

            if (menuItem == null)
            {
                throw new ValidationException(Message.NoMenuItemAvl);
            }

            MenuItemComponentLinkResult menuItemComponentLinkResult = new MenuItemComponentLinkResult(menuItem)
            {
                Components = menuItemComponentLink.ToList()
            };
            return new Result<MenuItemComponentLinkResult>(menuItemComponentLinkResult);
        }
        #endregion
    }
}
