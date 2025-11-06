// <copyright file="PolicyService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-09-2024</date>
// <summary>Implementation of policy interface</summary>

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
    /// Implementation of the policy interface
    /// </summary>
    public class PolicyService : VmService<Policies, Policies, Filter, Result<Policies>>, IPolicyService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the PolicyService
        /// </summary>
        /// <param name="policyRepository"></param>
        /// <param name="callerService"></param>
        public PolicyService(IRepository<Policies, TenantContext> policyRepository, ICallerService callerService)
            : base(policyRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the policy
        /// </summary>
        /// <param name="filter">Object of the filter policy</param>
        /// <returns>List of the policy matching filter</returns>
        public override async Task<Result<Policies>> GetListAsync(Filter filter)
        {
            IQueryable<Policies> query = (await GetAll())
                                                .Contains<Policies>(filter, WhereContains)
                                                .Sort<Policies>(filter);

            return new Result<Policies>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Policies>(filter));
        }

        /// <summary>
        /// Get Policy
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Policies>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Policies.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Policy
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Policies> WhereContains(IQueryable<Policies> query, string k)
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
        public override void ValidateAdd(Policies model)
        {
            base.ValidateAdd(model);
            CheckForDuplicatePolicy(model.Name!, null);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Policies entity, Policies model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicatePolicy(model.Name!, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private void CheckForDuplicatePolicy(string name, Guid? uid)
        {
            Policies? policy = _repository.DbContext.Policies.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (policy != null)
            {
                throw new ValidationException(Message.DuplicatePolicy);
            }
        }

        #endregion
    }
}
