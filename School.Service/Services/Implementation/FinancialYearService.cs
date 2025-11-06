// <copyright file="FinancialYearService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>08-10-2024</date>
// <summary>Financial year service implementation </summary>

using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the FinancialYear Service
    /// </summary>
    public class FinancialYearService : VmService<FinancialYear, FinancialYear, Filter, Result<FinancialYear>>, IFinancialYearService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the Financial Year Service
        /// </summary>
        /// <param name="financialYearRepository"></param>
        /// <param name="callerService"></param>
        public FinancialYearService(IRepository<FinancialYear, TenantContext> financialYearRepository, ICallerService callerService)
            : base(financialYearRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the Financial Years
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the financialYears matching filter</returns>
        public override async Task<Result<FinancialYear>> GetListAsync(Filter filter)
        {
            IQueryable<FinancialYear> query = (await GetAll())
                                                                .Contains<FinancialYear>(filter, WhereContains)
                                                                .Sort<FinancialYear>(filter);
            return new Result<FinancialYear>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<FinancialYear>(filter));
        }

        /// <summary>
        /// Get Financial Year
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<FinancialYear>> GetAll()
        {
            return await Task.Run(() =>
             {
                 return Task.FromResult(_repository.DbContext.FinancialYear.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
             });
        }

        /// <summary>
        /// Filter FinancialYear Year
        /// </summary>
        /// <param name="query">IQueryable<FinancialYear></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<FinancialYear> WhereContains(IQueryable<FinancialYear> query, string k)
        {
            return query.Where(x => (x.Name!.Contains(k)));
        }
        #endregion

        #region 'Post'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(FinancialYear model)
        {
            base.ValidateAdd(model);

            DateTime startDate = model.StartDate;
            DateTime endDate = model.EndDate;

            // Ensure EndDate is greater than StartDate Or not both should same
            if (endDate <= startDate)
            {
                throw new ValidationException(Message.EndDateNotSmaller);
            }
            CheckForDuplicateAsync(model.Name!, null);
        }
        #endregion

        #region 'Put'
        /// <summary>
        /// Validate entity before update
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(FinancialYear model)
        {
            base.ValidateUpdate(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(FinancialYear entity, FinancialYear model)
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
            FinancialYear? financialYear = _repository.DbContext.FinancialYear.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (financialYear != null)
            {
                throw new ValidationException(Message.DuplicateFinancialYear);
            }
        }
        #endregion
    }
}
