// <copyright file="NotificationConfigLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2024</date>
// <summary>Implementation of notification config link interface</summary>

using School.Core.Extention;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Send.Services.Interface;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{

    /// <summary>
    /// Implementation of the notification config link interface
    /// </summary>
    public class NotificationConfigLinkService : VmService<NotificationConfigLink, NotificationConfigLinkVm, Filter, Result<NotificationConfigLink>>, INotificationConfigLinkService
    {
        #region 'Declaration'
        private readonly ISendService _sendService;
        private readonly IUserDeviceTokensService _userDeviceTokensService;
        private readonly INotificationConfigService _notificationConfigService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the NotificationConfigLinkService
        /// </summary>
        /// <param name="notificationConfigLinkRepository"></param>
        /// <param name="callerService"></param>
        public NotificationConfigLinkService(IRepository<NotificationConfigLink, TenantContext> notificationConfigLinkRepository, ICallerService callerService, ISendService sendService, IUserDeviceTokensService userDeviceTokensService, INotificationConfigService notificationConfigService)
            : base(notificationConfigLinkRepository, callerService)
        {
            _sendService = sendService;
            _userDeviceTokensService = userDeviceTokensService;
            _notificationConfigService = notificationConfigService;
        }
        #endregion

        #region 'Get'
        public override async Task<Result<NotificationConfigLink>> GetListAsync(Filter filter)
        {
            IQueryable<NotificationConfigLink> query = (await GetAll())
                                                .Filter<NotificationConfigLink, Filter>(filter, WhereFilter)
                                                .Contains<NotificationConfigLink>(filter, WhereContains)
                                                .Sort<NotificationConfigLink>(filter);

            return new Result<NotificationConfigLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query);
        }

        /// <summary>
        /// Get notification config link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<NotificationConfigLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.NotificationConfigLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter notification config link
        /// </summary>
        /// <param name="query">IQueryable<NotificationConfigLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<NotificationConfigLink> WhereContains(IQueryable<NotificationConfigLink> query, string k)
        {
            return query.Where(x => (
                x.NotificationId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter notification config link
        /// </summary>
        /// <param name="query">IQueryable<NotificationConfigLink></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<NotificationConfigLink> WhereFilter(IQueryable<NotificationConfigLink> query, Filter filter)
        {
            query = query.Where(cs => cs.UserId.Equals(_callerService.UserUid));
            return query;
        }

        #endregion

        #region 'Post'
        /// <summary>
        /// Add bulk data into notification config link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<NotificationConfigLink>> AddAsync(NotificationConfigLinkVm model)
        {
            ValidateAdd(model);
            NotificationConfigLink entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await NotificationConfigLinkServices(model);
            await _repository.SaveAsync();
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add notification config services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task NotificationConfigLinkServices(NotificationConfigLinkVm model)
        {
            if (model.NotificationConfigLink == null || !model.NotificationConfigLink.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await NotificationConfigLinkToBeAdded(model);
            await NotificationConfigLinkToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add notification config services that are added during modify notification config
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task NotificationConfigLinkToBeAdded(NotificationConfigLinkVm model)
        {
            IEnumerable<NotificationConfigLink> newServicesToBeAdded = model.NotificationConfigLink!.Where(x => !x.IsDeleted && Guid.Empty.Equals(x.Uid));

            List<string> userDeviceTokens = (await _userDeviceTokensService.GetAllAsync()).Where(u => !u.IsDeleted && u.TenantId.Equals(_callerService.TenantId) && u.UserId.Equals(_callerService.UserUid)).Select(dv => dv.DeviceToken).ToList()!;
            IQueryable<NotificationConfig> notificationConfigs = (await _notificationConfigService.GetAllAsync()).AsQueryable();

            foreach (var newTopic in model.NotificationConfigLink!)
            {
                try
                {
                    string topic = notificationConfigs.FirstOrDefault(nc => nc.Uid.Equals(newTopic.NotificationId))!.Name!;

                    if (newTopic.IsNotificationAllow)
                    {
                        await _sendService.SubscribeDevicesToTopicAsync(userDeviceTokens, topic);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception occurred: {ex.Message}");
                }
            }

            _repository.DbContext.NotificationConfigLink.AddRange(newServicesToBeAdded!.Select(x => ToNotificationLinktLinkServiceLink(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing notification config link service that are modified during notification config update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task NotificationConfigLinkToBeUpdated(NotificationConfigLinkVm model)
        {
            var existingServicesToBeUpdated = model.NotificationConfigLink!.Where(x => !Guid.Empty.Equals(x.Uid));
            NotificationConfigLink notificationConfigtLink;

            List<string> userDeviceTokens = (await _userDeviceTokensService.GetAllAsync()).Where(u => !u.IsDeleted && u.TenantId.Equals(_callerService.TenantId) && u.UserId.Equals(_callerService.UserUid)).Select(dv => dv.DeviceToken).ToList()!;
            IQueryable<NotificationConfig> notificationConfigs = (await _notificationConfigService.GetAllAsync()).AsQueryable();

            foreach (var item in existingServicesToBeUpdated)
            {
                notificationConfigtLink = (await _repository.DbContext.NotificationConfigLink.FindAsync(item.Uid))!;

                if (notificationConfigtLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(notificationConfigtLink);

                    if (item.IsDeleted)
                    {
                        notificationConfigtLink.IsDeleted = true;
                        notificationConfigtLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        string topic = notificationConfigs.FirstOrDefault(nc => nc.Uid.Equals(item.NotificationId))!.Name!;
                        if (item.IsNotificationAllow)
                        {
                            await _sendService.SubscribeDevicesToTopicAsync(userDeviceTokens, topic);
                        }
                        else
                        {
                            await _sendService.UnsubscribeDevicesFromTopicAsync(userDeviceTokens, topic);
                        }
                        notificationConfigtLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.NotificationConfigLink.Update(updatedEntity);
                    }
                }
            }
        }

        /// <summary>
        /// Get NotificationConfigLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private NotificationConfigLink ToNotificationLinktLinkServiceLink(NotificationConfigLink x)
        {
            return new NotificationConfigLink()
            {
                NotificationId = x.NotificationId,
                UserId = _callerService.UserUid,
                IsNotificationAllow = x.IsNotificationAllow,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return notification config link to notification config result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<NotificationConfigLink> ToEntityResult(NotificationConfigLink entity)
        {
            NotificationConfigLink? notificationConfigLink = _repository.DbContext.NotificationConfigLink
                   .Where(a => !a.IsActive && a.UserId.Equals(_callerService.UserUid) && a.TenantId.Equals(_callerService.TenantId) && a.Uid.Equals(entity.Uid)).FirstOrDefault();

            return new Result<NotificationConfigLink>(notificationConfigLink);
        }

        #endregion
    }
}
