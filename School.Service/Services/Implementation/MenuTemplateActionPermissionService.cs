// <copyright file="MenuTemplatePageLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Implementation of menu template action permission operation</summary>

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
    /// Implementation of the menu template action permission Service
    /// </summary>
    public class MenuTemplateActionPermissionService : VmService<MenuTemplateActionPermission, MenuTemplateActionPermissionVm, TemplatePermissionFilter, Result<MenuTemplateActionPermissionResult>>, IMenuTemplateActionPermissionService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuTemplateActionPermissionService
        /// </summary>
        /// <param name="menuTemplateActionPermissionRepository"></param>
        /// <param name="callerService"></param>
        public MenuTemplateActionPermissionService(IRepository<MenuTemplateActionPermission, TenantContext> menuTemplateActionPermissionRepository, ICallerService callerService)
            : base(menuTemplateActionPermissionRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the menu template action permission 
        /// </summary>
        /// <param name="filter">Object of the filter menu template action permission filter</param>
        /// <returns>List of the menu template action permission matching filter</returns>
        public override async Task<Result<MenuTemplateActionPermissionResult>> GetListAsync(TemplatePermissionFilter filter)
        {
            IQueryable<MenuTemplateActionPermission> query = (await GetAll())
                .Filter<MenuTemplateActionPermission, TemplatePermissionFilter>(filter, WhereFilter)
                                                .Contains<MenuTemplateActionPermission>(filter, WhereContains)
                                                .Sort<MenuTemplateActionPermission>(filter);

            MenuTemplatePageLink? page = _repository.DbContext.MenuTemplatePageLink.Where(t => t.Uid.Equals(filter.MenuTemplatePageLinkId)).FirstOrDefault();

            return new Result<MenuTemplateActionPermissionResult>(
                        entity: new MenuTemplateActionPermissionResult(page!)
                        {
                            MenuTemplateActionPermission = query.ToList()
                        });
        }

        /// <summary>
        /// Get menu template action permission
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<MenuTemplateActionPermission>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.MenuTemplateActionPermission.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter menu template action permission
        /// </summary>
        /// <param name="query">IQueryable<MenuTemplateActionPermission></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<MenuTemplateActionPermission> WhereContains(IQueryable<MenuTemplateActionPermission> query, string k)
        {
            return query.Where(x => (
                x.MenuTemplatePageLinkId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter menu template action permisssion
        /// </summary>
        /// <param name="query">IQueryable<MenuTemplateActionPermission></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<MenuTemplateActionPermission> WhereFilter(IQueryable<MenuTemplateActionPermission> query, TemplatePermissionFilter filter)
        {
            query = query.Where(cs => cs.MenuTemplatePageLinkId.Equals(filter.MenuTemplatePageLinkId));
            return query;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Add bulk data into menu template action permission
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<MenuTemplateActionPermissionResult>> AddAsync(MenuTemplateActionPermissionVm model)
        {
            ValidateAdd(model);
            MenuTemplateActionPermission entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await MenuTemplateActionPermissionServices(model);
            await _repository.SaveAsync();
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add menu template action permission services to add or update data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuTemplateActionPermissionServices(MenuTemplateActionPermissionVm model)
        {
            if (model.MenuTemplateActionPermission == null || !model.MenuTemplateActionPermission.Any())
            {
                await Task.CompletedTask;
                return;
            }
            await MenuTemplateActionPermissionToBeAdded(model);
            await MenuTemplateActionPermissionToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add menu template action permission
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuTemplateActionPermissionToBeAdded(MenuTemplateActionPermissionVm model)
        {
            var newServicesToBeAdded = model.MenuTemplateActionPermission!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.MenuTemplateActionPermission.AddRange(newServicesToBeAdded!.Select(x => ToMenuTemplateActionPermissionService(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing menu template action permission
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuTemplateActionPermissionToBeUpdated(MenuTemplateActionPermissionVm model)
        {            
            var existingServicesToBeUpdated = model.MenuTemplateActionPermission!.Where(x => !Guid.Empty.Equals(x.Uid));
            MenuTemplateActionPermission menuTemplateActionPermission;

            foreach (var item in existingServicesToBeUpdated)
            {
                menuTemplateActionPermission = (await _repository.DbContext.MenuTemplateActionPermission.FindAsync(item.Uid))!;
                if (menuTemplateActionPermission != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(menuTemplateActionPermission);

                    if (item.IsDeleted)
                    {
                        menuTemplateActionPermission.IsDeleted = true;
                        menuTemplateActionPermission.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        menuTemplateActionPermission.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.MenuTemplateActionPermission.Update(updatedEntity);
                    }

                }
            }
        }

        /// <summary>
        /// Get MenuTemplateActionPermission object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private MenuTemplateActionPermission ToMenuTemplateActionPermissionService(MenuTemplateActionPermission x)
        {
            return new MenuTemplateActionPermission()
            {
                MenuTemplatePageLinkId = x.MenuTemplatePageLinkId,
                ActionCode = x.ActionCode,
                ActionId = x.ActionId,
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
        /// Return menu template action permission to menu template component permission result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>MenuTemplateActionPermissionResult with list of menu template action permission and template link detail </returns>
        public override Result<MenuTemplateActionPermissionResult> ToEntityResult(MenuTemplateActionPermission entity)
        {
            MenuTemplateActionPermissionResult menuTemplateActionPermissionResult = CreateMenuTemplateActionPermissionResult(entity.MenuTemplatePageLinkId);
            return new Result<MenuTemplateActionPermissionResult>(menuTemplateActionPermissionResult);
        }

        /// <summary>
        /// Return menu template action permission to menu template action permission result
        /// </summary>
        /// <param name="uid">Unique identifier of the menu template page link</param>
        /// <returns>MenuTemplateActionPermissionResult with list of menu template action permission and template page link detail </returns>
        public override async Task<Result<MenuTemplateActionPermissionResult>> GetByUidAsync(Guid uid)
        {
            MenuTemplateActionPermission? menuTemplateActionPermission = await _repository.DbContext.MenuTemplateActionPermission
                .Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.Uid.Equals(uid))
                .FirstOrDefaultAsync();
            if (menuTemplateActionPermission == null)
            {
                throw new ValidationException(Message.PageNotFound);
            }

            MenuTemplateActionPermissionResult menuTemplateActionPermissionResult = CreateMenuTemplateActionPermissionResult(menuTemplateActionPermission.MenuTemplatePageLinkId);
            return new Result<MenuTemplateActionPermissionResult>(menuTemplateActionPermissionResult);
        }

        /// <summary>
        /// Return a MenuTemplateActionPermissionResult object containing menu template detail and menu template action permission data
        /// </summary>
        /// <param name="templateId">Unique identifier of the menu template</param>
        /// <returns>Returns an instance of MenuTemplateActionPermissionResult contain template link detail and template action permission data</returns>
        public MenuTemplateActionPermissionResult CreateMenuTemplateActionPermissionResult(Guid menuTemplatePageLinkId)
        {
            List<MenuTemplateActionPermission>? menuTemplatePageLink = _repository.DbContext.MenuTemplateActionPermission
                .Where(a => !a.IsDeleted && a.TenantId.Equals(_callerService.TenantId) && a.MenuTemplatePageLinkId == menuTemplatePageLinkId)
                .ToList();

            MenuTemplatePageLink? menuTemplate = _repository.DbContext.MenuTemplatePageLink
                .Where(t => !t.IsDeleted && t.TenantId.Equals(_callerService.TenantId) && t.Uid.Equals(menuTemplatePageLink))
                .FirstOrDefault();

            MenuTemplateActionPermissionResult menuTemplatePAgeLinkResult = new MenuTemplateActionPermissionResult(menuTemplate ?? new MenuTemplatePageLink())
            {
                MenuTemplateActionPermission = menuTemplatePageLink.ToList()
            };
            return menuTemplatePAgeLinkResult;
        }
        #endregion
    }
}
