// <copyright file="IdCardTemplateService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>11-03-2025</date>
// <summary>Implementation of the ID Card Template Service</summary>

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School.Core.Helper;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the ID Card Template Service
    /// </summary>
    public class IdCardTemplateService : VmService<IdCardTemplate, IdCardTemplate, Filter, Result<IdCardTemplate>>, IIdCardTemplateService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the IdCardTemplateService
        /// </summary>
        /// <param name="templateRepository"></param>
        /// <param name="callerService"></param>
        public IdCardTemplateService(IRepository<IdCardTemplate, TenantContext> templateRepository, ICallerService callerService)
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
        public override async Task<Result<IdCardTemplate>> GetListAsync(Filter filter)
        {
            IQueryable<IdCardTemplate> query = (await GetAll())
                .Contains<IdCardTemplate>(filter, WhereContains)
                .Sort<IdCardTemplate>(filter);
            
            return new Result<IdCardTemplate>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<IdCardTemplate>(filter));
        }

        /// <summary>
        /// Get all ID Card Templates
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<IdCardTemplate>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.IdCardTemplate.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter ID Card Templates
        /// </summary>
        /// <param name="query">IQueryable<IdCardTemplate></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<IdCardTemplate> WhereContains(IQueryable<IdCardTemplate> query, string k)
        {
            return query;
        }

        public async Task<Response> GetFileContent([FromBody] TemplateFilter filter)
        {
             string filePath = Path.Combine(FileHelper.GetWwwRoorPath(), $"template\\{filter.Name}"); 
          
                if (!System.IO.File.Exists(filePath))
                    return new Response(Status.Failed, System.Net.HttpStatusCode.NotFound, "filed Is Not Found");

                string fileContent = await System.IO.File.ReadAllTextAsync(filePath);
                return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK,"bhiaia" ,fileContent);
        
        }
        #endregion
    }
}
