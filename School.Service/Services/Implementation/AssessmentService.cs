// <copyright file="AssessmentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>22-07-2024</date>
// <summary>Implementation of assessment operation</summary>

using Hangfire;
using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Notification.Helper;
using School.Repository;
using School.Send.Services.Interface;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Assessment Service
    /// </summary>
    public class AssessmentService : VmService<Assessment, Assessment, AssessmentFilter, Result<AssessmentResult>>, IAssessmentService
    {
        #region 'Declaration'
        private readonly IClassService _classService;
        private readonly IEducationYearService _educationYearService;
        private readonly ISubjectService _subjectService;
        private readonly IAssessmentSubjectLinkService _assesmentSubjectLinkService;
        private readonly ISendService _sendService;
        private readonly IClassSubjectService _classSubjectService;
        private readonly IClassSubjectTeacherLinkService _classSubjectTeacherLinkService;
        private readonly IClassStudentLinkService _classStudentLinkService;
        private readonly IUserDeviceTokensService _userDeviceTokensService;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly IUserService _userService;
        private readonly INotificationConfigLinkService _notificationConfigLinkService;
        private readonly IBackgroundJobClient _backgroundJobClient;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the AssessmentService
        /// </summary>
        /// <param name="assessmentRepository"></param>
        /// <param name="callerService"></param>
        public AssessmentService(IRepository<Assessment, TenantContext> assessmentRepository, ICallerService callerService, ISubjectService subjectService,
            IAssessmentSubjectLinkService assesmentSubjectLinkService, IClassService classService,
            IEducationYearService educationYearService, ISendService sendService,
            INotificationConfigService notificationConfigService, IClassStudentLinkService classStudentLinkService,
            IClassSubjectService classSubjectService, IClassSubjectTeacherLinkService classSubjectTeacherLinkService, IUserService userService, 
            IUserDeviceTokensService userDeviceTokensService, INotificationConfigLinkService notificationConfigLinkService,
            IBackgroundJobClient backgroundJobClient)
            : base(assessmentRepository, callerService)
        {
            _classService = classService;
            _assesmentSubjectLinkService = assesmentSubjectLinkService;
            _subjectService = subjectService;
            _educationYearService = educationYearService;
            _sendService = sendService;
            _notificationConfigService = notificationConfigService;
            _classStudentLinkService = classStudentLinkService;
            _classSubjectTeacherLinkService = classSubjectTeacherLinkService;
            _classSubjectService = classSubjectService;
            _userService = userService;
            _userDeviceTokensService = userDeviceTokensService;
            _notificationConfigLinkService = notificationConfigLinkService;
            _backgroundJobClient = backgroundJobClient;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the assessment
        /// </summary>
        /// <param name="filter">Object of the filter assessment</param>
        /// <returns>List of the assessment matching filter</returns>
        public override async Task<Result<AssessmentResult>> GetListAsync(AssessmentFilter filter)
        {
            // Initializing the query for assessments
            IQueryable<Assessment> query = (await GetAll())
                .Filter<Assessment, AssessmentFilter>(filter, WhereFilter)
                .Contains<Assessment>(filter, WhereContains)
                .Sort<Assessment>(filter);

            int totalCount = query.Count();
            query = query.Paging<Assessment>(filter);

            IQueryable<Class> queryClass = (await _classService.GetAllAsync()).AsQueryable();
            IQueryable<EducationYear> queryEducationyear = (await _educationYearService.GetAllAsync()).AsQueryable();
            IQueryable<AssessmentSubjectLink> subjectLink = (await _assesmentSubjectLinkService.GetAllAsync()).AsQueryable().Where(x => x.TenantId.Equals(_callerService.TenantId));
           
            var assessments = (from item in query
                               join c in queryClass on item.ClassId equals c.Uid
                               join e in queryEducationyear on item.EducationYearId equals e.Uid
                               join x in subjectLink on item.Uid equals x.AssessmentId into subjectGroup
                               select new { item, c, e , subjectGroup}).ToList();

            DateTime currentDate = DateTime.UtcNow;

            var result = assessments.Select(x => new AssessmentResult(x.item, x.c, x.e)
            {
                Subjects =  x.subjectGroup.ToList(),
                Status = GetExamStatus(x.item.StartDate, x.item.EndDate, currentDate) 
            }).ToList();

            return new Result<AssessmentResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: result);
        }

        private string GetExamStatus(DateTime startDate, DateTime endDate, DateTime currentDate)
        {
            if (currentDate < startDate)
            {
                return StudentExamStatus.Upcoming; 
            }
            else if (currentDate > endDate)
            {
                return StudentExamStatus.Completed; 
            }
            else
            {
                return StudentExamStatus.Ongoing; 
            }
        }



        /// <summary>
        /// Get Assessment
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Assessment>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Assessment.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Assessment
        /// </summary>
        /// <param name="query">IQueryable<Class></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Assessment> WhereContains(IQueryable<Assessment> query, string k)
        {
            var matchingClassIds = (_classService.GetAllAsync()).Result.Where(d => d.Name!.Contains(k, StringComparison.OrdinalIgnoreCase)).Select(d => d.Uid);
            var matchingEducationIds = (_educationYearService.GetAllAsync()).Result.Where(d => d.Name!.Contains(k, StringComparison.OrdinalIgnoreCase)).Select(d => d.Uid);

            return query.Where(x => (
                x.Name!.Contains(k) ||
                matchingClassIds.Contains(x.ClassId) ||
                matchingEducationIds.Contains(x.EducationYearId)
            ));
        }

        public override async Task<Result<AssessmentResult>> GetByUidAsync(Guid uid)
        {
            IQueryable<Assessment>? assessmentData = await GetAll();
            Assessment? assessment = await assessmentData.Where(a => !a.IsDeleted && a.Uid.Equals(uid)).FirstOrDefaultAsync();

            Class? classData = await _repository.DbContext.Class.Where(c => c.Uid.Equals(assessment!.ClassId)).FirstOrDefaultAsync();
            EducationYear? education = await _repository.DbContext.EducationYear.Where(c => c.Uid.Equals(assessment!.EducationYearId)).FirstOrDefaultAsync();

            AssessmentResult assessmentResult = new AssessmentResult(assessment!, classData, education);

            return new Result<AssessmentResult>(assessmentResult);
        }

        /// <summary>
        /// Filter Student
        /// </summary>
        /// <param name="query">IQueryable<ClassStudent></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<Assessment> WhereFilter(IQueryable<Assessment> query, AssessmentFilter filter)
        {
            if (filter.EducationYearId != null)
            {
                query = query.Where(a => a.EducationYearId.Equals(filter.EducationYearId));
            }
            if (filter.ClassId != null)
            {
                query = query.Where(a => a.ClassId.Equals(filter.ClassId));
            }
            if (filter.ClassShiftLinkId != null)
            {
                query = query.Where(a => a.ClassShiftLinkId.Equals(filter.ClassShiftLinkId));
            }
            if (filter.ExamTypeId != null)
            {
                query = query.Where(a => a.ExamTypeId.Equals(filter.ExamTypeId));
            }
            return query;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Post add operation
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(Assessment entity, Assessment model)
        {
            await Task.CompletedTask;
            _backgroundJobClient.Enqueue(() => SendPushNotification(entity, _callerService.TenantId, true));
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Post update operation
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(Assessment entity, Assessment model)
        {
            await Task.CompletedTask;
            _backgroundJobClient.Enqueue(() => SendPushNotification(entity, _callerService.TenantId, false));
        }
        #endregion

        #region Mobile use
        public async Task<Response> GetDashboardExams()
        {
            IQueryable<AssessmentSubjectLink> examSubjects = (await _assesmentSubjectLinkService.GetAllAsync()).AsQueryable();
            IQueryable<Subject> subjects = (await _subjectService.GetAllAsync()).AsQueryable();

            var records = from exam in await GetAll()
                          join examSubject in examSubjects on exam.Uid equals examSubject.AssessmentId
                          join subject in subjects on examSubject.SubjectId equals subject.Uid
                          select new { exam, examSubject, subject };

            var result = records.GroupBy(exam => exam.exam.Uid)
                                .Select(exam => new {
                                                        Assesment = exam.First().exam,
                                                        Subjects = exam.Select(e => new AssessmentSubjectDetailResult(e.examSubject, e.subject))
                                                    });

            return new Response(true, System.Net.HttpStatusCode.OK, result);
        }
        #endregion

        #region 'Function'
        /// <summary>
        /// After edit assessment get edited data with class name and education name
        /// </summary>
        /// <param name="entity"><Assessment></param>
        /// <returns></returns>
        public override Result<AssessmentResult> ToEntityResult(Assessment entity)
        {
            Class? classData = _repository.DbContext.Class.Where(c => c.Uid.Equals(entity.ClassId)).FirstOrDefault();
            EducationYear? educationYear = _repository.DbContext.EducationYear.Where(c => c.Uid.Equals(entity.EducationYearId)).FirstOrDefault();
            AssessmentResult assessmentResult = new(entity, classData, educationYear);
            return new Result<AssessmentResult>(assessmentResult);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Send push notification assessment to students and teacher of seleted class
        /// </summary>
        /// <param name="assessment"></param>
        /// <param name="tenantId"></param>
        /// <param name="isAdd"></param>
        /// <returns></returns>
        public async Task SendPushNotification(Assessment assessment, Guid tenantId, bool isAdd)
        {
            NotificationConfig notificationConfig = (await _notificationConfigService.GetAllAsync()).Where(n => !n.IsDeleted && n.TenantId.Equals(tenantId) && n.Code.Equals("EXM")).FirstOrDefault()!;

            if (notificationConfig == null)
            {
                await Task.CompletedTask;
                return;
            }

            ClassSubject? classSubject = (await _classSubjectService.GetAllAsync()).Where(cs => !cs.IsDeleted && cs.TenantId.Equals(tenantId) && cs.EducationYearId.Equals(assessment.EducationYearId) && cs.ClassId.Equals(assessment.ClassId)).FirstOrDefault();

            if (classSubject == null)
            {
                await Task.CompletedTask;
                return;
            }

            List<Guid> classTeachersId = (await _classSubjectTeacherLinkService.GetAllAsync()).Where(ct => !ct.IsDeleted && ct.TeacherId.Equals(tenantId) && ct.ClassSubjectId.Equals(classSubject.Uid)).Select(ct => ct.TeacherId).ToList();
            List<Guid> classStudentsId = (await _classStudentLinkService.GetAllAsync()).Where(cs => !cs.IsDeleted && cs.TenantId.Equals(tenantId) && cs.EducationYearId.Equals(assessment.EducationYearId) && cs.ClassId.Equals(assessment.ClassId)).Select(cs => cs.StudentId).ToList();

            List<Guid> usersGuids = (await _userService.GetAllAsync()).Where(u => !u.IsDeleted && u.TenantId.Equals(tenantId) && classTeachersId.Contains(u.InfoId) || classStudentsId.Contains(u.InfoId)).Select(u => u.Uid).ToList();
            
            if (!notificationConfig.IsDefault)
            {
                usersGuids = (await _notificationConfigLinkService.GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(tenantId) && c.IsNotificationAllow && usersGuids.Contains(c.UserId)).Select(c => c.UserId).ToList();
            }

            List<string> deviceTokens = (await _userDeviceTokensService.GetAllAsync()).Where(ud => !ud.IsDeleted && ud.TenantId.Equals(tenantId) && usersGuids.Contains(ud.UserId)).Select(ud => ud.DeviceToken!).ToList();

            string title = isAdd ? Message.AssessmentCreate : Message.AssessmentUpdate;

            PushNotificationMessage pushNotificationMessage = new()
            {
                DeviceToken = deviceTokens,
                Title = title,
                Body = string.Format(Message.AssessmentPushMessage, assessment.Name, assessment.StartDate, assessment.EndDate)
            };

            await _sendService.SendPushNotificationAsync(pushNotificationMessage);
        }
        #endregion
    }
}
