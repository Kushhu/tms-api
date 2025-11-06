// <copyright file="LeaveTypeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Implementation of leave type operation</summary>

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
    /// Implementation of the board interface
    /// </summary>
    public class LeaveTypeService : VmService<LeaveType, LeaveType, Filter, Result<LeaveType>>, ILeaveTypeService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the LeaveTypeService
        /// </summary>
        /// <param name="leaveTypeRepository"></param>
        /// <param name="callerService"></param>
        public LeaveTypeService(IRepository<LeaveType, TenantContext> leaveTypeRepository, ICallerService callerService)
            : base(leaveTypeRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the leave type
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the division matching filter</returns>
        public override async Task<Result<LeaveType>> GetListAsync(Filter filter)
        {
            IQueryable<LeaveType> query = (await GetAll())
                                                .Contains<LeaveType>(filter, WhereContains)
                                                .Sort<LeaveType>(filter);

            return new Result<LeaveType>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<LeaveType>(filter));
        }

        /// <summary>
        /// Get Leave Type
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<LeaveType>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.LeaveType.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Leave Type
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<LeaveType> WhereContains(IQueryable<LeaveType> query, string k)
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
        public override void ValidateAdd(LeaveType model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateAsync(model.Name!, null).Wait();
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(LeaveType entity, LeaveType model)
        {
            await base.PreUpdateOperations(entity, model);
            await CheckForDuplicateAsync(model.Name!, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private async Task CheckForDuplicateAsync(string name, Guid? uid)
        {
            LeaveType? leaveType = await _repository.DbContext.LeaveType.FirstOrDefaultAsync(x => !x.IsDeleted && x.Name == name && x.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || x.Uid != uid.Value));
            if (leaveType != null)
            {
                throw new ValidationException(Message.DuplicateLeaveType);
            }
        }

        #endregion
    }
}
