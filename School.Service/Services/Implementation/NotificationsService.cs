// <copyright file="NotificationsService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2024</date>
// <summary>Implementation of notification interface</summary>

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
    /// Implementation of the notification interface
    /// </summary>
    public class NotificationsService : VmService<Notifications, Notifications, Filter, Result<Notifications>>, INotificationsService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the NotificationsService
        /// </summary>
        /// <param name="notificationsRepository"></param>
        /// <param name="callerService"></param>
        public NotificationsService(IRepository<Notifications, TenantContext> notificationsRepository, ICallerService callerService)
            : base(notificationsRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the notification
        /// </summary>
        /// <param name="filter">Object of the filter notification</param>
        /// <returns>List of the notification matching filter</returns>
        public override async Task<Result<Notifications>> GetListAsync(Filter filter)
        {
            IQueryable<Notifications> query = (await GetAll())
                                                .Contains<Notifications>(filter, WhereContains)
                                                .Sort<Notifications>(filter);

            return new Result<Notifications>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Notifications>(filter));
        }

        /// <summary>
        /// Get notification list
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Notifications>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Notifications.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter notification list
        /// </summary>
        /// <param name="query">IQueryable<Notifications></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Notifications> WhereContains(IQueryable<Notifications> query, string k)
        {
            return query.Where(x => (
                x.Title!.Contains(k)
            ));
        }
        #endregion
    }
}
