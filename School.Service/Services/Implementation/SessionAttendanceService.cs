// <copyright file="SessionAttendanceService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class session attendance operation</summary>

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
using School.Tenant.Service.Services.Interface;
using School.Core.Extentions;
using School.Data.Responses;
using School.Data.Enums;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Class Session Attendance Service
    /// </summary>
    public class SessionAttendanceService : VmService<SessionAttendance, SessionAttendanceVm, SessionAttendanceFilter, Result<SessionAttendanceResult>>, ISessionAttendanceService
    {

        #region 'Declaration'
        private readonly IClassStudentService _classStudentService;
        private readonly IPublicHolidaysService _holidaysService;
        private readonly IClassSessionDayLinkService _classSessionDayLinkService;
        private readonly IClassSessionService _classSessionService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the SessionAttendanceService
        /// </summary>
        /// <param name="sessionAttendanceRepository"></param>
        /// <param name="callerService"></param>
        public SessionAttendanceService(
            IRepository<SessionAttendance, TenantContext> sessionAttendanceRepository,
            IClassStudentService classStudentService,
            IPublicHolidaysService holidaysService,
            IClassSessionService classSessionService,
            IClassSessionDayLinkService classSessionDayLinkService,
            ICallerService callerService
        ) : base(sessionAttendanceRepository, callerService)
        {
            _classStudentService = classStudentService;
            _holidaysService = holidaysService;
            _classSessionService = classSessionService;
            _classSessionDayLinkService = classSessionDayLinkService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class session attendance
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class session attendance matching filter</returns>
        public override async Task<Result<SessionAttendanceResult>> GetListAsync(SessionAttendanceFilter filter)
        {
            IQueryable<SessionAttendance> query = (await GetAll())
                                               .Filter<SessionAttendance, SessionAttendanceFilter>(filter, WhereFilter)
                                               .Contains<SessionAttendance>(filter, WhereContains)
                                               .Sort<SessionAttendance>(filter);

            if (filter.SessionId != Guid.Empty && filter.TeacherId != Guid.Empty)
            {
                query = query.Where(s => s.SessionId.Equals(filter.SessionId) && s.TeacherId.Equals(filter.TeacherId));
            }

            return new Result<SessionAttendanceResult>(
                        entity: new SessionAttendanceResult
                        {
                            Attendances = query.ToClassSessionAttendanceList()
                        });
        }

        /// <summary>
        /// Get ClassSession Attendance
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<SessionAttendance>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.SessionAttendance.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Session Attendance
        /// </summary>
        /// <param name="query">IQueryable<SessionAttendance></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<SessionAttendance> WhereContains(IQueryable<SessionAttendance> query, string k)
        {
            return query.Where(x => (
                x.SessionId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter Class Attendance
        /// </summary>
        /// <param name="query">IQueryable<SessionAttendance></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<SessionAttendance> WhereFilter(IQueryable<SessionAttendance> query, SessionAttendanceFilter filter)
        {
            if (filter.TeacherId.HasValue && filter.SessionId.HasValue)
            {
                query = query.Where(cs => cs.TeacherId.Equals(filter.TeacherId) && cs.SessionId.Equals(filter.SessionId));
            }

            if (filter.DateTime.HasValue)
            {
                query = query.Where(cs => cs.DateTime.Equals(filter.DateTime));
            }

            return query;
        }
        #endregion

        #region Mobile use

        /// <summary>
        /// returns list of current month's punched attendances
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<Response> GetMonthlyAttendance(ClassFilter filter)
        {
            IQueryable<ClassSessionDayLink> week = (await _classSessionDayLinkService.GetAllAsync()).AsQueryable();
            IQueryable<ClassSession> sessions = (await _classSessionService.GetAllAsync()).AsQueryable();
            IQueryable<PublicHolidays> availableHolidays = (await _holidaysService.GetAllAsync()).Where(holiday => holiday.TenantId.Equals(_callerService.TenantId) && holiday.Date.Month == DateTime.Now.Month && holiday.Date.Year == DateTime.Now.Year).AsQueryable();


            IQueryable<SessionAttendance> attendances = from attendance in await GetAll()
                                                        where !filter.StudentId.HasValue || attendance.StudentId == filter.StudentId.Value
                                                        where !filter.Date.HasValue || attendance.DateTime.Year == filter.Date.Value.Year
                                                        where !filter.Date.HasValue || attendance.DateTime.Month == filter.Date.Value.Month
                                                        join day in week on attendance.SessionId equals day.Uid
                                                        join session in sessions on day.ClassSessionId equals session.Uid
                                                        where !filter.ClassId.HasValue || session.ClassId == filter.ClassId.Value
                                                        where !filter.EducationYearId.HasValue || session.EducationYearId == filter.EducationYearId.Value
                                                        where !filter.ClassShiftLinkId.HasValue || session.ClassShiftLinkId == filter.ClassShiftLinkId.Value
                                                        select attendance;

            var presents = attendances.GroupBy(e => e.DateTime)
                                      .Where(g => g.First().Attendance == AttendanceStatus.Present)
                                      .Select(student => student.First().DateTime);

            var absents = attendances.GroupBy(e => e.DateTime)
                                     .Where(g => g.First().Attendance == AttendanceStatus.Absent)
                                     .Select(student => student.First().DateTime);

            var holidays = availableHolidays.Select(holiday => holiday.Date);

            var result = new
            {
                presents = presents,
                absents = absents,
                holidays = holidays
            };

            return new Response(true, System.Net.HttpStatusCode.OK, result);
        }


        /// <summary>
        /// gets assosiated student attendance summery for current month
        /// </summary>
        /// <returns> set of specific information to directly display </returns>
        public async Task<Response> GetDashboardAttedance(ClassFilter filter)
        {
            int availableHolidays = (await _holidaysService.GetAllAsync()).Where(holiday => holiday.TenantId.Equals(_callerService.TenantId) && holiday.Date.Month == DateTime.Now.Month && holiday.Date.Year == DateTime.Now.Year).Count();

            IQueryable<ClassSessionDayLink> week = (await _classSessionDayLinkService.GetAllAsync()).AsQueryable();
            IQueryable<ClassSession> sessions = (await _classSessionService.GetAllAsync()).AsQueryable();

            IQueryable<SessionAttendance> attendances = from attendance in await GetAll()
                                                        where !filter.StudentId.HasValue || attendance.StudentId == filter.StudentId.Value
                                                        where attendance.DateTime.Month == DateTime.Now.Month && attendance.DateTime.Year == DateTime.Now.Year
                                                        join day in week on attendance.SessionId equals day.Uid
                                                        join session in sessions on day.ClassSessionId equals session.Uid
                                                        where !filter.ClassId.HasValue || session.ClassId == filter.ClassId.Value
                                                        where !filter.EducationYearId.HasValue || session.EducationYearId == filter.EducationYearId.Value
                                                        where !filter.ClassShiftLinkId.HasValue || session.ClassShiftLinkId == filter.ClassShiftLinkId.Value
                                                        select attendance;

            var result = new
            {
                Present = attendances.Where(a => a.Attendance == AttendanceStatus.Present).Count(),
                Absent = attendances.Where(a => a.Attendance == AttendanceStatus.Absent).Count(),
                Holidays = availableHolidays
            };

            return new Response(true, System.Net.HttpStatusCode.OK, result);
        }

        #endregion

        #region 'Post'
        /// <summary>
        /// Add bulk data into attendance
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<SessionAttendanceResult>> AddAsync(SessionAttendanceVm model)
        {
            ValidateAdd(model);
            SessionAttendance entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await SessionAttendanceServices(model);
            await _repository.SaveAsync();
            entity.SessionId = model!.SessionId;
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add attendance services
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task SessionAttendanceServices(SessionAttendanceVm model)
        {
            if (model.Attendance == null || !model.Attendance.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await SessionAttendanceToBeAdded(model);
            await SessionAttendanceToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add session attendance services
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task SessionAttendanceToBeAdded(SessionAttendanceVm model)
        {
            var newServicesToBeAdded = model.Attendance!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.SessionAttendance.AddRange(newServicesToBeAdded!.Select(x => ToSessionAttendanceServiceLink(x, model)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing session attendance service that are modified during session attendance update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task SessionAttendanceToBeUpdated(SessionAttendanceVm model)
        {
            var existingServicesToBeUpdated = model.Attendance!.Where(x => !Guid.Empty.Equals(x.Uid));
            SessionAttendance assessmentSubjectLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                assessmentSubjectLink = (await _repository.DbContext.SessionAttendance.FindAsync(item.Uid))!;
                if (assessmentSubjectLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(assessmentSubjectLink);

                    if (item.IsDeleted)
                    {
                        assessmentSubjectLink.IsDeleted = true;
                        assessmentSubjectLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        assessmentSubjectLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.SessionAttendance.Update(updatedEntity);
                    }

                }
            }
        }

        /// <summary>
        /// Get SessionAttendance object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private SessionAttendance ToSessionAttendanceServiceLink(SessionAttendance x, SessionAttendanceVm model)
        {
            return new SessionAttendance()
            {
                DateTime = model.DateTime,
                SessionId = model.SessionId,
                StudentId = x.StudentId,
                TeacherId = model.TeacherId,
                Attendance = x.Attendance,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return session attendance to session attendance result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<SessionAttendanceResult> ToEntityResult(SessionAttendance entity)
        {
            IQueryable<SessionAttendance>? sessionAttendance = _repository.DbContext.SessionAttendance
                   .AsQueryable()
                   .Where(a => a.SessionId.Equals(entity.SessionId) && a.TeacherId.Equals(entity.TeacherId));

            SessionAttendanceResult sessionAttendanceResult = new()
            {
                Attendances = sessionAttendance.ToClassSessionAttendanceList(),
            };

            return new Result<SessionAttendanceResult>(sessionAttendanceResult);
        }
        #endregion
    }
}
