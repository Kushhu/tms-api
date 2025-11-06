// <copyright file="AnnouncementService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>17-09-2024</date>
// <summary>Implementation of announcement interface</summary>

using Hangfire;
using Microsoft.EntityFrameworkCore;
using School.Core.Helper;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Notification.Helper;
using School.Repository;
using School.Send.Services.Interface;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the announcement interface
    /// </summary>
    public class AnnouncementService : VmService<Announcement, Announcement, Filter, Result<Announcement>>, IAnnouncementService
    {

        #region 'Service Initialization'
        /// <summary>
        /// Directory service Instance
        /// </summary>
        private readonly DirectoryService _directoryService = new DirectoryService();
        private readonly ISendService _sendService;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly IUserService _userService;
        private readonly IUserDeviceTokensService _userDeviceTokensService;
        private readonly IClassStudentLinkService _classStudentLinkService;
        private readonly IClassSubjectService _classSubjectService;
        private readonly IClassSubjectTeacherLinkService _classSubjectTeacherLinkService;
        private readonly IEducationYearService _educationYearService;
        private readonly INotificationConfigLinkService _notificationConfigLinkService;
        private readonly IBackgroundJobClient _backgroundJobClient;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the AnnouncementService
        /// </summary>
        /// <param name="announcementRepository"></param>
        /// <param name="callerService"></param>
        public AnnouncementService(IRepository<Announcement, TenantContext> announcementRepository, ICallerService callerService, 
            ISendService sendService, INotificationConfigService notificationConfigService, 
            IUserService userService, IUserDeviceTokensService userDeviceTokensService, 
            IClassStudentLinkService classStudentLinkService, IClassSubjectService classSubjectService, 
            IClassSubjectTeacherLinkService classSubjectTeacherLinkService, IEducationYearService educationYearService,
            INotificationConfigLinkService notificationConfigLinkService, IBackgroundJobClient backgroundJobClient)
            : base(announcementRepository, callerService)
        {
            _sendService = sendService;
            _notificationConfigService = notificationConfigService;
            _userService = userService;
            _userDeviceTokensService = userDeviceTokensService;
            _classStudentLinkService = classStudentLinkService;
            _classSubjectService = classSubjectService;
            _classSubjectTeacherLinkService = classSubjectTeacherLinkService;
            _educationYearService = educationYearService;
            _notificationConfigLinkService = notificationConfigLinkService;
            _backgroundJobClient = backgroundJobClient;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the announcement
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the division matching filter</returns>
        public override async Task<Result<Announcement>> GetListAsync(Filter filter)
        {
            IQueryable<Announcement> query = (await GetAll())
                                                .Contains<Announcement>(filter, WhereContains)
                                                .Sort<Announcement>(filter);

            return new Result<Announcement>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Announcement>(filter));
        }

        /// <summary>
        /// Get Announcement
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Announcement>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Announcement.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Announcement
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Announcement> WhereContains(IQueryable<Announcement> query, string k)
        {
            return query.Where(x => (
                x.Title!.Contains(k) ||
                x.Description!.Contains(k)
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(Announcement model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateAnnouncementAsync(model.Title!, null);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreAddOperations(Announcement entity, Announcement model)
        {
            await base.PreAddOperations(entity, model);
            //  await Task.FromResult(entity.ProfileUrl = string.Empty);
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(Announcement entity, Announcement model)
        {
            await UploadAnnouncementImage(entity, model);
            await Task.CompletedTask;
            _backgroundJobClient.Enqueue(() => SendPushNotification(entity, _callerService.TenantId));
        }
        #endregion

        #region 'Update'

        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(Announcement model)
        {
            base.ValidateUpdate(model);

            if (model.Image != null && !FileHelper.IsImage(model.Image))
            {
                throw new ValidationException(Message.InvalidFileTypeError);
            }
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Announcement entity, Announcement model)
        {

            entity.UpdatedBy = _callerService.UserUid;
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicateAnnouncementAsync(model.Title!, entity.Uid);
            SetImageUrl(entity, model);
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(Announcement entity, Announcement model)
        {
            await UploadAnnouncementImage(entity, model);
            await Task.CompletedTask;
            _backgroundJobClient.Enqueue(() => SendPushNotification(entity, _callerService.TenantId));
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate title
        /// </summary>
        /// <param name="title"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private void CheckForDuplicateAnnouncementAsync(string title, Guid? uid)
        {
            Announcement? announcement = _repository.DbContext.Announcement.Where(f => !f.IsDeleted && f.Title!.Equals(title) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (announcement != null)
            {
                throw new ValidationException(Message.DuplicateAnnouncement);
            }
        }

        /// <summary>
        /// Upload announcement picture
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDataException"></exception>
        private async Task UploadAnnouncementImage(Announcement entity, Announcement model)
        {
            if (model.Image == null)
            {
                await Task.CompletedTask;
                return;
            }

            entity.ImageUrl = await _directoryService.UploadFile(model.Image, entity.Uid, Files.AnnouncementImage, Files.AnnouncementPrefix);

            if (string.IsNullOrEmpty(entity.ImageUrl))
            {
                throw new InvalidDataException(Message.LogoUploadFailed);
            }

            await UpdateAsync(entity);
        }

        /// <summary>
        /// Set image old url if image is not edit or not upload by user
        /// </summary>
        /// <param name="entity"></param>
        ///  <param name="model"></param>
        /// <returns></returns>
        private void SetImageUrl(Announcement entity, Announcement model)
        {
            if (model.Image == null)
            {
                model.ImageUrl = entity.ImageUrl;
            }
        }

        /// <summary>
        /// Send push notification based on recipient type
        /// </summary>
        /// <param name="announcement"></param>
        /// <returns></returns>
        public async Task SendPushNotification(Announcement announcement, Guid tenantId)
        {
            NotificationConfig notificationConfig = (await _notificationConfigService.GetAllAsync()).Where(n => !n.IsDeleted && n.TenantId.Equals(tenantId) && n.Code.Equals("ANC")).FirstOrDefault()!;

            if (notificationConfig == null)
            {
                await Task.CompletedTask;
                return;
            }

            if (announcement.RecipientType.Equals(AnnouncementRecipient.School))
            {
                await SendNotificationToSchool(announcement, notificationConfig, tenantId);
            }

            if (announcement.RecipientType.Equals(AnnouncementRecipient.Teacher))
            {
                await SendNotificationToTeachers(announcement, notificationConfig, tenantId);
            }

            if (announcement.RecipientType.Equals(AnnouncementRecipient.Class))
            {
                await SendNotificationToClass(announcement, notificationConfig, tenantId);
            }
        }

        /// <summary>
        /// Send notification based on topic to everyone in school
        /// </summary>
        /// <param name="announcement"></param>
        /// <param name="notificationConfig"></param>
        /// <returns></returns>
        private async Task SendNotificationToSchool(Announcement announcement, NotificationConfig notificationConfig, Guid tenantId)
        {
            PushNotificationMessage pushNotificationMessage = new()
            {
                Title = announcement.Title,
                Body = announcement.Description
            };

            await _sendService.SendNotificationToTopicAsync(pushNotificationMessage, notificationConfig.Name);
        }

        /// <summary>
        /// Send notification to only teachers
        /// </summary>
        /// <param name="announcement"></param>
        /// <param name="notificationConfig"></param>
        /// <returns></returns>
        private async Task SendNotificationToTeachers(Announcement announcement, NotificationConfig notificationConfig, Guid tenantId)
        {
            List<Guid> usersGuids = (await _userService.GetAllAsync()).Where(u => !u.IsDeleted && u.TenantId.Equals(tenantId) && u.Role.Equals(nameof(Roles.Teacher))).Select(u => u.Uid).ToList();

            if (!notificationConfig.IsDefault)
            {
                usersGuids = (await _notificationConfigLinkService.GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(tenantId) && c.IsNotificationAllow && usersGuids.Contains(c.UserId)).Select(c => c.UserId).ToList();
            }

            List<string> deviceTokens = (await _userDeviceTokensService.GetAllAsync()).Where(ud => !ud.IsDeleted && ud.TenantId.Equals(tenantId) && usersGuids.Contains(ud.UserId)).Select(ud => ud.DeviceToken!).ToList();

            PushNotificationMessage pushNotificationMessage = new()
            {
                DeviceToken = deviceTokens,
                Title = announcement.Title,
                Body = announcement.Description
            };

            await _sendService.SendPushNotificationAsync(pushNotificationMessage);
        }

        /// <summary>
        /// Send notification to everyone who are associated with that selected class
        /// </summary>
        /// <param name="announcement"></param>
        /// <param name="notificationConfig"></param>
        /// <returns></returns>
        private async Task SendNotificationToClass(Announcement announcement, NotificationConfig notificationConfig, Guid tenantId)
        {
            EducationYear educationYear = (await _educationYearService.GetAllAsync()).Where(ed => !ed.IsDeleted && ed.TenantId.Equals(tenantId) && ed.IsDefault).FirstOrDefault()!;
            ClassSubject? classSubject = (await _classSubjectService.GetAllAsync()).Where(cs => !cs.IsDeleted && cs.TenantId.Equals(tenantId) && cs.EducationYearId.Equals(educationYear.Uid) && cs.ClassId.Equals(announcement.ClassId)).FirstOrDefault();
            
            if(classSubject == null)
            {
                await Task.CompletedTask;
                return;
            }

            List<Guid> classTeachersId = (await _classSubjectTeacherLinkService.GetAllAsync()).Where(ct => !ct.IsDeleted && ct.TeacherId.Equals(tenantId) && ct.ClassSubjectId.Equals(classSubject.Uid)).Select(ct => ct.TeacherId).ToList();
            List<Guid> classStudentsId = (await _classStudentLinkService.GetAllAsync()).Where(cs => !cs.IsDeleted && cs.TenantId.Equals(tenantId) && cs.EducationYearId.Equals(educationYear.Uid) && cs.ClassId.Equals(announcement.ClassId)).Select(cs => cs.StudentId).ToList();

            List<Guid> usersGuids = (await _userService.GetAllAsync()).Where(u => !u.IsDeleted && u.TenantId.Equals(tenantId) && classTeachersId.Contains(u.InfoId) || classStudentsId.Contains(u.InfoId)).Select(u => u.Uid).ToList();

            if (!notificationConfig.IsDefault)
            {
                usersGuids = (await _notificationConfigLinkService.GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(tenantId) && c.IsNotificationAllow && usersGuids.Contains(c.UserId)).Select(c => c.UserId).ToList();
            }

            List<string> deviceTokens = (await _userDeviceTokensService.GetAllAsync()).Where(ud => !ud.IsDeleted && ud.TenantId.Equals(tenantId) && usersGuids.Contains(ud.UserId)).Select(ud => ud.DeviceToken!).ToList();

            PushNotificationMessage pushNotificationMessage = new()
            {
                DeviceToken = deviceTokens,
                Title = announcement.Title,
                Body = announcement.Description
            };

            await _sendService.SendPushNotificationAsync(pushNotificationMessage);
        }
        #endregion
    }
}
