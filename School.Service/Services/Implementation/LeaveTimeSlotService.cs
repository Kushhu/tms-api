// <copyright file="LeaveTimeSlotService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Implementation of leave time slot operation</summary>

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
    /// Implementation of the leave time slot interface
    /// </summary>
    public class LeaveTimeSlotService : VmService<LeaveTimeSlot, LeaveTimeSlot, Filter, Result<LeaveTimeSlot>>, ILeaveTimeSlotService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the LeaveTimeSlotService
        /// </summary>
        /// <param name="leaveTimeSlotRepository"></param>
        /// <param name="callerService"></param>
        public LeaveTimeSlotService(IRepository<LeaveTimeSlot, TenantContext> leaveTimeSlotRepository, ICallerService callerService)
            : base(leaveTimeSlotRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the leave time slot
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the leave time slot matching filter</returns>
        public override async Task<Result<LeaveTimeSlot>> GetListAsync(Filter filter)
        {
            IQueryable<LeaveTimeSlot> query = (await GetAll())
                                                .Contains<LeaveTimeSlot>(filter, WhereContains)
                                                .Sort<LeaveTimeSlot>(filter);

            return new Result<LeaveTimeSlot>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<LeaveTimeSlot>(filter));
        }

        /// <summary>
        /// Get leave time slot
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<LeaveTimeSlot>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.LeaveTimeSlot.Where(x => !x.IsDeleted ));
            });
        }

        /// <summary>
        /// Filter leave time slot
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<LeaveTimeSlot> WhereContains(IQueryable<LeaveTimeSlot> query, string k)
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
        public override void ValidateAdd(LeaveTimeSlot model)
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
        public override async Task PreUpdateOperations(LeaveTimeSlot entity, LeaveTimeSlot model)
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
            LeaveTimeSlot? leaveTimeSlot = await _repository.DbContext.LeaveTimeSlot.FirstOrDefaultAsync(x => !x.IsDeleted && x.Name == name && x.TenantId.Equals(_callerService.TenantId));
            if (leaveTimeSlot != null)
            {
                throw new ValidationException(Message.DuplicateLeaveDuration);
            }
        }

        #endregion
    }
}
