// <copyright file="RoleMenuComponentPermissionLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>14-10-2024</date>
// <summary>Implementation of role menu item component permissions interface</summary>

using School.Core.Extention;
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

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the role menu item component interface
    /// </summary>
    public class RoleMenuComponentPermissionLinkService : VmService<RoleMenuComponentPermissionLink, RoleMenuComponentPermissionLinkVm, Filter, Result<RoleMenuComponentPermissionLink>>, IRoleMenuComponentPermissionLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the RoleMenuComponentPermissionLinkService
        /// </summary>
        /// <param name="assessmentResultLinkRepository"></param>
        /// <param name="callerService"></param>
        public RoleMenuComponentPermissionLinkService(IRepository<RoleMenuComponentPermissionLink, TenantContext> roleMenuPermissionLinkRepository,
            ICallerService callerService
            )
            : base(roleMenuPermissionLinkRepository, callerService)
        {
    
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the role menu component result
        /// </summary>
        /// <param name="filter">Object of the filter component result</param>
        /// <returns>List of the component result matching filter</returns>
        public override async Task<Result<RoleMenuComponentPermissionLink>> GetListAsync(Filter filter)
        {
            IQueryable<RoleMenuComponentPermissionLink> query = (await GetAll())
                                                .Contains<RoleMenuComponentPermissionLink>(filter, WhereContains)
                                                .Sort<RoleMenuComponentPermissionLink>(filter);

            return new Result<RoleMenuComponentPermissionLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<RoleMenuComponentPermissionLink>(filter));
        }

        /// <summary>
        /// Get RoleMenuComponentPermissionLink
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<RoleMenuComponentPermissionLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.RoleMenuComponentPermissionLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter RoleMenuComponentPermissionLink
        /// </summary>
        /// <param name="query">IQueryable<RoleMenuComponentPermissionLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<RoleMenuComponentPermissionLink> WhereContains(IQueryable<RoleMenuComponentPermissionLink> query, string k)
        {
            return query.Where(x => (
                x.RoleId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter role menu component permission result
        /// </summary>
        /// <param name="query">IQueryable<RoleMenuComponentPermissionLink></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<RoleMenuComponentPermissionLink> WhereFilter(IQueryable<RoleMenuComponentPermissionLink> query, Filter filter)
        {
            return query;
        }
        #endregion

        #region 'Post'
        /// <summary>
        /// Add bulk data into role menu component result link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<RoleMenuComponentPermissionLink>> AddAsync(RoleMenuComponentPermissionLinkVm model)
        {
            ValidateAdd(model);
            RoleMenuComponentPermissionLink entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await RoleMenuComponentPermissionsServices(model);
            await _repository.SaveAsync();
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add role menu component permission result services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task RoleMenuComponentPermissionsServices(RoleMenuComponentPermissionLinkVm model)
        {
            if (model.RoleMenuComponentPermissionLink == null || !model.RoleMenuComponentPermissionLink.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await RoleMenuComponentPermissionsLinkToBeAdded(model);
            await RoleMenuComponentPermissionsLinkToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add new role menu component permissions
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task RoleMenuComponentPermissionsLinkToBeAdded(RoleMenuComponentPermissionLinkVm model)
        {
            var newServicesToBeAdded = model.RoleMenuComponentPermissionLink!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.RoleMenuComponentPermissionLink.AddRange(newServicesToBeAdded!.Select(x => ToRoleMenuComponentPermissionsLinkServiceLink(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing role menu component permissions
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task RoleMenuComponentPermissionsLinkToBeUpdated(RoleMenuComponentPermissionLinkVm model)
        {
            var existingServicesToBeUpdated = model.RoleMenuComponentPermissionLink!.Where(x => !Guid.Empty.Equals(x.Uid));
            RoleMenuComponentPermissionLink roleMenuComponentPermissionLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                roleMenuComponentPermissionLink = (await _repository.DbContext.RoleMenuComponentPermissionLink.FindAsync(item.Uid))!;
                if (roleMenuComponentPermissionLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(roleMenuComponentPermissionLink);

                    if (item.IsDeleted)
                    {
                        roleMenuComponentPermissionLink.IsDeleted = true;
                        roleMenuComponentPermissionLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        roleMenuComponentPermissionLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.RoleMenuComponentPermissionLink.Update(updatedEntity);
                    }
                }
            }
        }

        /// <summary>
        /// Get RoleMenuComponentPermissionLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private RoleMenuComponentPermissionLink ToRoleMenuComponentPermissionsLinkServiceLink(RoleMenuComponentPermissionLink x)
        {
            return new RoleMenuComponentPermissionLink()
            {
                MenuComponentId = x.MenuComponentId,
                RoleId = x.RoleId,
                IsAdd = x.IsAdd,
                IsDelete = x.IsDelete,
                IsView = x.IsView,
                IsEdit = x.IsEdit,
                IsFull = x.IsFull,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        #endregion
    }
}
