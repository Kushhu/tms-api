// <copyright file="SmsConfigTemplateLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>20-02-2024</date>
// <summary>Implementation of Sms Config TemplateLink Service</summary>

using Microsoft.EntityFrameworkCore;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.Data.Constants;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of Sms Config TemplateLink Service
    /// </summary>
    public class SmsConfigTemplateLinkService : VmService<SmsConfigTemplateLink, SmsConfigTemplateLink, Filter, Result<SmsConfigTemplateLink>>, ISmsConfigTemplateLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of SmsConfigTemplateLinkService
        /// </summary>
        /// <param name="smsConfigRepository"></param>
        /// <param name="callerService"></param>
        public SmsConfigTemplateLinkService(IRepository<SmsConfigTemplateLink, TenantContext> smsConfigRepository, ICallerService callerService) : base(smsConfigRepository, callerService)
        {
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get List of the SmsConfigTemplateLinks
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>List of SmsConfigTemplateLinks with filter</returns>
        public override async Task<Result<SmsConfigTemplateLink>> GetListAsync(Filter filter)
        {
            IQueryable<SmsConfigTemplateLink> query = (await GetAll());

            return new Result<SmsConfigTemplateLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<SmsConfigTemplateLink>(filter)
                );
        }

        /// <summary>
        /// Get SmsConfigTemplateLinks records
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<SmsConfigTemplateLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.SmsConfigTemplateLinks.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Search Filter for SmsConfigTemplateLink
        /// </summary>
        /// <param name="query"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public override IQueryable<SmsConfigTemplateLink> WhereContains(IQueryable<SmsConfigTemplateLink> query, string k)
        {
            return query.Where(x => x.Name!.Contains(k));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(SmsConfigTemplateLink model)
        {
            base.ValidateAdd(model);
            ValidateTemplateLinkAsync(model).Wait();
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before update
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(SmsConfigTemplateLink model)
        {
            base.ValidateUpdate(model);
            ValidateTemplateLinkAsync(model, model.Uid).Wait();
        }
        #endregion

        #region 'Private Function'
        private async Task ValidateTemplateLinkAsync(SmsConfigTemplateLink smsConfigTemplateLink, Guid? uid = null)
        {
            SmsConfigTemplateLink? duplicareTemplateName = await _repository.DbContext.SmsConfigTemplateLinks.Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId) &&
                                                                                                            s.TenantSmsConfigId.Equals(smsConfigTemplateLink.TenantSmsConfigId) &&
                                                                                                            s.Name.Equals(smsConfigTemplateLink.Name) && (uid == null || s.Uid != uid)).FirstOrDefaultAsync();
            if(duplicareTemplateName != null)
            {
                throw new ValidationException(Message.DuplicateTemplateName);
            }
        }
        #endregion
    }
}
