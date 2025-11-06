// <copyright file="IdCardTemplateLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>06-03-2025</date>
// <summary>Implementation of the ID Card Template Link Service</summary>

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

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the ID Card Template Link Service
    /// </summary>
    public class IdCardTemplateLinkService : VmService<IdCardTemplateLink, IdCardTemplateLink, Filter, Result<IdCardTemplateLink>>, IIdCardTemplateLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the IdCardTemplateLinkService
        /// </summary>
        /// <param name="templateRepository"></param>
        /// <param name="callerService"></param>
        public IdCardTemplateLinkService(IRepository<IdCardTemplateLink, TenantContext> templateRepository, ICallerService callerService)
            : base(templateRepository, callerService)
        {
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the ID Card Templates
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the templates matching filter</returns>
        public override async Task<Result<IdCardTemplateLink>> GetListAsync(Filter filter)
        {
            IQueryable<IdCardTemplateLink> query = (await GetAll())
                .Contains<IdCardTemplateLink>(filter, WhereContains)
                .Sort<IdCardTemplateLink>(filter);
            
            return new Result<IdCardTemplateLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<IdCardTemplateLink>(filter));
        }

        /// <summary>
        /// Get all ID Card Templates
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<IdCardTemplateLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.IdCardTemplateLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter ID Card Templates
        /// </summary>
        /// <param name="query">IQueryable<IdCardTemplateLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<IdCardTemplateLink> WhereContains(IQueryable<IdCardTemplateLink> query, string k)
        {
            return query.Where(x => x.TemplateLayout!.Contains(k));
        }
        #endregion
    }
}
