// <copyright file="TenantSmsConfigService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>20-02-2024</date>
// <summary>Implementation of Tenanat Wise SMS Config Service</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;
using School.Data.Constants;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;
using School.Data.Helpers;
using School.Core.Extention;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Theme Service
    /// </summary>
    public class TenantSmsConfigService : VmService<TenantSmsConfig, TenantSmsConfigLinkVm, Filter, Result<TenantSmsConfigLinkResult>>, ITenantSmsConfigService
    {
        #region 'Declaration'
        private readonly ISmsConfigTemplateLinkService _smsConfigTemplateLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of TenantSmsConfigService
        /// </summary>
        /// <param name="tenantSmsConfigRepository"></param>
        /// <param name="callerService"></param>
        /// <param name="smsConfigTemplateLinkService"></param>
        public TenantSmsConfigService(IRepository<TenantSmsConfig, TenantContext> tenantSmsConfigRepository, ICallerService callerService,
            ISmsConfigTemplateLinkService smsConfigTemplateLinkService
            ) : base(tenantSmsConfigRepository, callerService)
        {
            _smsConfigTemplateLinkService = smsConfigTemplateLinkService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the TenantSmsConfig
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public override async Task<Result<TenantSmsConfigLinkResult>> GetListAsync(Filter filter)
        {
            IQueryable<TenantSmsConfig> query = (await GetAll());

            IQueryable<SmsConfigTemplateLink> smsConfigTemplateLinks = (await _smsConfigTemplateLinkService.GetAllAsync()).AsQueryable();

            return new Result<TenantSmsConfigLinkResult>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: from item in query
                         join cq in smsConfigTemplateLinks on item.Uid equals cq.TenantSmsConfigId into configGroup
                         select new TenantSmsConfigLinkResult(item)
                         {
                             SmsConfigTemplates = configGroup.ToList()
                         });
        }

        /// <summary>
        /// Get All TenantSmsConfigs Records
        /// </summary>
        /// <returns>Returns All TenantSmsConfigs Records</returns>
        public override async Task<IQueryable<TenantSmsConfig>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.TenantSmsConfigs.Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Search Filter for TenantSmsConfig
        /// </summary>
        /// <param name="query"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public override IQueryable<TenantSmsConfig> WhereContains(IQueryable<TenantSmsConfig> query, string k)
        {
            return query.Where(x => x.AuthKey!.Contains(k));
        }

        /// <summary>
        /// Return TenantSmsConfigLinkResult by Uid
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public override Task<Result<TenantSmsConfigLinkResult>> GetByUidAsync(Guid uid)
        {
            TenantSmsConfig? tenantSmsConfig = _repository.DbContext.TenantSmsConfigs.Where(s => !s.IsDeleted && s.TenantId.Equals(uid)).FirstOrDefault();

            if(tenantSmsConfig == null)
            {
                throw new ValidationException(Message.NotFound);
            }

            return Task.FromResult(ToEntityResult(tenantSmsConfig));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Pre Add Operation
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreAddOperations(TenantSmsConfig entity, TenantSmsConfigLinkVm model)
        {
            entity.TenantId = model.SchoolId;
            await Task.CompletedTask;
        }

        /// <summary>
        /// Post Add Operation
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override Task PostAddOperations(TenantSmsConfig entity, TenantSmsConfigLinkVm model)
        {
            return UpsertTenantSmsConfigServices(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Update Operation
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(TenantSmsConfig entity, TenantSmsConfigLinkVm model)
        {
            entity.TenantId = model.SchoolId;
            await Task.CompletedTask;
        }

        /// <summary>
        /// Post Update Operation
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override Task PostUpdateOperations(TenantSmsConfig entity, TenantSmsConfigLinkVm model)
        {
            return UpsertTenantSmsConfigServices(entity, model);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add TenantSmsConfig
        /// </summary>
        /// <param name="tenantSmsConfig"></param>
        /// <param name="tenantSmsConfigLinkVm"></param>
        /// <returns></returns>
        private async Task UpsertTenantSmsConfigServices(TenantSmsConfig tenantSmsConfig, TenantSmsConfigLinkVm tenantSmsConfigLinkVm)
        {
            if(tenantSmsConfigLinkVm.SmsConfigTemplates == null || !tenantSmsConfigLinkVm.SmsConfigTemplates.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await TenantSmsConfigToBeAdded(tenantSmsConfig, tenantSmsConfigLinkVm);
            await TenantSmsConfigToBeUpdated(tenantSmsConfigLinkVm);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add Sms Config Templates that are added during modify of Tenant Sms Config
        /// </summary>
        /// <param name="tenantSmsConfig"></param>
        /// <param name="tenantSmsConfigLinkVm"></param>
        /// <returns></returns>
        private async Task TenantSmsConfigToBeAdded(TenantSmsConfig tenantSmsConfig, TenantSmsConfigLinkVm tenantSmsConfigLinkVm)
        {
            IEnumerable<SmsConfigTemplateLink> smsConfigTemplateLinks = tenantSmsConfigLinkVm.SmsConfigTemplates!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.SmsConfigTemplateLinks.AddRange(smsConfigTemplateLinks!.Select(x => ToSmsConfigTemplateLink(tenantSmsConfig, x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update Sms Config Templates that are added during modify of Tenant Sms Config
        /// </summary>
        /// <param name="tenantSmsConfigLinkVm"></param>
        /// <returns></returns>
        private async Task TenantSmsConfigToBeUpdated(TenantSmsConfigLinkVm tenantSmsConfigLinkVm)
        {
            var existingServicesToBeUpdated = tenantSmsConfigLinkVm.SmsConfigTemplates!.Where(x => !Guid.Empty.Equals(x.Uid));
            SmsConfigTemplateLink smsConfigTemplateLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                smsConfigTemplateLink = (await _repository.DbContext.SmsConfigTemplateLinks.FindAsync(item.Uid))!;
                if (smsConfigTemplateLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(smsConfigTemplateLink); 

                    if (item.IsDeleted)
                    {
                        smsConfigTemplateLink.IsDeleted = true;
                        smsConfigTemplateLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        smsConfigTemplateLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.SmsConfigTemplateLinks.Update(updatedEntity);
                    }
                }
            }
        }

        /// <summary>
        /// Get SmsConfigTemplateLink Object
        /// </summary>
        /// <param name="tenantSmsConfig"></param>
        /// <param name="smsConfigTemplateLink"></param>
        /// <returns></returns>
        private SmsConfigTemplateLink ToSmsConfigTemplateLink(TenantSmsConfig tenantSmsConfig, SmsConfigTemplateLink smsConfigTemplateLink)
        {
            return new SmsConfigTemplateLink()
            {
                IsActive = true,
                TenantSmsConfigId = tenantSmsConfig.Uid,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId
            };
        }

        /// <summary>
        /// Return TenantSms ConfigLink Result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<TenantSmsConfigLinkResult> ToEntityResult(TenantSmsConfig entity)
        {
            IQueryable<SmsConfigTemplateLink> smsConfigTemplateLinks = _repository.DbContext.SmsConfigTemplateLinks.AsQueryable().Where(sm => !sm.IsDeleted &&
                                                                                                                                         sm.TenantId.Equals(_callerService.TenantId) &&
                                                                                                                                         sm.TenantSmsConfigId.Equals(entity.Uid));

            TenantSmsConfigLinkResult tenantSmsConfigLinkResult = new(entity!) 
            { 
                SmsConfigTemplates = smsConfigTemplateLinks.ToList()
            };

            return new Result<TenantSmsConfigLinkResult>(tenantSmsConfigLinkResult);
        }
        #endregion
    }
}
