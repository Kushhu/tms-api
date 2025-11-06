// <copyright file="ShiftService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of shift interface</summary>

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
    /// Implementation of the shift interface
    /// </summary>
    public class ShiftService : VmService<Shift, Shift, Filter, Result<Shift>>, IShiftService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ShiftService
        /// </summary>
        /// <param name="shiftRepository"></param>
        /// <param name="callerService"></param>
        public ShiftService(IRepository<Shift, TenantContext> shiftRepository, ICallerService callerService)
            : base(shiftRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the shift
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the shift matching filter</returns>
        public override async Task<Result<Shift>> GetListAsync(Filter filter)
        {
            IQueryable<Shift> query = (await GetAll())
                                                .Contains<Shift>(filter, WhereContains)
                                                .Sort<Shift>(filter);

            return new Result<Shift>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Shift>(filter));
        }

        /// <summary>
        /// Get Shift
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Shift>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Shift.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Shift
        /// </summary>
        /// <param name="query">IQueryable<Student></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Shift> WhereContains(IQueryable<Shift> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k) ||
                x.StartTime!.Contains(k) ||
                x.EndTime!.Contains(k) 
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(Shift model)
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
        public override void ValidateUpdate(Shift model)
        {
            base.ValidateUpdate(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Shift entity, Shift model)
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
            Shift? shift = _repository.DbContext.Shift.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (shift != null)
            {
                throw new ValidationException(Message.DuplicateShift);
            }
        }
        #endregion
    }
}
