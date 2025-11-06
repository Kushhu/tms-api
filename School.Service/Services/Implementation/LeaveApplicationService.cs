// <copyright file="LeaveApplicationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Implementation of leave application slot operation</summary>

using Hangfire;
using Microsoft.EntityFrameworkCore;
using School.Core.Extention;
using School.Core.Extentions;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Send.Helper;
using School.Send.Services.Interface;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mail;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the leave application slot interface
    /// </summary>
    public class LeaveApplicationService : VmService<LeaveApplication, LeaveApplicationVm, Filter, Result<LeaveApplicationResult>>, ILeaveApplicationService
    {
        #region Property Init
        private readonly ILeaveDurationService _leaveDurationService;
        private readonly ILeaveStatusService _leaveStatusService;
        private readonly IEmployeeService _employeeService;
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly IUserService _userService;
        private readonly IMailConfigsService _mailConfigService;
        private readonly ISendService _sendService;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IGenderService _genderService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the LeaveApplicationService
        /// </summary>
        /// <param name="leaveApplicationRepository"></param>
        /// <param name="callerService"></param>
        public LeaveApplicationService(IRepository<LeaveApplication, TenantContext> leaveApplicationRepository,
            ICallerService callerService,
            ILeaveDurationService leaveDurationService,
            ILeaveStatusService leaveStatusService,
            IEmployeeService employeeService, ILeaveTypeService leaveTypeService,
            IUserService userService,
            IMailConfigsService mailConfigsService,
            ISendService sendService,
            IBackgroundJobClient backgroundJobClient,
            IGenderService genderService
            )
            : base(leaveApplicationRepository, callerService)
        {
            _leaveDurationService = leaveDurationService;
            _leaveStatusService = leaveStatusService;
            _employeeService = employeeService;
            _leaveTypeService = leaveTypeService;
            _userService = userService;
            _mailConfigService = mailConfigsService;
            _sendService = sendService;
            _backgroundJobClient = backgroundJobClient;
            _genderService = genderService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the leave application
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the leave application matching filter</returns>
        public override async Task<Result<LeaveApplicationResult>> GetListAsync(Filter filter)
        {
            IQueryable<LeaveApplication> query = (await GetAll())
                                                .Filter<LeaveApplication, Filter>(filter, WhereFilter)
                                                .Contains<LeaveApplication>(filter, WhereContains)
                                                .Sort<LeaveApplication>(filter);

            User? user = (await _userService.GetByUidAsync(_callerService.UserUid)).Entity;
            if (user!.InfoCode!.Equals(RoleCode.Employee))
            {
                query = query.Where(l => l.UserId.Equals(user.Uid));
            }

            int totalCount = query.Count();
            query = query.Paging<LeaveApplication>(filter);

            IQueryable<LeaveType> leaveTypes = (await _leaveTypeService.GetAllAsync()).AsQueryable();
            IQueryable<LeaveStatus> leaveStatus = (await _leaveStatusService.GetAllAsync()).AsQueryable();

            IQueryable<LeaveApplicationLink> queryLeaveApplicationLink = _repository.DbContext.LeaveApplicationLink.Where(lal => !lal.IsDeleted);
            var result = (from item in query
                          join leaveApplicationLink in queryLeaveApplicationLink on item.Uid equals leaveApplicationLink.LeaveApplicationId into leaveApplicationLinkGroup
                          join leavType in leaveTypes on item.LeaveTypeId equals leavType.Uid into leaveTypeGroup
                          from leaveType in leaveTypeGroup.DefaultIfEmpty()
                          join status in leaveStatus on item.StatusId equals status.Uid into leaveStatusGroup
                          from status in leaveStatusGroup.DefaultIfEmpty()
                          select new LeaveApplicationResult(item, leaveType, status)
                          {
                              LeaveApplicationLink = leaveApplicationLinkGroup.ToList()
                          });

            return new Result<LeaveApplicationResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: result);
        }

        /// <summary>
        /// Get leave application
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<LeaveApplication>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.LeaveApplication.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter leave application
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<LeaveApplication> WhereContains(IQueryable<LeaveApplication> query, string k)
        {
            var matchingLeaveTypeIds = (_leaveTypeService.GetAllAsync()).Result.Where(d => d.Name!.Contains(k, StringComparison.OrdinalIgnoreCase)).Select(d => d.Uid);
            var matchingLeaveStatusIds = (_leaveStatusService.GetAllAsync().Result).Where(d => d.Name!.Contains(k, StringComparison.OrdinalIgnoreCase)).Select(d => d.Uid);

            return query.Where(x => (
                x.Reason!.Contains(k) ||
                x.Days.ToString()!.Contains(k) ||
                matchingLeaveTypeIds.Contains(x.LeaveTypeId) ||
                matchingLeaveStatusIds.Contains(x.StatusId)
            ));
        }

        /// <summary>
        /// Return Class to class result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override async Task<Result<LeaveApplicationResult>> GetByUidAsync(Guid uid)
        {
            LeaveApplication? leaveApplication = await _repository.DbContext.LeaveApplication.Where(l => !l.IsDeleted && l.Uid.Equals(uid)).FirstOrDefaultAsync();
            if (leaveApplication == null)
            {
                throw new ValidationException(Message.NoClassDataFound);
            }
            Result<LeaveType>? leaveTypeResult = await _leaveTypeService.GetByUidAsync(leaveApplication.LeaveTypeId);
            LeaveType? leaveType = leaveTypeResult.Entity;

            if (leaveType == null)
            {
                throw new ValidationException(Message.LeaveApplicationNotFound);
            }
            IQueryable<LeaveApplicationLink> queryLeaveApplicationLink = _repository.DbContext.LeaveApplicationLink.Where(lal => !lal.IsDeleted && lal.LeaveApplicationId.Equals(uid));
            LeaveApplicationResult leaveApplicationResult = new LeaveApplicationResult(leaveApplication, leaveType, null)
            {
                LeaveApplicationLink = queryLeaveApplicationLink.ToList()
            };
            return new Result<LeaveApplicationResult>(leaveApplicationResult);
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(LeaveApplicationVm model)
        {
            base.ValidateAdd(model);
            ValidateLeave(model, null).Wait();
        }

        /// <summary>
        /// Validate leave
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        public async Task ValidateLeave(LeaveApplicationVm model, Guid? uid)
        {
            model.AppliedOn = Utility.GetCurrentDateTime();
            model.StatusId = await GetLeaveStatusId(Leave.Pending);
            model.UserId = _callerService.UserUid;
            int oldLeaveDays = 0;

            if (uid.HasValue)
            {
                Guid leaveApplicationId = uid ?? Guid.Empty;
                LeaveApplication? leaveApplication = (await GetByUidAsync(leaveApplicationId)).Entity;
                oldLeaveDays = leaveApplication == null ? 0 : leaveApplication.Days;
            }

            Result<LeaveType>? leaveTypeResult = await _leaveTypeService.GetByUidAsync(model.LeaveTypeId);
            LeaveType? leaveType = leaveTypeResult.Entity;

            if (leaveType == null)
            {
                throw new ValidationException(Message.NoLeaveTypeAvl);
            }

            if (oldLeaveDays != model.Days ? await IsLeaveLimitExist(model) : false)
            {
                throw new ValidationException(Message.LimmitExceeded);
            }

            if (uid == null)
            {
                await CheckLeaveExist(model, null);
            }
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(LeaveApplication entity, LeaveApplicationVm model)
        {
            await UpsertLeaveApplicationServices(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre update option trigger
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override void ValidateUpdate(LeaveApplicationVm model)
        {
            base.ValidateUpdate(model);
            ValidateLeave(model, model.Uid).Wait();
        }

        /// <summary>
        /// Post Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(LeaveApplication entity, LeaveApplicationVm model)
        {
            await UpsertLeaveApplicationServices(entity, model);
        }

        /// <summary>
        /// Pre Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(LeaveApplication entity, LeaveApplicationVm model)
        {
            await Task.CompletedTask; ;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Add assessment services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpsertLeaveApplicationServices(LeaveApplication entity, LeaveApplicationVm model)
        {
            if (model.LeaveApplicationLink == null || !model.LeaveApplicationLink.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await LeaveApplicationLinkServiceToBeAdded(entity, model);
            await LeaveApplicationServiceToBeUpdated(entity, model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add leave application services that are added during modify leave application
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task LeaveApplicationLinkServiceToBeAdded(LeaveApplication entity, LeaveApplicationVm model)
        {
            var newServicesToBeAdded = model.LeaveApplicationLink!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.LeaveApplicationLink.AddRange(newServicesToBeAdded!.Select(x => ToLeaveApplicationLinkServiceLink(entity, x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing leave application service that are modified during leave application update
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task LeaveApplicationServiceToBeUpdated(LeaveApplication entity, LeaveApplicationVm model)
        {
            var existingServicesToBeUpdated = model.LeaveApplicationLink!.Where(x => !Guid.Empty.Equals(x.Uid));
            LeaveApplicationLink leaveApplicationLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                leaveApplicationLink = (await _repository.DbContext.LeaveApplicationLink.FindAsync(item.Uid))!;
                if (leaveApplicationLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(leaveApplicationLink);

                    if (item.IsDeleted)
                    {
                        leaveApplicationLink.IsDeleted = true;
                        leaveApplicationLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        leaveApplicationLink.UpdatedBy = _callerService.UserUid;
                        leaveApplicationLink.UpdatedOn = Utility.GetCurrentDateTime();
                        _repository.DbContext.LeaveApplicationLink.Update(updatedEntity);
                        await Task.CompletedTask;
                    }
                }
            }

            Guid tenantId = _callerService.TenantId;
            LeaveMessage leaveMessage = await GetMessageConfig(entity, Leave.LeaveApplicationSubjectCode, Path.Combine(Directory.GetCurrentDirectory(), AppPath.Template, Leave.LeaveRequestPath));
            BackgroundJob.Enqueue(() => SendLeaveRequest(entity, leaveMessage, false, tenantId));
        }

        /// <summary>
        /// Get LeaveApplicationLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private LeaveApplicationLink ToLeaveApplicationLinkServiceLink(LeaveApplication entity, LeaveApplicationLink x)
        {
            return new LeaveApplicationLink()
            {
                LeaveApplicationId = entity.Uid,
                DateOfLeave = x.DateOfLeave,
                TimeSlotId = x.TimeSlotId,
                Uid = Guid.NewGuid(),
                CreatedBy = _callerService.UserUid,
                CreatedOn = Utility.GetCurrentDateTime(),
                TenantId = _callerService.TenantId,
                IsActive = true,
                UpdatedBy = null,
                UpdatedOn = null,
                IsDeleted = false,
                DeletedOn = null,
            };
        }

        /// <summary>
        /// Return leave application with leave application link result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<LeaveApplicationResult> ToEntityResult(LeaveApplication entity)
        {
            IQueryable<LeaveApplicationLink> queryLeaveApplicationLink = _repository.DbContext.LeaveApplicationLink.Where(lal => lal.LeaveApplicationId.Equals(entity.Uid));
            LeaveApplicationResult leaveApplicationResult = new(entity, null, null)
            {
                LeaveApplicationLink = queryLeaveApplicationLink.ToDtoList()
            };

            return new Result<LeaveApplicationResult>(leaveApplicationResult);
        }

        /// <summary>
        /// This function use to check leave limit.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<bool> IsLeaveLimitExist(LeaveApplicationVm model)
        {
            Result<LeaveType>? leaveTypeResult = await _leaveTypeService.GetByUidAsync(model.LeaveTypeId);
            LeaveType leaveType = leaveTypeResult!.Entity!;

            Guid monthlyDurationId = await GetLeaveDurationId(Leave.Monthly);
            Guid approvedLeaveId = await GetLeaveStatusId(Leave.Approve);
            Guid pendingLeaveId = await GetLeaveStatusId(Leave.Pending);

            int totalLeave = leaveType.Count * leaveType.Occurrence * (leaveType.Uid == monthlyDurationId ? 12 : 1);
            int usedLeave = await GetLeaveDays(approvedLeaveId, model);
            int pendingToApprove = await GetLeaveDays(pendingLeaveId, model);

            return totalLeave < usedLeave + pendingToApprove + model.Days;
        }

        /// <summary>
        /// Check leave date is already exist or not
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task CheckLeaveExist(LeaveApplicationVm model, Guid? uid)
        {
            IQueryable<LeaveApplication> leave = await GetAll();
            leave = leave.Where(l => l.UserId.Equals(_callerService.UserUid));

            IQueryable<LeaveStatus> leaveStatuses = (await _leaveStatusService.GetAllAsync()).AsQueryable();

            List<Guid> statusIds = leaveStatuses.Where(o => o.Code == Leave.Cancel || o.Code == Leave.Reject).Select(o => o.Uid).ToList();

            var getOverride = await leave.Where(l => !statusIds.Contains(l.StatusId) && !(model.EndDate < l.StartDate || model.StartDate > l.EndDate) &&
                                    (!uid.HasValue || l.Uid != uid.Value) && !l.IsDeleted && l.UserId.Equals(_callerService.UserUid) &&
                                    l.LeaveTypeId.Equals(model.LeaveTypeId)).FirstOrDefaultAsync();

            if (getOverride != null)
            {
                throw new ValidationException(Message.LeaveAlredyExist);
            }

        }
        #endregion

        #region 'Status Change'
        /// <summary>
        /// This function use to change leave status
        /// </summary>
        /// <param name="leaveStatus"></param>
        /// <returns></returns>
        public async Task<Response<LeaveApplication>> ChangeStatus(LeaveStatusVm leaveStatus)
        {
            LeaveApplication? leave = (await GetByUidAsync(leaveStatus.Uid)).Entity;

            leave.StatusId = leaveStatus.StatusId;
            leave.CancelReason = leaveStatus.CancelReason;
            LeaveApplication? leaveApplication = await UpdateLeaveStatus(leave);

            var leaveId = leave.Uid;
            var leaveStatusId = leave.StatusId;
            Guid tenantId = _callerService.TenantId;
            _backgroundJobClient.Enqueue(() => ProcessLeaveStatusChange(leave, leaveStatusId, tenantId));

            return new Response<LeaveApplication>(Status.Succeeded, System.Net.HttpStatusCode.OK, leaveApplication);
        }

        /// <summary>
        /// This function use to change leave status in database
        /// </summary>
        /// <param name="leave"></param>
        /// <returns></returns>
        public async Task<LeaveApplication> UpdateLeaveStatus(LeaveApplication leave)
        {
            leave.UpdatedBy = _callerService.UserUid;
            leave.UpdatedOn = Utility.GetCurrentDateTime();
            await UpdateAsync(leave, leave.Uid);

            return leave;
        }

        /// <summary>
        /// Run background process and send email
        /// </summary>
        /// <param name="leave"></param>
        /// <param name="leaveStatusId"></param>
        /// <returns></returns>
        public async Task ProcessLeaveStatusChange(LeaveApplication leave, Guid leaveStatusId, Guid tenantd)
        {
            try
            {
                var statusCode = await GetStatusCode(leaveStatusId);
                string code = string.Empty;
                string path = string.Empty;
                bool isSendToEmployee = true;

                if (statusCode.Equals(Leave.Approve))
                {
                    code = Leave.ApproveLeaveSubjectCode;
                    path = Leave.LeaveApprovePath;
                }
                else if (statusCode.Equals(Leave.Reject))
                {
                    code = Leave.RejectLeaveSubjectCode;
                    path = Leave.LeaveRejectPath;
                }
                else if (statusCode.Equals(Leave.Cancel))
                {
                    code = Leave.CancelLeaveSubjectCode;
                    path = Leave.LeaveCancelPath;
                    isSendToEmployee = false;
                }

                var leaveMessage = await GetMessageConfig(leave, code, Path.Combine(Directory.GetCurrentDirectory(), AppPath.Template, path));
                await SendLeaveRequest(leave, leaveMessage, isSendToEmployee, tenantd);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region 'Leave dashboard count'
        /// <summary>
        /// This function use to get count of leave.
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<EmployeeWiseLeaveCountResult>>> LeaveCount()
        {
            Guid employeeId = await GetEmployeeId();
            Employee? employee = (await _employeeService.GetByUidAsync(employeeId)).Entity;

            List<LeaveApplication> leaveApplications = await _repository.DbContext.LeaveApplication
                .Where(a => !a.IsDeleted && a.UserId == _callerService.UserUid && a.StartDate.Year == DateTime.Now.Year)
                .ToListAsync();

            IQueryable<LeaveType> leaveTypes = await _leaveTypeService.Where(lt => !lt.IsDeleted && lt.TenantId.Equals(_callerService.TenantId));
            IQueryable<LeaveStatus> leaveStatuses = (await _leaveStatusService.GetAllAsync()).AsQueryable().Where(ls => !ls.IsDeleted);
            IQueryable<LeaveDuration> leaveDurations = await _leaveDurationService.Where(ld => !ld.IsDeleted && ld.TenantId.Equals(_callerService.TenantId));

            var monthlyDurationId = leaveDurations.FirstOrDefault(o => o.Code == "MTL")?.Uid;
            var approvedLeaveId = leaveStatuses.FirstOrDefault(o => o.Code == "APR")?.Uid;
            var pendingLeaveId = leaveStatuses.FirstOrDefault(o => o.Code == "PND")?.Uid;

            //if (monthlyDurationId == null || approvedLeaveId == null || pendingLeaveId == null)
            //{
            //    throw new ValidationException(Message.LeaveTypesNotFound);
            //}

            List<Guid> genderIds = new List<Guid>();
            if (employee.GenderId != null)
                genderIds.Add((Guid)employee.GenderId);

            genderIds.Add((await _genderService.GetAllAsync()).FirstOrDefault(o => o.Code!.Equals("OTR"))!.Uid);

            var filteredLeaveTypes = leaveTypes
                .Where(t => t.GenderId.HasValue && genderIds.Contains(t.GenderId.Value))
                .ToList();

            var leaveCountResults = filteredLeaveTypes
                .Select(leaveType => new EmployeeWiseLeaveCountResult
                {
                    LeaveTypeId = leaveType.Uid,
                    LeaveType = leaveType.Name,
                    TotalLeaves = leaveType.Count * leaveType.Occurrence * (leaveType.DurationId == monthlyDurationId ? 12 : 1),
                    UsedLeave = leaveApplications
                        .Where(l => l.LeaveTypeId == leaveType.Uid && l.StatusId == approvedLeaveId)
                        .Sum(c => c.Days),
                    PendingToApprove = leaveApplications
                        .Where(l => l.LeaveTypeId == leaveType.Uid && l.StatusId == pendingLeaveId)
                        .Sum(c => c.Days),
                }).Select(s => new EmployeeWiseLeaveCountResult
                {
                    LeaveTypeId = s.LeaveTypeId,
                    LeaveType = s.LeaveType,
                    TotalLeaves = s.TotalLeaves,
                    UsedLeave = s.UsedLeave,
                    PendingToApprove = s.PendingToApprove,
                    AvailableLeave = s.TotalLeaves - s.UsedLeave,
                }).ToList();

            return new Response<List<EmployeeWiseLeaveCountResult>>(Status.Succeeded, System.Net.HttpStatusCode.OK, leaveCountResults);
        }
        #endregion

        #region 'Leaves Management'
        /// <summary>
        /// This function use to get paged list of emplyee and there leave.
        /// </summary>
        /// <returns></returns>
      public async Task<Response> EmployeeLeavesForManagment(LeaveFilter filter)
 {
     IEnumerable<User> users = await _userService.GetAllAsync() ?? throw new ValidationException(Message.UserNotFound);
     IEnumerable<Employee> employees = await _employeeService.GetAllAsync();

     IQueryable<Guid> statusIds = (await _leaveStatusService.Where(o => o.Code == Leave.Cancel || o.Code == Leave.Reject))
                                  .Select(o => o.Uid);

     IQueryable<LeaveApplication> leaveApplications = (await GetAll())
         .Where(l => !l.IsDeleted && l.TenantId.Equals(_callerService.TenantId));

            if (filter.Month.HasValue)
            {
                leaveApplications = leaveApplications.Where(l => l.StartDate.Month.Equals(filter.Month.Value));
            }

     User? user = (await _userService.GetByUidAsync(_callerService.UserUid)).Entity;

     if (user == null || user.InfoId == null)
     {
         return new Response(
             isSuccess: false,
             httpStatusCode: HttpStatusCode.BadRequest,
             model: "User or InfoId not found"
         );
     }
            int reportingCount = 0;
            if (!_callerService.Role.Equals(Roles.Admin.ToString())){
                Guid callerInfoId = user.InfoId;

                List<Guid> reportingEmployeeIds = employees
                    .Where(e => e.ReportingTo == callerInfoId)
                    .Select(e => e.Uid)
                    .ToList();
                reportingCount = reportingEmployeeIds.Count();

                List<Guid> reportingUserIds = users
                    .Where(u => reportingEmployeeIds.Contains(u.InfoId))
                    .Select(u => u.Uid)
                    .ToList();

                leaveApplications = leaveApplications
                    .Where(la => reportingUserIds.Contains(la.UserId));
            }
     

     int totalCount = leaveApplications.Count();

     leaveApplications = leaveApplications.Paging<LeaveApplication>(filter);

     IQueryable<LeaveType> leaveTypes = (await _leaveTypeService.GetAllAsync()).AsQueryable();
     IQueryable<LeaveStatus> leaveStatus = (await _leaveStatusService.GetAllAsync()).AsQueryable();
     IQueryable<LeaveApplicationLink> queryLeaveApplicationLink = _repository.DbContext.LeaveApplicationLink.Where(lal => !lal.IsDeleted);

     var result = (from leaveApplication in leaveApplications
                   join leaveType in leaveTypes on leaveApplication.LeaveTypeId equals leaveType.Uid into leaveTypeGroup
                   from leaveType in leaveTypeGroup.DefaultIfEmpty()
                   join usr in users on leaveApplication.UserId equals usr.Uid into employeeGroup
                   from usr in employeeGroup.DefaultIfEmpty()
                   join status in leaveStatus on leaveApplication.StatusId equals status.Uid into statusGroup
                   from status in statusGroup.DefaultIfEmpty()
                   join leaveApplicationLink in queryLeaveApplicationLink on leaveApplication.Uid equals leaveApplicationLink.LeaveApplicationId into leaveApplicationLinkGroup
                   select new LeaveApplicationForHrResult()
                   {
                       Uid = leaveApplication.Uid,
                       EmployeeName = usr.Name,
                       LeaveTypeId = leaveApplication.LeaveTypeId,
                       LeaveName = leaveType.Name,
                       Reason = leaveApplication.Reason,
                       StartDate = leaveApplication.StartDate,
                       EndDate = leaveApplication.EndDate,
                       Days = leaveApplication.Days,
                       StatusId = leaveApplication.StatusId,
                       StatusName = status.Name,
                       AppliedOn = leaveApplication.AppliedOn,
                       ProofUrl = "",
                       LeaveApplicationLink = leaveApplicationLinkGroup.ToList(),
                       StatusCode = status.Code
                   });

     result = ApplyQueryFilter(result, filter.Query);

     var tableData = new Result<LeaveApplicationForHrResult>(
         totalCount: totalCount,
         pageSize: filter.PageSize,
         pageNum: filter.Page,
         results: result
     )
     {
         Object = new
         {
             ReportingCount = reportingCount
         }
     };


     return new Response(
         isSuccess: true,
         httpStatusCode: HttpStatusCode.OK,
         model: tableData
     );
 }
        #endregion

        #region 'Common small functions'

        /// <summary>
        /// This function use to get leave status code
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<string> GetStatusCode(Guid uid)
        {
            LeaveStatus? leaveStatus = (await _leaveStatusService.GetByUidAsync(uid)).Entity;
            return leaveStatus!.Code ?? "";
        }

        /// <summary>
        /// This function use to get leave type name
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<string> GetLeaveType(Guid uid)
        {
            LeaveType? leaveType = (await _leaveTypeService.GetByUidAsync(uid)).Entity;
            return leaveType!.Name ?? "";
        }

        /// <summary>
        /// This function use to get leave duration id
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<Guid> GetLeaveDurationId(string code)
        {
            var leaveDurations = await _leaveDurationService.GetAllAsync();
            return leaveDurations.FirstOrDefault(ld => ld.Code == code)?.Uid ?? Guid.Empty;
        }

        /// <summary>
        /// This function use to get leave status id
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<Guid> GetLeaveStatusId(string code)
        {
            var leaveStatuses = (await _leaveStatusService.GetAllAsync());
            return leaveStatuses.FirstOrDefault(ld => ld.Code == code)?.Uid ?? Guid.Empty;
        }

        /// <summary>
        /// This function use to get leave count id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<int> GetLeaveDays(Guid id, LeaveApplicationVm model)
        {
            IQueryable<LeaveApplication> leaveApplications = (await GetAllAsync()).AsQueryable().Where(l => l.UserId.Equals(_callerService.UserUid) && l.LeaveTypeId == model.LeaveTypeId);

            return await leaveApplications
                .Where(l => l.StatusId == id)
                .SumAsync(c => c.Days);
        }

        /// <summary>
        /// This function is use to get employee id using user id
        /// </summary>
        /// <returns></returns>
        public async Task<Guid> GetEmployeeId()
        {
            User? user = (await _userService.GetByUidAsync(_callerService.UserUid)).Entity;
            return user.InfoId;
        }

        /// <summary>
        /// This function is use to filter leave applications with name, reson, type, employee & status 
        /// </summary>
        /// <returns></returns>
        private IQueryable<LeaveApplicationForHrResult> ApplyQueryFilter(IQueryable<LeaveApplicationForHrResult> result, string query)
        {
            if (!string.IsNullOrEmpty(query))
            {
                result = result.Where(r => r.EmployeeName!.Contains(query) ||
                                           r.LeaveName!.Contains(query) ||
                                           r.Reason!.Contains(query) ||
                                           r.StartDate!.ToString()!.Contains(query) ||
                                           r.StatusName!.Contains(query));
            }

            return result;
        }
        #endregion

        #region 'Email Functions'
        /// <summary>
        /// This function use to get employee
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<string> GetConfig(string code)
        {
            IQueryable<MailConfigs> configsData = (await _mailConfigService.GetAllAsync()).AsQueryable();
            MailConfigs? configs = configsData.Where(m => m.Code!.Equals(code)).FirstOrDefault();
            return configs?.Value ?? null;
        }

        /// <summary>
        /// This function use to get mail related leave data
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="subjectCode"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public async Task<LeaveMessage> GetMessageConfig(LeaveApplication entity, string subjectCode, string path)
        {
            LeaveMessage leaveMessage = new LeaveMessage()
            {
                Path = path,
                Subject = await GetConfig(subjectCode),
                IsSendEmployee = true,
                LeaveType = await GetLeaveType(entity.LeaveTypeId),
                Reason = entity.Reason,
                UserName = await GetConfig(Leave.User)
            };
            return leaveMessage;
        }

        /// <summary>
        /// This function use to create email message
        /// </summary>
        /// <param name="message"></param>
        /// <param name="employee"></param>
        /// <param name="toEmail"></param>
        /// <param name="ccEmail"></param>
        /// <returns></returns>
        public MailMessage SetLeaveMessage(LeaveMessage message,
            LeaveApplication leaveApplication,
            Employee employee,
            List<string>? toEmail = null,
            List<string>? ccEmail = null)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(message.Path!))
            {
                body = reader.ReadToEnd();
            }
            DateTime createdOn = leaveApplication.CreatedOn ?? DateTime.Now;
            body = body.Replace("##NAME", $"{employee?.FirstName} {employee?.LastName}")
                       .Replace("##REASON", message.Reason)
                       .Replace("##FROM", leaveApplication.StartDate.AddHours(6).ToString("dd MMMM, yyyy"))
                       .Replace("##TO", leaveApplication.EndDate.AddHours(6).ToString("dd MMMM, yyyy"))
                       .Replace("##DAYS", leaveApplication.Days.ToString())
                       .Replace("##TYPE", message.LeaveType)
                       .Replace("##APPLIED", createdOn.AddHours(6).ToString("dd MMMM, yyyy"));

            MailMessage mailMessage = new MailMessage
            {
                From = new MailAddress(message.UserName!),
                Subject = message.Subject,
                Body = body,
                IsBodyHtml = true
            };

            if (toEmail != null)
            {
                foreach (var email in toEmail)
                {
                    mailMessage.To.Add(new MailAddress(email));
                }
            }

            return mailMessage;
        }

        /// <summary>
        /// This function use to send leave request mail.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="created"></param>
        /// <returns></returns>
        public async Task SendLeaveRequest(LeaveApplication created, LeaveMessage leaveMessage, bool isSentToEmployee, Guid tenentId)
        {
            User? user = (await _userService.GetAllAsync()).Where(u => u.TenantId.Equals(tenentId)).FirstOrDefault();
            List<string> toEmail = new[] { user == null ? string.Empty : user!.Email }.ToList();

            User? userData = (await _userService.GetByUidAsync(created.UserId)).Entity;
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

            _ = await _sendService.SendMail(SetLeaveMessage(leaveMessage, created, employee!, toEmail, ccEmail), config);
        }
        #endregion

    }
}