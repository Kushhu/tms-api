// <copyright file="MenuTemplateComponentPermissionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-03-2025</date>
// <summary>Implementation of menu template component permission operation</summary>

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
    /// Implementation of the menu template component permission Service
    /// </summary>
    public class MenuTemplateComponentPermissionService : VmService<MenuTemplateComponentPermission, MenuTemplateComponentPermissionVm, TemplatePermissionFilter, Result<MenuTemplateComponentPermissionResult>>, IMenuTemplateComponentPermissionService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuTemplateComponentPermissionService
        /// </summary>
        /// <param name="menuTemplateActionPermissionRepository"></param>
        /// <param name="callerService"></param>
        public MenuTemplateComponentPermissionService(IRepository<MenuTemplateComponentPermission, TenantContext> menuTemplateActionPermissionRepository, ICallerService callerService)
            : base(menuTemplateActionPermissionRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the menu template compnent permission 
        /// </summary>
        /// <param name="filter">Object of the filter menu template page link filter</param>
        /// <returns>List of the menu template page link matching filter</returns>
        public override async Task<Result<MenuTemplateComponentPermissionResult>> GetListAsync(TemplatePermissionFilter filter)
        {
            IQueryable<MenuTemplateComponentPermission> query = (await GetAll())
                .Filter<MenuTemplateComponentPermission, TemplatePermissionFilter>(filter, WhereFilter)
                                                .Contains<MenuTemplateComponentPermission>(filter, WhereContains)
                                                .Sort<MenuTemplateComponentPermission>(filter);

            MenuTemplatePageLink? page = _repository.DbContext.MenuTemplatePageLink.Where(t => t.Uid.Equals(filter.MenuTemplatePageLinkId)).FirstOrDefault();

            return new Result<MenuTemplateComponentPermissionResult>(
                        entity: new MenuTemplateComponentPermissionResult(page!)
                        {
                            MenuTemplateComponentPermission = query.ToList()
                        });
        }

        /// <summary>
        /// Get menu template component permission
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<MenuTemplateComponentPermission>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.MenuTemplateComponentPermission.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter menu template component permission
        /// </summary>
        /// <param name="query">IQueryable<MenuTemplateComponentPermission></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<MenuTemplateComponentPermission> WhereContains(IQueryable<MenuTemplateComponentPermission> query, string k)
        {
            return query.Where(x => (
                x.MenuTemplatePageLinkId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter menu template component permission
        /// </summary>
        /// <param name="query">IQueryable<MenuTemplateComponentPermission></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<MenuTemplateComponentPermission> WhereFilter(IQueryable<MenuTemplateComponentPermission> query, TemplatePermissionFilter filter)
        {
            query = query.Where(cs => cs.MenuTemplatePageLinkId.Equals(filter.MenuTemplatePageLinkId));
            return query;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Add bulk data into menu template component permission
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<MenuTemplateComponentPermissionResult>> AddAsync(MenuTemplateComponentPermissionVm model)
        {
            ValidateAdd(model);
            MenuTemplateComponentPermission entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await MenuTemplateComponentPermissionServices(model);
            await _repository.SaveAsync();
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add menu template component permission services to add or update data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuTemplateComponentPermissionServices(MenuTemplateComponentPermissionVm model)
        {
            if (model.MenuTemplateComponentPermission == null || !model.MenuTemplateComponentPermission.Any())
            {
                await Task.CompletedTask;
                return;
            }
            await MenuTemplateComponentPermissionToBeAdded(model);
            await MenuTemplateComponentPermissionToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add menu template component permission
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuTemplateComponentPermissionToBeAdded(MenuTemplateComponentPermissionVm model)
        {
            var newServicesToBeAdded = model.MenuTemplateComponentPermission!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.MenuTemplateComponentPermission.AddRange(newServicesToBeAdded!.Select(x => ToMenuTemplateComponentPermissionService(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing menu template component permission
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuTemplateComponentPermissionToBeUpdated(MenuTemplateComponentPermissionVm model)
        {
            var existingServicesToBeUpdated = model.MenuTemplateComponentPermission!.Where(x => !Guid.Empty.Equals(x.Uid));
            MenuTemplateComponentPermission menuTemplateComponentPermission;

            foreach (var item in existingServicesToBeUpdated)
            {
                menuTemplateComponentPermission = (await _repository.DbContext.MenuTemplateComponentPermission.FindAsync(item.Uid))!;
                if (menuTemplateComponentPermission != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(menuTemplateComponentPermission);

                    if (item.IsDeleted)
                    {
                        menuTemplateComponentPermission.IsDeleted = true;
                        menuTemplateComponentPermission.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        menuTemplateComponentPermission.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.MenuTemplateComponentPermission.Update(updatedEntity);
                    }

                }
            }
        }

        /// <summary>
        /// Get MenuTemplateComponentPermission object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private MenuTemplateComponentPermission ToMenuTemplateComponentPermissionService(MenuTemplateComponentPermission x)
        {
            return new MenuTemplateComponentPermission()
            {
                MenuTemplatePageLinkId = x.MenuTemplatePageLinkId,
                ComponentCode = x.ComponentCode,
                ComponentId = x.ComponentId,
                RoleId = x.RoleId,
                PermissionAllow = x.PermissionAllow,
                Uid = x.Uid,
                CreatedBy = _callerService.UserUid,
                CreatedOn = x.CreatedOn,
                UpdatedBy = _callerService.UserUid,
                UpdatedOn = x.UpdatedOn,
                IsDeleted = x.IsDeleted,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return menu template component permission to menu template component permission result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>MenuTemplateComponentPermissionResult with list of menu template component permission and template detail </returns>
        public override Result<MenuTemplateComponentPermissionResult> ToEntityResult(MenuTemplateComponentPermission entity)
        {
            MenuTemplateComponentPermissionResult menuTemplatePAgeLinkResult = CreateMenuTemplateComponentPermissionResult(entity.MenuTemplatePageLinkId);
            return new Result<MenuTemplateComponentPermissionResult>(menuTemplatePAgeLinkResult);
        }

        /// <summary>
        /// Return menu template component permission to menu template component permission result
        /// </summary>
        /// <param name="uid">Unique identifier of the menu template component permission</param>
        /// <returns>MenuTemplateComponentPermissionResult with list of menu template component permission and template detail </returns>
        public override async Task<Result<MenuTemplateComponentPermissionResult>> GetByUidAsync(Guid uid)
        {
            MenuTemplateComponentPermission? menuTemplateComponentPermission = await _repository.DbContext.MenuTemplateComponentPermission
                .Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.Uid.Equals(uid))
                .FirstOrDefaultAsync();
            if (menuTemplateComponentPermission == null)
            {
                throw new ValidationException(Message.PageNotFound);
            }

            MenuTemplateComponentPermissionResult menuTemplatePAgeLinkResult = CreateMenuTemplateComponentPermissionResult(menuTemplateComponentPermission.MenuTemplatePageLinkId);
            return new Result<MenuTemplateComponentPermissionResult>(menuTemplatePAgeLinkResult);
        }

        /// <summary>
        /// Return a MenuTemplateCompoentPermission object containing menu template detail and menu template component permission data
        /// </summary>
        /// <param name="menuTemplatePageLinkId">Unique identifier of the menu template page link</param>
        /// <returns>Returns an instance of MenuTemplateComponentPermissionResult contain template detail and template component permission data</returns>
        public MenuTemplateComponentPermissionResult CreateMenuTemplateComponentPermissionResult(Guid menuTemplatePageLinkId)
        {
            List<MenuTemplateComponentPermission>? menuTemplateComponentPermission = _repository.DbContext.MenuTemplateComponentPermission
                .Where(a => !a.IsDeleted && a.TenantId.Equals(_callerService.TenantId) && a.MenuTemplatePageLinkId == menuTemplatePageLinkId)
                .ToList();

            MenuTemplatePageLink? menuTemplatePageLink = _repository.DbContext.MenuTemplatePageLink
                .Where(t => !t.IsDeleted && t.TenantId.Equals(_callerService.TenantId) && t.Uid.Equals(menuTemplatePageLinkId))
                .FirstOrDefault();

            MenuTemplateComponentPermissionResult menuTemplateComponentPermissionResult = new MenuTemplateComponentPermissionResult(menuTemplatePageLink ?? new MenuTemplatePageLink())
            {
                MenuTemplateComponentPermission = menuTemplateComponentPermission.ToList()
            };
            return menuTemplateComponentPermissionResult;
        }
        #endregion
    }
}
