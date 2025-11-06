// <copyright file="FeeComponentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of fee component</summary>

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
    /// Implementation of the fee component Service
    /// </summary>
    public class FeeComponentService : VmService<FeeComponent, FeeComponent, Filter, Result<FeeComponent>>, IFeeComponentService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the FeeComponent
        /// </summary>
        /// <param name="feeComponentRepository"></param>
        /// <param name="callerService"></param>
        public FeeComponentService(IRepository<FeeComponent, TenantContext> feeComponentRepository, ICallerService callerService)
            : base(feeComponentRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the fee component
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the fee component matching filter</returns>
        public override async Task<Result<FeeComponent>> GetListAsync(Filter filter)
        {
            IQueryable<FeeComponent> query = (await GetAll())
                                                .Contains<FeeComponent>(filter, WhereContains)
                                                .Sort<FeeComponent>(filter);

            return new Result<FeeComponent>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<FeeComponent>(filter));
        }

        /// <summary>
        /// Get Fee Component
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<FeeComponent>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.FeeComponent.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Fee Component
        /// </summary>
        /// <param name="query">IQueryable<FeeComponent></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<FeeComponent> WhereContains(IQueryable<FeeComponent> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k) ||
                x.DefaultAmount.ToString()!.Contains(k)
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(FeeComponent model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateAsync(model.Name!, null);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override void ValidateUpdate(FeeComponent model)
        {
            base.ValidateUpdate(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(FeeComponent entity, FeeComponent model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicateAsync(model.Name!, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckForDuplicateAsync(string name, Guid? uid)
        {
            FeeComponent? feeComponent = _repository.DbContext.FeeComponent.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (feeComponent != null)
            {
                throw new ValidationException(Message.DuplicateFeeComponent);
            }
        }
        #endregion
    }
}
