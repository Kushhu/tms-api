// <copyright file="LeaveStatusService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Implementation of leave status operation</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the board interface
    /// </summary>
    public class LeaveStatusService : VmService<LeaveStatus, LeaveStatus, Filter, Result<LeaveStatus>>, ILeaveStatusService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the LeaveStatusService
        /// </summary>
        /// <param name="leaveStatusRepository"></param>
        /// <param name="callerService"></param>
        public LeaveStatusService(IRepository<LeaveStatus, TenantContext> leaveStatusRepository, ICallerService callerService)
            : base(leaveStatusRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the leave status
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the division matching filter</returns>
        public override async Task<Result<LeaveStatus>> GetListAsync(Filter filter)
        {
            IQueryable<LeaveStatus> query = (await GetAll())
                                                .Contains<LeaveStatus>(filter, WhereContains)
                                                .Sort<LeaveStatus>(filter);

            return new Result<LeaveStatus>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<LeaveStatus>(filter));
        }

        /// <summary>
        /// Get Leave Status
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<LeaveStatus>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.LeaveStatus.Where(x => !x.IsDeleted ));
            });
        }

        /// <summary>
        /// Filter Leave Status
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<LeaveStatus> WhereContains(IQueryable<LeaveStatus> query, string k)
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
        public override void ValidateAdd(LeaveStatus model)
        {
            base.ValidateAdd(model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(LeaveStatus entity, LeaveStatus model)
        {
            await base.PreUpdateOperations(entity, model);
        }
        #endregion
    }
}
