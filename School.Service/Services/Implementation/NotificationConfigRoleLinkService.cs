// <copyright file="NotificationConfigRoleLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>yash</author>
// <date>06-02-2024</date>
// <summary>Implementation of notification config role link interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the notification config role link interface
    /// </summary>
    public class NotificationConfigRoleLinkService : VmService<NotificationConfigRoleLink, NotificationConfigRoleLink, Filter, Result<NotificationConfigRoleLink>> , INotificationConfigRolelinkService
    {
        #region 'Contructor'
        /// <summary>
        /// Constructor of the NotificationConfigRoleLinkService
        /// </summary>
        /// <param name="notificationConfigRoleLinkRepository"></param>
        /// <param name="callerService"></param>
        public NotificationConfigRoleLinkService(IRepository<NotificationConfigRoleLink, TenantContext> notificationConfigRoleLinkRepository, ICallerService callerService) : base(notificationConfigRoleLinkRepository, callerService)
        {
        }
        #endregion

        #region 'Get'
        public override async Task<Result<NotificationConfigRoleLink>> GetListAsync(Filter filter)
        {
            IQueryable<NotificationConfigRoleLink> query = await GetAll();

            return new Result<NotificationConfigRoleLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query);
        }

        /// <summary>
        /// Get notification config role link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<NotificationConfigRoleLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.NotificationConfigRoleLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter notification config role link
        /// </summary>
        /// <param name="query">IQueryable<NotificationConfigRoleLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<NotificationConfigRoleLink> WhereContains(IQueryable<NotificationConfigRoleLink> query, string k)
        {
            return query.Where(x => (
                x.Role!.ToString().Contains(k)
            ));
        }
        #endregion
    }
}
