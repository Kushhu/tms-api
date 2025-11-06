// <copyright file="EmployeeReportService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>19-11-2024</date>
// <summary>Implementation of employee reports operation</summary>

using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the employee report interface
    /// </summary>
    public class EmployeeReportService : IEmployeeReportService
    {
        #region 'Initialization'
        /// <summary>
        /// Tenant contaxt Instance 
        /// </summary>
        private readonly IClassService _classService;
        private readonly IUserService _userService;
        private readonly ICallerService _callerService;
        private readonly IEmployeeAttendanceService _employeeAttendanceService;
        private readonly IClassSessionService _classSessionService;
        private readonly IClassSessionDayLinkService _classSessionDayLinkService;
        private readonly ISubjectService _subjectService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the employee report service 
        /// </summary>
        /// <param name="context"></param>
        public EmployeeReportService(
            IClassService classService,
            IUserService userService,
            ICallerService callerService,
            IEmployeeAttendanceService employeeAttendanceService,
            IClassSessionService classSessionService,
            IClassSessionDayLinkService classSessionDayLinkService,
            ISubjectService subjectService

            )
        {
            _classService = classService;
            _userService = userService;
            _callerService = callerService;
            _employeeAttendanceService = employeeAttendanceService;
            _classSessionService = classSessionService;
            _classSessionDayLinkService = classSessionDayLinkService;
            _subjectService = subjectService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get employee attendance
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>List of country</returns>
        public async Task<Response> GetEmployeeAttendance(EmployeeReportFilter filter)
        {
            User user = await GetUser();
            (DateTime startDate, DateTime endDate) = ValidateFilter(filter);

            IQueryable<EmployeeAttendance> attendance = (await _employeeAttendanceService.GetAllAsync()).Where(a => a.EmployeeId.Equals(user.InfoId)).AsQueryable();
            IQueryable<EmployeeAttendance> attendanceRecords = attendance
                .Where(sa => sa.TimeStamp.Date >= startDate.Date && sa.TimeStamp.Date <= endDate.Date);
            
            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, attendanceRecords);
        }

        /// <summary>
        /// Get employee todays sessions 
        /// </summary>
        /// <returns>List of country</returns>
        public async Task<Response> GetEmployeeSessions()
        {
            DateTime now = DateTime.Now;
            DateTime toDay = now.Date;
            string dayName = now.ToString("dddd");

            User user = await GetUser();
            List<Class> classes = (await _classService.GetAllAsync()).ToList();
            List<Subject> subjects = (await _subjectService.GetAllAsync()).ToList();
            List<ClassSession> classSessions = (await _classSessionService.GetAllAsync()).Where(cs => toDay >= cs.StartDate && toDay <= cs.EndDate).ToList();
            List<Guid> classSessionIds = classSessions.Select(cs => cs.Uid).ToList();
            List<ClassSessionDayLink> classSessionDayLinks = (await _classSessionDayLinkService.GetAllAsync())
                .Where(sd => classSessionIds.Contains(sd.ClassSessionId) && sd.TeacherId.Equals(user.InfoId) && sd.Day.Equals(dayName))
                .ToList();

            var result = MapEmployeeSessions(classSessionDayLinks, classSessions, classes, subjects);

            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, result.ToList());
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// This function is use to get user
        /// </summary>
        /// <returns></returns>
        public async Task<User> GetUser()
        {
            User? user = (await _userService.GetByUidAsync(_callerService.UserUid)).Entity;
            if (user == null || user.InfoCode != RoleCode.Employee)
            {
                throw new ValidationException(Message.InvalidLogin);
            }
            return user;
        }

        /// <summary>
        /// This dunction is use to validate filter
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>List of country</returns>
        public (DateTime startDate, DateTime endDate) ValidateFilter(EmployeeReportFilter filter)
        {
            if (filter == null || filter.FromDate == null || filter.ToDate == null)
            {
                throw new ValidationException(Message.FilterNotNull);
            }
            DateTime startDate = filter.FromDate.Value;
            DateTime endDate = filter.ToDate.Value;

            return (startDate, endDate);
        }

        /// <summary>
        /// This function is use to map session with class & subject
        /// </summary>
        /// <param name="classSessionDayLinks"></param>
        /// <param name="classSessions"></param>
        /// <param name="classes"></param>
        /// <param name="subjects"></param>
        /// <returns>List of country</returns>
        private IEnumerable<EmployeeReportSessionResult> MapEmployeeSessions(
                IEnumerable<ClassSessionDayLink> classSessionDayLinks,
                IEnumerable<ClassSession> classSessions,
                IEnumerable<Class> classes,
                IEnumerable<Subject> subjects)
        {
            var result = from link in classSessionDayLinks
                         join session in classSessions on link.ClassSessionId equals session.Uid
                         join cls in classes on session.ClassId equals cls.Uid
                         join subject in subjects on link.SubjectId equals subject.Uid into subjectGroup
                         from subject in subjectGroup.DefaultIfEmpty()
                         select new EmployeeReportSessionResult(
                             link,
                             cls.Name,
                             subject?.Name
                         );

            return result;
        }
        #endregion
    }

}
