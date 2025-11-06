// <copyright file="SchoolSettings.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>05-04-2025</date>
// <summary>Implementation of SchoolSettings operation</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using Newtonsoft.Json;
using School.Data.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using School.Data.Constants;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the SchoolSettings Service
    /// </summary>
    public class SchoolSettingsService : VmService<SchoolSettings, SchoolSettingsVm, Filter, Result<SchoolSettings>>, ISchoolSettingsService
    {
        #region Constructor
        /// <summary>
        /// Constructor of the SchoolSettingsService
        /// </summary>
        /// <param name="schoolSettingsRepository">Repository for SchoolSettings</param>
        /// <param name="callerService">Service to get caller details</param>
        public SchoolSettingsService(IRepository<SchoolSettings, TenantContext> schoolSettingsRepository, ICallerService callerService)
            : base(schoolSettingsRepository, callerService)
        {
        }
        #endregion

        #region Get Methods
        /// <summary>
        /// Get list of the SchoolSettings
        /// </summary>
        /// <param name="filter">Object of the filter SchoolSettings</param>
        /// <returns>List of the SchoolSettings matching filter</returns>
        public override async Task<Result<SchoolSettings>> GetListAsync(Filter filter)
        {
            IQueryable<SchoolSettings> query = (await GetAll())
                .Contains<SchoolSettings>(filter, WhereContains)
                .Sort<SchoolSettings>(filter);

            return new Result<SchoolSettings>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<SchoolSettings>(filter));
        }

        /// <summary>
        /// Get all SchoolSettings
        /// </summary>
        /// <returns>IQueryable of SchoolSettings</returns>
        public override async Task<IQueryable<SchoolSettings>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.SchoolSettings.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter SchoolSettings based on keyword
        /// </summary>
        /// <param name="query">IQueryable of SchoolSettings</param>
        /// <param name="keyword">Search keyword</param>
        /// <returns>Filtered IQueryable of SchoolSettings</returns>
        public override IQueryable<SchoolSettings> WhereContains(IQueryable<SchoolSettings> query, string keyword)
        {
            return query;
        }
        #endregion

        #region Handle Methods
        /// <summary>
        /// Handle SchoolSettings: Create if not exists, update otherwise
        /// </summary>
        /// <param name="vm">ViewModel containing settings</param>
        /// <returns>Updated or newly created SchoolSettings entity</returns>
        public async Task<SchoolSettings> HandleSchoolSettingsAsync(SchoolSettingsVm vm)
        {
            var settings = await _repository.DbContext.SchoolSettings
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId));

            string jsonData = JsonConvert.SerializeObject(vm);

            if (settings == null)
            {
                settings = new SchoolSettings
                {
                    Data = jsonData,
                    TenantId = _callerService.TenantId,
                };
                return await _repository.AddAsync(settings);
            }

            settings.Data = jsonData;
            return await _repository.UpdateAsync(settings);
        }

        /// <summary>
        /// Get all SchoolSettings as JSON filtered by TenantId
        /// </summary>
        /// <returns>List of SchoolSettings in JSON format</returns>
        public async Task<Result<SchoolSettingsVm>> GetAllSchoolSettingsAsync()
        {
            var settings = _repository.DbContext.SchoolSettings
                .Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)).FirstOrDefault();
            SchoolSettingsVm vm = JsonConvert.DeserializeObject<SchoolSettingsVm>(settings?.Data ?? "") ?? throw new ValidationException(Message.NotFound);
            return new Result<SchoolSettingsVm>(vm);
        }
        #endregion
    }
}