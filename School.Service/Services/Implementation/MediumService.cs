// <copyright file="MediumService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>18-06-2024</date>
// <summary>Implementation of medium operation</summary>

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
    /// Implementation of the Medium Service
    /// </summary>
    public class MediumService : VmService<Medium, Medium, Filter, Result<Medium>>, IMediumService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the MediumService
        /// </summary>
        /// <param name="mediumRepository"></param>
        /// <param name="callerService"></param>
        public MediumService(IRepository<Medium, TenantContext> mediumRepository, ICallerService callerService)
            : base(mediumRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the medium
        /// </summary>
        /// <param name="filter">Object of the filter medium</param>
        /// <returns>List of the medium matching filter</returns>
        public override async Task<Result<Medium>> GetListAsync(Filter filter)
        {
            IQueryable<Medium> query = (await GetAll())
                                                .Contains<Medium>(filter, WhereContains)
                                                .Sort<Medium>(filter);

            return new Result<Medium>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Medium>(filter));
        }

        /// <summary>
        /// Get medium
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Medium>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Medium.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter medium
        /// </summary>
        /// <param name="query">IQueryable<Medium></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Medium> WhereContains(IQueryable<Medium> query, string k)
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
        public override void ValidateAdd(Medium model)
        {
            base.ValidateAdd(model);
            CheckForDuplicate(model.Name!, null);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre update option trigger
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override void ValidateUpdate(Medium model)
        {
            base.ValidateUpdate(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Medium entity, Medium model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicate(model.Name!, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckForDuplicate(string name, Guid? uid)
        {
            Medium? medium = _repository.DbContext.Medium.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (medium != null)
            {
                throw new ValidationException(Message.DuplicateMedium);
            }
        }
        #endregion
    }
}
