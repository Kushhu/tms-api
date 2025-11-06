// <copyright file="SalryComponentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>24-09-2024</date>
// <summary>Implementation of salary-component interface</summary>


using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Salary Component Service
    /// </summary>
    public class SalaryComponentService : VmService<SalaryComponents, SalaryComponents, Filter, Result<SalaryComponents>>, ISalaryComponentService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the SalaryComponentService
        /// </summary>
        /// <param name="salaryComponentRepository"></param>
        /// <param name="callerService"></param>
        public SalaryComponentService(IRepository<SalaryComponents, TenantContext> salaryComponentRepository, ICallerService callerService)
            : base(salaryComponentRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the salary components
        /// </summary>
        /// <param name="filter">Object of the filter salary components</param>
        /// <returns>List of the salary components matching filter</returns>
        public override async Task<Result<SalaryComponents>> GetListAsync(Filter filter)
        {
            IQueryable<SalaryComponents> query = (await GetAll())
                                                .Contains<SalaryComponents>(filter, WhereContains)
                                                .Sort<SalaryComponents>(filter);

            return new Result<SalaryComponents>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<SalaryComponents>(filter));
        }

        /// <summary>
        /// Get salary components
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<SalaryComponents>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.SalaryComponents.Where(x => !x.IsDeleted && (x.TenantId.Equals(_callerService.TenantId) || x.Code.Equals("GROSS"))));
            });
        }

        /// <summary>
        /// Filter salary components
        /// </summary>
        /// <param name="query">IQueryable<SalaryComponent></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<SalaryComponents> WhereContains(IQueryable<SalaryComponents> query, string k)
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
        public override void ValidateAdd(SalaryComponents model)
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
        public override void ValidateUpdate(SalaryComponents model)
        {
            base.ValidateUpdate(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(SalaryComponents entity, SalaryComponents model)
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
            SalaryComponents? components = _repository.DbContext.SalaryComponents.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (components != null)
            {
                throw new ValidationException(Message.DuplicateSalaryComponents);
            }
        }
        #endregion
    }
}
