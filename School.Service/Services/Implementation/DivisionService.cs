// <copyright file="DivisionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>22-07-2024</date>
// <summary>Implementation of division interface</summary>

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
    /// Implementation of the division interface
    /// </summary>
    public class DivisionService : VmService<Division, Division, Filter, Result<Division>>, IDivisionService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the DivisionService
        /// </summary>
        /// <param name="divisionRepository"></param>
        /// <param name="callerService"></param>
        public DivisionService(IRepository<Division, TenantContext> divisionRepository, ICallerService callerService)
            : base(divisionRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the division
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the division matching filter</returns>
        public override async Task<Result<Division>> GetListAsync(Filter filter)
        {
            IQueryable<Division> query = (await GetAll())
                                                .Contains<Division>(filter, WhereContains)
                                                .Sort<Division>(filter);

            return new Result<Division>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Division>(filter));
        }

        /// <summary>
        /// Get Division
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Division>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Division.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Division
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Division> WhereContains(IQueryable<Division> query, string k)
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
        public override void ValidateAdd(Division model)
        {
            base.ValidateAdd(model);
            CheckDivisionName(model.Name);
            CheckForDuplicateDivision(model.Name!, null);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Division entity, Division model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckDivisionName(model.Name);
            CheckForDuplicateDivision(model.Name!, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private void CheckForDuplicateDivision(string name, Guid? uid)
        {
            Division? division = _repository.DbContext.Division.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (division != null)
            {
                throw new ValidationException(Message.DuplicateDivision);
            }
        }

        /// <summary>
        /// Validation for null value
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckDivisionName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ValidationException(Message.DivisionNameNotNull);
            }
        }
        #endregion
    }
}
