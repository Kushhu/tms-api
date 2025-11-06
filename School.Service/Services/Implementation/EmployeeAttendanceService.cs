// <copyright file="EmployeeAttendanceService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-09-2024</date>
// <summary>Implementation of employee attendance interface</summary>

using School.Core.Helper;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the employee attendance interface
    /// </summary>
    public class EmployeeAttendanceService : VmService<EmployeeAttendance, EmployeeAttendance, Filter, Result<EmployeeAttendance>>, IEmployeeAttendanceService
    {
        private readonly IUserService _userService;
        #region 'Constructor'
        /// <summary>
        /// Constructor of the employeeAttendanceService
        /// </summary>
        /// <param name="castRepository"></param>
        /// <param name="callerService"></param>
        public EmployeeAttendanceService(IRepository<EmployeeAttendance, TenantContext> castRepository, ICallerService callerService, IUserService userService)
            : base(castRepository, callerService)
        {
            _userService = userService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the employee attendance
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the employee attendance matching filter</returns>
        public override async Task<Result<EmployeeAttendance>> GetListAsync(Filter filter)
        {
            IQueryable<EmployeeAttendance> query = (await GetAll())
                                                .Contains<EmployeeAttendance>(filter, WhereContains)
                                                .Sort<EmployeeAttendance>(filter);

            return new Result<EmployeeAttendance>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<EmployeeAttendance>(filter));
        }

        /// <summary>
        /// Get Employee Attendance
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<EmployeeAttendance>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.EmployeeAttendance.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Cast
        /// </summary>
        /// <param name="query">IQueryable<Cast></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<EmployeeAttendance> WhereContains(IQueryable<EmployeeAttendance> query, string k)
        {
            return query.Where(x => (
                x.EmployeeId.ToString()!.Contains(k)
            ));
        }

        /// <summary>
        ///  This fuction use to get attendance records of specific users for today.
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<EmployeeAttendance>>> DailyAttendance()
        {
            Guid employeeId = await GetEmployeeId();
            DateTime startDate = DateHelper.GetDayStartTime();
            DateTime endDate = DateHelper.GetDayEndTime();

            List<EmployeeAttendance> leaveApplications = (await GetAll())
                                                      .Where(l => !l.IsDeleted
                                                              && l.EmployeeId.Equals(employeeId)
                                                              && l.TimeStamp >= startDate
                                                              && l.TimeStamp <= endDate)
                                                      .OrderByDescending(l => l.CreatedOn)
                                                      .ToList();

            return new Response<List<EmployeeAttendance>>(Status.Succeeded, System.Net.HttpStatusCode.OK, leaveApplications);
        }

        /// <summary>
        ///  This fuction use to get attendance records of specific users for month.
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<EmployeeAttendance>>> MonthlyAttendance()
        {
            Guid employeeId = await GetEmployeeId();
            DateTime startDate = DateHelper.GetMonthFirstDay();
            DateTime endDate = DateHelper.GetMonthLastDay();

            List<EmployeeAttendance> leaveApplications = (await GetAll())
                                                              .Where(l => !l.IsDeleted && l.EmployeeId.Equals(employeeId) && l.TimeStamp >= startDate && l.TimeStamp <= endDate).ToList();

            return new Response<List<EmployeeAttendance>>(Status.Succeeded, System.Net.HttpStatusCode.OK, leaveApplications);
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(EmployeeAttendance model)
        {
            base.ValidateAdd(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreAddOperations(EmployeeAttendance entity, EmployeeAttendance model)
        {
            await base.PreAddOperations(entity, model);
            entity.EmployeeId = await GetEmployeeId();

        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(EmployeeAttendance entity, EmployeeAttendance model)
        {
            await base.PreUpdateOperations(entity, model);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// This function is use to get employee id using user id
        /// </summary>
        /// <returns></returns>
        public async Task<Guid> GetEmployeeId()
        {
            User? user = (await _userService.GetByUidAsync(_callerService.UserUid)).Entity;
            if (!user!.InfoCode!.Equals(RoleCode.Employee))
            {
                throw new ValidationException(Message.SomethingWentWrong);
            }
            return user.InfoId;
        }

        /// <summary>
        /// This function is use to get employee attendance using employeeid
        /// </summary>
        /// <returns> attendancelist</returns>
        public async Task<List<EmployeeAttendance>> GetAttendanceByEmployeeId(Guid employeeId)
        {
            var attendancesList = (await GetAllAsync())
                .Where(s => s.TenantId.Equals(_callerService.TenantId) && s.EmployeeId == employeeId)
                .GroupBy(a => a.TimeStamp.Date)
                .Select(g => g.First())
                .ToList();

            return attendancesList;
        }
        #endregion
    }
}
