// <copyright file="ClassSessionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class session operation</summary>

using School.Core.Extention;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Class Session Service
    /// </summary>
    public class ClassSessionService : VmService<ClassSession, ClassSessionVm, ClassFilter, Result<ClassSessionResult>>, IClassSessionService
    {
        #region 'Declaration'
        private readonly IClassSessionDayLinkService _classSessionDayLinkService;
        private readonly IClassService _classService;
        private readonly IClassShiftService _classShiftService;
        private readonly IClassShiftLinkService _classShiftLinkService;
        private readonly ISubjectService _subjectService;
        private readonly IEmployeeService _employeeService;
        private readonly IEducationYearService _educationYearService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassSessionService
        /// </summary>
        /// <param name="classSessionRepository"></param>
        /// <param name="callerService"></param>
        public ClassSessionService(IRepository<ClassSession, TenantContext> classSessionRepository,
            ICallerService callerService,
            IClassSessionDayLinkService classSessionDayLinkService,
            IClassService classService,
            IClassShiftService classShiftService,
            IClassShiftLinkService classShiftLinkService,
            ISubjectService subjectService,
            IEmployeeService employeeService,
            IEducationYearService educationYearService
        ) : base(classSessionRepository, callerService)
        {
            _classSessionDayLinkService = classSessionDayLinkService;
            _classService = classService;
            _classShiftService = classShiftService;
            _classShiftLinkService = classShiftLinkService;
            _subjectService = subjectService;
            _employeeService = employeeService;
            _educationYearService = educationYearService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class session
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class session matching filter</returns>
        public override async Task<Result<ClassSessionResult>> GetListAsync(ClassFilter filter)
        {
            Guid classSessionId = Guid.Empty;
            IQueryable<ClassSession> query = (await GetAll())
                                                .Filter<ClassSession, ClassFilter>(filter, WhereFilter)
                                                .Contains<ClassSession>(filter, WhereContains)
                                                .Sort<ClassSession>(filter);
            int totalCount = query.Count();

            Guid? classShifts = (await _classShiftService.GetAllAsync()).FirstOrDefault((cs) => cs.ClassId.Equals(filter.ClassId) && cs.EducationYearId.Equals(filter.EducationYearId))?.Uid;
            List<ClassShiftLink> classShiftLinks = (await _classShiftLinkService.GetAllAsync()).Where((cs) => cs.ClassShiftId.Equals(classShifts)).ToList();

            query = query.Paging<ClassSession>(filter);
            List<ClassSessionDayLink> queryClassSessionLink = (await _classSessionDayLinkService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Subject> subjects = (await _subjectService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Employee> employees = (await _employeeService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();

            var results = (from item in query.ToList()
                           join csl in classShiftLinks on item.ClassShiftLinkId equals csl.Uid
                           join cq in queryClassSessionLink on item.Uid equals cq.ClassSessionId into classSessionGroup
                           select new ClassSessionResult(item, csl.ShiftId, csl.SectionId)
                           {
                               Sessions = (from session in classSessionGroup
                                           join sub in subjects on session.SubjectId equals sub.Uid
                                           join emp in employees on session.TeacherId equals emp.Uid
                                           select new ClassSessionDayLinkRes(session, sub, emp)).ToList()
                           }).ToList();

            return new Result<ClassSessionResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: results
            );
        }

        /// <summary>
        /// Get Class Session
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassSession>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassSession.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Session
        /// </summary>
        /// <param name="query">IQueryable<ClassSession></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassSession> WhereContains(IQueryable<ClassSession> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }

        /// <summary>
        /// Filter Class Session
        /// </summary>
        /// <param name="query">IQueryable<ClassSession></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<ClassSession> WhereFilter(IQueryable<ClassSession> query, ClassFilter filter)
        {
            if (filter.EducationYearId.HasValue)
            {
                query = query.Where(cs => cs.EducationYearId.Equals(filter.EducationYearId));
            }

            if (filter.ClassId.HasValue)
            {
                query = query.Where(cs => cs.ClassId.Equals(filter.ClassId));
            }

            if (filter.ClassSessionId.HasValue)
            {
                query = query.Where(cs => cs.Uid.Equals(filter.ClassSessionId));
            }

            if (filter.ClassShiftLinkId.HasValue)
            {
                query = query.Where(cs => cs.ClassShiftLinkId.Equals(filter.ClassShiftLinkId));
            }
            return query;
        }

        public async Task<Response<Result<SessionCardResult>>> GetAllClassSessions(ClassFilter filter)
        {
            IQueryable<Class> classes = (await _classService.GetAllAsync()).AsQueryable().Where(c => c.TenantId.Equals(_callerService.TenantId));
            IQueryable<ClassSessionDayLink> week = (await _classSessionDayLinkService.GetAllAsync()).AsQueryable().Where(w => w.TenantId.Equals(_callerService.TenantId));
            IQueryable<ClassSession> classSessions = (await GetAllAsync()).AsQueryable().Where((cs) => cs.TenantId.Equals(_callerService.TenantId));
            if (filter.EducationYearId.HasValue || filter.EducationYearId != null)
            {
                classSessions = classSessions.Where(cs => cs.EducationYearId.Equals(filter.EducationYearId));
            }
            IQueryable<ClassShiftLink> classShiftLinks = (await _classShiftLinkService.GetAllAsync()).AsQueryable().Where((cs) => cs.TenantId.Equals(_callerService.TenantId));
            // Using Core EF method to handle circular dependancy
            IQueryable<SessionAttendance> attendances = _repository.DbContext.SessionAttendance.Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId)).AsQueryable();

            var result = from item in classes
                         where !filter.ClassId.HasValue || item.Uid == filter.ClassId!.Value
                         join session in classSessions on item.Uid equals session.ClassId
                         where !filter.ClassShiftLinkId.HasValue || session.ClassShiftLinkId == filter.ClassShiftLinkId.Value
                         where session.StartDate.Date <= filter.Date!.Value.Date && session.EndDate.Date >= filter.Date!.Value.Date
                         join day in week on session.Uid equals day.ClassSessionId
                         where !filter.TeacherId.HasValue || day.TeacherId == filter.TeacherId.Value
                         where day.Day == filter.Date!.Value.DayOfWeek.ToString()
                         join shiftLinks in classShiftLinks on session.ClassShiftLinkId equals shiftLinks.Uid
                         let hasAttendances = attendances.Any(record => record.DateTime.Date == filter.Date!.Value && record.SessionId == day.Uid)
                         select new SessionCardResult(item, day, hasAttendances, shiftLinks.ShiftId, shiftLinks.SectionId, shiftLinks.Uid, session.EducationYearId)
                         {
                             ProxyClassTeacher = _repository.DbContext.ProxyClassTeacher
                             .Where(p => !p.IsDeleted && p.TenantId.Equals(_callerService.TenantId) && p.ClassSessionDaylinkId.Equals(day.Uid) 
                                && p.ProxyDate.Date == filter.Date!.Value.Date)
                             .FirstOrDefault()
                         };

            Result<SessionCardResult> pagedResult = new Result<SessionCardResult>(result.Count(), filter.PageSize, filter.Page, result);

            return new Response<Result<SessionCardResult>>(true, System.Net.HttpStatusCode.OK, pagedResult);
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(ClassSessionVm model)
        {
            base.ValidateAdd(model);
            ValidateSessionDate(model).Wait();
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(ClassSession entity, ClassSessionVm model)
        {
            await UpsertClassSessionServices(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before update
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(ClassSessionVm model)
        {
            base.ValidateUpdate(model);
            ValidateSessionDate(model).Wait();
        }

        /// <summary>
        /// Post Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(ClassSession entity, ClassSessionVm model)
        {
            await UpsertClassSessionServices(entity, model);
        }

        /// <summary>
        /// Pre Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(ClassSession entity, ClassSessionVm model)
        {
            await Task.CompletedTask; ;
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add class fee services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UpsertClassSessionServices(ClassSession entity, ClassSessionVm model)
        {

            if (model.Sessions == null || !model.Sessions.Any())
            {
                await Task.CompletedTask;
                return;
            }
            await ValidateSession(entity, model);
            await ClassSessionToBeAdded(entity, model);
            await ClassSessionToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Validate session - check there is any session that time and teacher id conflict with another class sessions
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ValidateSession(ClassSession entity, ClassSessionVm model)
        {
            EducationYear educationYear = ((await _educationYearService.GetAllAsync()).Where(e => !e.IsDeleted && e.TenantId.Equals(_callerService.TenantId) && e.IsDefault).FirstOrDefault()) ?? new EducationYear();
            List<Guid> classSessions = (await GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.EducationYearId.Equals(educationYear.Uid)).Select(cs => cs.Uid).ToList();
            List<ClassSessionDayLink> classSessionDayLink = model.Sessions.ToList();
            List<ClassSessionDayLink> allSessions = (await _classSessionDayLinkService.GetAllAsync())
                    .Where(s => !s.ClassSessionId.Equals(entity.Uid) && classSessions.Contains(s.ClassSessionId))
                    .ToList();

            foreach (var session in classSessionDayLink)
            {
                if (!Utility.TryConvertIntoTime(session.StartTime, out DateTime sessionStartTime) || !Utility.TryConvertIntoTime(session.EndTime, out DateTime sessionEndTime))
                {
                    continue; 
                }

                ClassSessionDayLink? conflictingSession = allSessions.FirstOrDefault(existingSession => 
                                                            Utility.TryConvertIntoTime(existingSession.StartTime, out DateTime existingStartTime) &&
                                                            Utility.TryConvertIntoTime(existingSession.EndTime, out DateTime existingEndTime) && existingSession.TeacherId == session.TeacherId && existingSession!.Day!.Equals(session.Day) &&
                                                            sessionStartTime < existingEndTime && sessionEndTime > existingStartTime);
                if (conflictingSession != null)
                {
                    string conflictMessage = string.Format(Message.SessionConflict, session.StartTime, session.EndTime);
                    throw new ValidationException(conflictMessage);
                }
            }

        }

        /// <summary>
        /// Add class session that are added during modify class session
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ClassSessionToBeAdded(ClassSession entity, ClassSessionVm model)
        {
            var newServicesToBeAdded = model.Sessions!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.ClassSessionDayLink.AddRange(newServicesToBeAdded!.Select(x => ToClassSessionServiceLink(entity, x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing class session that are modified during class session update
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ClassSessionToBeUpdated(ClassSessionVm model)
        {
            var existingServicesToBeUpdated = model.Sessions!.Where(x => !Guid.Empty.Equals(x.Uid));
            ClassSessionDayLink classSessionDayLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                classSessionDayLink = (await _repository.DbContext.ClassSessionDayLink.FindAsync(item.Uid))!;
                if (classSessionDayLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(classSessionDayLink);

                    if (item.IsDeleted)
                    {
                        classSessionDayLink.IsDeleted = true;
                        classSessionDayLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        classSessionDayLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.ClassSessionDayLink.Update(updatedEntity);
                    }
                }
            }
        }

        /// <summary>
        /// Get ClassSessionDayLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private ClassSessionDayLink ToClassSessionServiceLink(ClassSession entity, ClassSessionDayLink x)
        {
            return new ClassSessionDayLink()
            {
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                TeacherId = x.TeacherId,
                SubjectId = x.SubjectId,
                Day = x.Day,
                ClassSessionId = entity.Uid,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = null,
                TenantId = _callerService.TenantId,
                IsActive = true,
                ShiftId = x.ShiftId
            };
        }

        /// <summary>
        /// Return Class session to class session result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<ClassSessionResult> ToEntityResult(ClassSession entity)
        {
            var classSessionDayLinks = _classSessionDayLinkService.GetAllAsync().Result;
            ClassShiftLink? classShiftsLinks = _repository.DbContext.ClassShiftLink.FirstOrDefault((cs) => cs.Uid.Equals(entity.ClassShiftLinkId) && !cs.IsDeleted && cs.TenantId.Equals(_callerService.TenantId));
            List<ClassSessionDayLink> queryClassSessionLink = classSessionDayLinks
                .Where(cst => cst.ClassSessionId.Equals(entity.Uid)).ToList();
            List<Subject> subjects = _repository.DbContext.Subject.Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Employee> employees = _repository.DbContext.Employee.Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId)).ToList();


            ClassSessionResult classSessionResult = new(entity, classShiftsLinks?.ShiftId, classShiftsLinks?.SectionId)
            {
                Sessions = (from session in queryClassSessionLink
                            join sub in subjects on session.SubjectId equals sub.Uid
                            join emp in employees on session.TeacherId equals emp.Uid
                            select new ClassSessionDayLinkRes(session, sub, emp)).ToList()
            };

            return new Result<ClassSessionResult>(classSessionResult);
        }

        /// <summary>
        /// Validates whether the class session dates overlap with existing sessions.
        /// </summary>
        /// <param name="classSession">The class session to validate.</param>
        /// <returns>True if valid; throws an exception otherwise.</returns>
        private async Task ValidateSessionDate(ClassSessionVm classSession)
        {
            IQueryable<ClassSession> overlappingSessions = (await GetAll())
                .Where(cs =>
                    cs.ClassShiftLinkId.Equals(classSession.ClassShiftLinkId) &&
                    (classSession.Uid == null || cs.Uid != classSession.Uid) &&
                    (
                        (classSession.StartDate >= cs.StartDate && classSession.StartDate <= cs.EndDate) ||
                        (classSession.EndDate >= cs.StartDate && classSession.EndDate <= cs.EndDate) ||
                        (classSession.StartDate <= cs.StartDate && classSession.EndDate >= cs.EndDate)
                    ));

            if (overlappingSessions.Any())
            {
                throw new ValidationException(Message.DuplicateDataCode);
            }
        }
        #endregion
    }
}