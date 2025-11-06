// <copyright file="NotificationConfigService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2024</date>
// <summary>Implementation of notification config interface</summary>

using School.Core.Extention;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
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
    /// Implementation of the notification config interface
    /// </summary>
    public class NotificationConfigService : VmService<NotificationConfig, NotificationConfigVm, Filter, Result<NotificationConfigResult>>, INotificationConfigService
    {
        #region 'Initialization'
        private readonly INotificationConfigRolelinkService _notificationConfigRolelinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the NotificationConfigService
        /// </summary>
        /// <param name="notificationConfigRepository"></param>
        /// <param name="callerService"></param>
        public NotificationConfigService(IRepository<NotificationConfig, TenantContext> notificationConfigRepository, ICallerService callerService, INotificationConfigRolelinkService notificationConfigRolelinkService)
            : base(notificationConfigRepository, callerService)
        {
            _notificationConfigRolelinkService = notificationConfigRolelinkService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the notification config
        /// </summary>
        /// <param name="filter">Object of the filter notification config</param>
        /// <returns>List of the notification config matching filter</returns>
        public override async Task<Result<NotificationConfigResult>> GetListAsync(Filter filter)
        {
            IQueryable<NotificationConfig> query = (await GetAll())
                                                .Contains<NotificationConfig>(filter, WhereContains)
                                                .Sort<NotificationConfig>(filter);

            
            IQueryable<NotificationConfigRoleLink> notificationConfigRoleLinks = (await _notificationConfigRolelinkService.GetAllAsync()).AsQueryable().Where(nc => !nc.IsDeleted && nc.TenantId.Equals(_callerService.TenantId));

            if(!_callerService.Role.Equals(nameof(Roles.Admin)))
            {
                List<Guid> notificationIds = notificationConfigRoleLinks.Where(nc => !nc.IsDeleted && nc.Role!.Equals(_callerService.Role)).Select(nc => nc.NotificationConfigId).ToList();
                query = query.Where(q => notificationIds.Contains(q.Uid));
            }
            int totalCount = query.Count();
            query = query.Paging<NotificationConfig>(filter);

            return new Result<NotificationConfigResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,  
                pageNum: filter.Page,
                results: from item in query
                         join nfc in notificationConfigRoleLinks on item.Uid equals nfc.NotificationConfigId into configGroup
                         select new NotificationConfigResult(item) 
                         { 
                             LinkedRoles = configGroup.ToList()
                         });
        }

        /// <summary>
        /// Get notification config list
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<NotificationConfig>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.NotificationConfig.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Return Notification Config result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override Task<Result<NotificationConfigResult>> GetByUidAsync(Guid uid)
        {
            NotificationConfig? notificationConfig = _repository.DbContext.NotificationConfig.FirstOrDefault(nc => !nc.IsDeleted && nc.TenantId.Equals(_callerService.TenantId) && nc.Uid.Equals(uid));
            if(notificationConfig == null)
            {
                throw new ValidationException(Message.NotFound);
            }

            return Task.FromResult(ToEntityResult(notificationConfig));
        }

        /// <summary>
        /// Filter notification config
        /// </summary>
        /// <param name="query">IQueryable<NotificationConfig></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<NotificationConfig> WhereContains(IQueryable<NotificationConfig> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }

        /// <summary>
        /// Get notification config by code
        /// </summary>
        /// <param name="code">IQueryable<NotificationConfig></param>
        /// <returns></returns>
        public async Task<NotificationConfig> GetConfigByCode(string code)
        {
            NotificationConfig? config = (await GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.Code.Equals(code)).FirstOrDefault();
            return config;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(NotificationConfigVm model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateNotificationTopic(model.Name!, null);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override Task PostAddOperations(NotificationConfig entity, NotificationConfigVm model)
        {
            return UpsertNotificationLinkedRoleServices(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(NotificationConfig entity, NotificationConfigVm model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicateNotificationTopic(model.Name!, entity.Uid);
        }

        /// <summary>
        /// Post Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override Task PostUpdateOperations(NotificationConfig entity, NotificationConfigVm model)
        {
            return UpsertNotificationLinkedRoleServices(entity, model);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private void CheckForDuplicateNotificationTopic(string name, Guid? uid)
        {
            NotificationConfig? topic = _repository.DbContext.NotificationConfig.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (topic != null)
            {
                throw new ValidationException(Message.DuplicateNotificationTopic);
            }
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Add notification config role services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UpsertNotificationLinkedRoleServices(NotificationConfig entity, NotificationConfigVm model)
        {
            if (model.LinkedRoles == null || !model.LinkedRoles.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await NotificationConfigRolesServiceToBeAdded(entity, model);
            await NotificationConfigRolesServiceToBeUpdated(entity, model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add existing notification config role that are added during modify of notification config
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task NotificationConfigRolesServiceToBeAdded(NotificationConfig entity, NotificationConfigVm model)
        {
            var newServicesToBeAdded = model.LinkedRoles!.Where(x => !x.IsDeleted && Guid.Empty.Equals(x.Uid));
            
            _repository.DbContext.NotificationConfigRoleLink.AddRange(newServicesToBeAdded!.Select(x => ToNotificationConfigRoleLinkServiceLink(entity, x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing notification config role that are modified during notification config update
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task NotificationConfigRolesServiceToBeUpdated(NotificationConfig entity, NotificationConfigVm model)
        {
            var existingServicesToBeUpdated = model.LinkedRoles!.Where(x => !Guid.Empty.Equals(x.Uid));
            NotificationConfigRoleLink notificationConfigRole;

            foreach (var item in existingServicesToBeUpdated)
            {
                notificationConfigRole = (await _repository.DbContext.NotificationConfigRoleLink.FindAsync(item.Uid))!;
                if (notificationConfigRole != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(notificationConfigRole);

                    if (item.IsDeleted)
                    {
                        notificationConfigRole.IsDeleted = true;
                        notificationConfigRole.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        notificationConfigRole.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.NotificationConfigRoleLink.Update(updatedEntity);
                    }

                }
            }
        }

        /// <summary>
        /// Get NotificationConfigRoleLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private NotificationConfigRoleLink ToNotificationConfigRoleLinkServiceLink(NotificationConfig entity, NotificationConfigRoleLink x)
        {
            return new NotificationConfigRoleLink()
            {
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true,
                NotificationConfigId = entity.Uid,
                Role = x.Role,
            };
        }

        /// <summary>
        /// Return notification config lnked roles to NotifiationConfigResult
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<NotificationConfigResult> ToEntityResult(NotificationConfig entity)
        {
            IQueryable<NotificationConfigRoleLink> notificationConfigRoleLinks = _repository.DbContext.NotificationConfigRoleLink.AsQueryable().Where(nc => nc.NotificationConfigId.Equals(entity.Uid) && !nc.IsDeleted && nc.TenantId.Equals(_callerService.TenantId));

            NotificationConfigResult result = new(entity!)
            {
                LinkedRoles = notificationConfigRoleLinks.ToList()
            };
            return new Result<NotificationConfigResult>(result);
        }
        #endregion
    }
}
