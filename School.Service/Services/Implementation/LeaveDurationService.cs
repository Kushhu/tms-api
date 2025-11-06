// <copyright file="LeaveDurationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Implementation of leave duration operation</summary>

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

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the duration interface
    /// </summary>
    public class LeaveDurationService : VmService<LeaveDuration, LeaveDuration, Filter, Result<LeaveDuration>>, ILeaveDurationService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the LeaveDurationService
        /// </summary>
        /// <param name="leaveDurationRepository"></param>
        /// <param name="callerService"></param>
        public LeaveDurationService(IRepository<LeaveDuration, TenantContext> leaveDurationRepository, ICallerService callerService)
            : base(leaveDurationRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the leave duration
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the leave duration matching filter</returns>
        public override async Task<Result<LeaveDuration>> GetListAsync(Filter filter)
        {
            IQueryable<LeaveDuration> query = (await GetAll())
                                                .Contains<LeaveDuration>(filter, WhereContains)
                                                .Sort<LeaveDuration>(filter);

            return new Result<LeaveDuration>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<LeaveDuration>(filter));
        }

        /// <summary>
        /// Get Leave Duration
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<LeaveDuration>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.LeaveDuration.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter Leave Duration
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<LeaveDuration> WhereContains(IQueryable<LeaveDuration> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(LeaveDuration model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateAsync(model.Name!).Wait();
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(LeaveDuration entity, LeaveDuration model)
        {
            await base.PreUpdateOperations(entity, model);
            await CheckForDuplicateAsync(model.Name!);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private async Task CheckForDuplicateAsync(string name)
        {
            LeaveDuration? leaveDuration = await _repository.DbContext.LeaveDuration.FirstOrDefaultAsync(x => !x.IsDeleted && x.Name == name && x.TenantId.Equals(_callerService.TenantId));
            if (leaveDuration != null)
            {
                throw new ValidationException(Message.DuplicateLeaveDuration);
            }
        }

        #endregion
    }
}
