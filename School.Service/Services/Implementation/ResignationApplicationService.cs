// <copyright file="ResignationApplicationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>28-10-2024</date>
// <summary>Implementation of resignation interface</summary>

using Hangfire;
using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Send.Helper;
using School.Send.Services.Interface;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the resignation interface
    /// </summary>
    public class ResignationApplicationService : VmService<ResignationApplication, ResignationApplication, Filter, Result<ResignationResult>>, IResignationApplicationService
    {
        #region Property Init
        private readonly IUserService _userService;
        private readonly IMailConfigsService _mailConfigService;
        private readonly ISendService _sendService;
        private readonly IEmployeeService _employeeService;
        private readonly IBackgroundJobClient _backgroundJobClient;

        #endregion
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ResignationApplicationService
        /// </summary>
        /// <param name="resignationApplicationRepository"></param>
        /// <param name="callerService"></param>
        public ResignationApplicationService(IRepository<ResignationApplication, TenantContext> resignationApplicationRepository, ICallerService callerService,
            IUserService userService, IMailConfigsService mailConfigService, ISendService sendService, IEmployeeService employeeService, IBackgroundJobClient backgroundJobClient)
            : base(resignationApplicationRepository, callerService)
        {
            _userService = userService;
            _mailConfigService = mailConfigService;
            _sendService = sendService;
            _employeeService = employeeService;
            _backgroundJobClient = backgroundJobClient;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the resignation list
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the resignation matching filter</returns>
        public override async Task<Result<ResignationResult>> GetListAsync(Filter filter)
        {
            IQueryable<ResignationApplication> query = (await GetAll())
                                                .Contains<ResignationApplication>(filter, WhereContains)
                                                .Sort<ResignationApplication>(filter);

            
            int totalCount = query.Count();
            query = query.Paging<ResignationApplication>(filter);

            IQueryable<User> users = (await _userService.GetAllAsync()).AsQueryable();

            var result = (from item in query
                          join user in users on item.UserId equals user.Uid into userGroup
                          from u in userGroup.DefaultIfEmpty()
                          select new ResignationResult(item, u));

            return new Result<ResignationResult>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: result);
        }

        /// <summary>
        /// Get resignation 
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ResignationApplication>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ResignationApplication.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter resignation
        /// </summary>
        /// <param name="query">IQueryable<ResignationApplication></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ResignationApplication> WhereContains(IQueryable<ResignationApplication> query, string k)
        {
            return query.Where(x => (
                x.Remarks!.Contains(k)
            ));
        }

        /// <summary>
        /// Get resignation preview data
        /// </summary>
        /// <returns></returns>
        public async Task<Response<ResignationApplication>> GetResignationPreview()
        {
            List<ResignationApplication> resignationApplications = (await GetAllAsync()).Where(r => r.UserId.Equals(_callerService.UserUid)).OrderByDescending(r => r.Date).ToList();
            return new Response<ResignationApplication>(Status.Succeeded, System.Net.HttpStatusCode.OK, resignationApplications.FirstOrDefault()!);
        }

        /// <summary>
        /// Return resignation to them resignation result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override async Task<Result<ResignationResult>> GetByUidAsync(Guid uid)
        {
            ResignationApplication? resignationApplication = await _repository.DbContext.ResignationApplication.Where(c => c.Uid.Equals(uid)).FirstOrDefaultAsync();
            if (resignationApplication == null)
            {
                throw new ValidationException(Message.ResignationNotFound);
            }

            User? user = (await _userService.GetByUidAsync(resignationApplication.UserId ?? Guid.Empty)).Entity;
            ResignationResult resignationResult = new ResignationResult(resignationApplication, user);
            return new Result<ResignationResult>(resignationResult);
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(ResignationApplication model)
        {
            model.UserId = _callerService.UserUid;
            base.ValidateAdd(model);
            Validate(model);
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(ResignationApplication entity, ResignationApplication model)
        {
            Guid tenantId = _callerService.TenantId;
            ResignationConfig resignationConfig = await GetResignationConfig(Resignation.ResignationRequestSubject, Path.Combine(Directory.GetCurrentDirectory(), AppPath.Template, Resignation.ResignationRequestPath));
            BackgroundJob.Enqueue(() => SendResignationMail(entity, false, resignationConfig, tenantId));
           
        }

        /// <summary>
        /// Return resignation result to resignation
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<ResignationResult> ToEntityResult(ResignationApplication entity)
        {
            Guid userId = entity.UserId ?? Guid.Empty;
            User? user = _repository.DbContext.User.Where(u => !u.IsDeleted && u.Uid.Equals(entity.UserId)).FirstOrDefault();
            ResignationResult resignationResult = new(entity, user!);
            return new Result<ResignationResult>(resignationResult);
        }
        #endregion

        #region 'Status Change'
        /// <summary>
        /// This function use to change resignation status
        /// </summary>
        /// <param name="resignation"></param>
        /// <returns></returns>
        public async Task<Response<ResignationApplication>> ChangeStatus(ResignationApplication resignation)
        {
            resignation.ApprovedBy = _callerService.UserUid;
            ResignationApplication? resignationData = (await GetByUidAsync(resignation.Uid)).Entity;

            resignationData!.ApprovalStatus = resignation.ApprovalStatus;
            ResignationApplication? resignationApplication = await UpdateResignation(resignation);

            var approvalStatus = resignation.ApprovalStatus;
            Guid tenantId = _callerService.TenantId;
            _backgroundJobClient.Enqueue(() => ProcessResignationStatusChange(resignationData, approvalStatus, tenantId));

            return new Response<ResignationApplication>(Status.Succeeded, System.Net.HttpStatusCode.OK, resignationApplication);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Validation for reason should not null
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async void Validate(ResignationApplication model)
        {
            List<ResignationApplication> resignations = (await GetAllAsync()).Where(r => r.UserId.Equals(_callerService.UserUid)
                    && (r.ApprovalStatus.Equals(ResignationStatus.Approved) || r.ApprovalStatus.Equals(ResignationStatus.Pending))).ToList();

            if (resignations.Count > 0)
            {
                throw new ValidationException(Message.ResignationAlredyApplied);
            }
            if (string.IsNullOrWhiteSpace(model.Reason))
            {
                throw new ValidationException(Message.ResignationReasonNotNull);
            }
        }

        /// <summary>
        /// Update basic data of resignation application
        /// </summary>
        /// <param name="resignation"></param>
        /// <returns></returns>
        public async Task<ResignationApplication> UpdateResignation(ResignationApplication resignation)
        {
            resignation.UpdatedBy = _callerService.UserUid;
            resignation.UpdatedOn = Utility.GetCurrentDateTime();
            await UpdateAsync(resignation, resignation.Uid);

            return resignation;
        }

        /// <summary>
        /// Run background process and send email
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="status"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public async Task ProcessResignationStatusChange(ResignationApplication entity, ResignationStatus status, Guid tenantId)
        {
            string code = Resignation.ResignationApproveSubject;
            string path = Resignation.ResignationApprovePath;

            if (status.Equals(ResignationStatus.Rejected))
            {
                code = Resignation.ResignationDeclineSubject;
                path = Resignation.ResignationDeclinePath;
            }

            var resignationConfig = await GetResignationConfig(code, Path.Combine(Directory.GetCurrentDirectory(), AppPath.Template, path));
            BackgroundJob.Enqueue(() => SendResignationMail(entity, true, resignationConfig, tenantId));
        }
        /// <summary>
        /// This function use to get config 
        /// </summary>
        /// <param name="subjectCode"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public async Task<ResignationConfig> GetResignationConfig(string subjectCode, string path)
        {
            ResignationConfig resignationConfig = new ResignationConfig()
            {
                Path = path,
                Subject = await GetConfig(subjectCode),
                IsSendEmployee = true,
                UserName = await GetConfig(Resignation.User)
            };
            return resignationConfig;
        }

        /// <summary>
        /// This function use to get code wise config
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<string?> GetConfig(string code)
        {
            var configs = await _mailConfigService.GetAllAsync();
            return configs.FirstOrDefault(m => m.Code == code)?.Value;
        }
        #endregion

        #region 'Email'
        /// <summary>
        /// This function use to send resignation request mail.
        /// </summary>
        /// <param name="isSentToEmployee"></param>
        /// <param name="created"></param>
        /// <param name="resignationConfig"></param>
        /// <param name="tenentId"></param>
        /// <returns></returns>
        public async Task SendResignationMail(ResignationApplication created, bool isSentToEmployee, ResignationConfig resignationConfig, Guid tenentId)
        {
            User? user = (await _userService.GetAllAsync()).Where(u => u.TenantId.Equals(tenentId) && u.InfoCode!.Equals(RoleCode.Admin)).FirstOrDefault();
            List<string> toEmail = new[] { user == null ? string.Empty : user!.Email }.ToList();

            User? userData = (await _userService.GetByUidAsync(created.UserId ?? Guid.Empty)).Entity;
            Employee employee = (await _employeeService.GetAllAsync()).ToList().Where(e => e.Uid.Equals(userData?.InfoId) && !e.IsDeleted).FirstOrDefault()!;
            if (isSentToEmployee)
            {
                toEmail = new List<string> { employee == null ? string.Empty : employee.WorkEmail ?? string.Empty };
            }
            List<string> ccEmail = [];

            Smtp smtp = await _mailConfigService.GetSmtp();
            MailConfig config = new MailConfig()
            {
                HostName = smtp.HostName ?? string.Empty,
                Password = smtp.Password ?? string.Empty,
                User = smtp.User ?? string.Empty,
                Port = smtp.Port ?? string.Empty
            };

            _ = await _sendService.SendMail(ResignationMailMessage(user!, resignationConfig, created, toEmail), config);
        }

        /// <summary>
        /// This function use to genrate mail message.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="resignantionConfig"></param>
        /// <param name="create"></param>
        /// <param name="toEmail"></param>
        /// <returns></returns>
        public MailMessage ResignationMailMessage(User? user, ResignationConfig resignantionConfig, ResignationApplication create, List<string>? toEmail = null)
        {
            string body = string.Empty;

            using (StreamReader reader = new StreamReader(resignantionConfig.Path!))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("##NAME", user!.Name);
            body = body.Replace("##REASON", create.Reason);
            body = body.Replace("##APPLIED", create.Date.AddHours(6).ToString("dd MMMM, yyyy"));
            body = body.Replace("##LDW", create.LastWorkingDate.AddHours(6).ToString("dd MMMM, yyyy"));
            body = body.Replace("##TYPE", "");
            if (create.RejectReason != null && create.ApprovalStatus.Equals(ResignationStatus.Rejected))
            {
                body = body.Replace("##REASON", create.RejectReason);
            }

            MailMessage mailMessage = (new MailMessage
            {
                From = new MailAddress(resignantionConfig.UserName!),
                Subject = resignantionConfig.Subject,
                Body = body,
            });
            if (toEmail != null)
            {
                foreach (var email in toEmail)
                {
                    mailMessage.To.Add(new MailAddress(email));
                }
            }
            return mailMessage;
        }
        #endregion
    }
}
