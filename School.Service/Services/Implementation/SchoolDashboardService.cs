// <copyright file="SchoolDashboardService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>17-09-2024</date>
// <summary>Implementation of school dashboard</summary>

using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Helpers;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.Net;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the school dashboard interface
    /// </summary>
    public class SchoolDashboardService : ISchoolDashboardService
    {
        #region 'Initialization'
        /// <summary>
        /// Tenant contaxt Instance 
        /// </summary>
        private readonly IStudentService _studentService;
        private readonly IEmployeeService _employeeService;
        private readonly IClassService _classService;
        private readonly IAssessmentService _assessmentService;
        private readonly ICallerService _callerService;
        private readonly IUserService _userService;
        private readonly IEmployeeAttendanceService _employeeAttendanceService;
        private readonly ISchoolService _schoolService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the school dahsboard service 
        /// </summary>
        /// <param name="context"></param>
        public SchoolDashboardService(ICallerService callerService, IStudentService studentService, IEmployeeService employeeService,
            IClassService classService, IAssessmentService assessmentService, IUserService userService, IEmployeeAttendanceService employeeAttendanceService, ISchoolService schoolService)
        {
            _studentService = studentService;
            _employeeService = employeeService;
            _classService = classService;
            _callerService = callerService;
            _assessmentService = assessmentService;
            _userService = userService;
            _employeeAttendanceService = employeeAttendanceService;
            _schoolService = schoolService;
        }

        #endregion

        #region 'Get'
        /// <summary>
        /// Get school dashboard count
        /// </summary>
        /// <returns>counts</returns>
        public async Task<Response<SchoolDashboardCount>> GetDashboardCount()
        {
            //To do get data using common tenantId
            IQueryable<School.Data.Entities.School> schools = (await _schoolService.GetAllAsync()).AsQueryable().Where(s => !s.IsDeleted);
            User user = (await _userService.GetAllAsync()).Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId) && s.Uid.Equals(_callerService.UserUid)).FirstOrDefault()!;
            List<Guid> guids = schools.Select(s => s.Uid).ToList();
            IQueryable<Student> students = (await _studentService.GetAllAsync()).AsQueryable().Where(s => !s.IsDeleted && guids.Contains(s.TenantId));
            IQueryable<Employee> employee = (await _employeeService.GetAllAsync()).AsQueryable().Where(s => !s.IsDeleted && guids.Contains(s.TenantId));
            IQueryable<Class> classData = (await _classService.GetAllAsync()).AsQueryable().Where(s => !s.IsDeleted && guids.Contains(s.TenantId));
            IQueryable<Assessment> assessments = (await _assessmentService.GetAllAsync()).AsQueryable().Where(s => !s.IsDeleted && guids.Contains(s.TenantId));
            int reportingCount = 1;
            if (nameof(Roles.Kwiq) != _callerService.Role)
            {
                students = students.Where(s => s.TenantId.Equals(_callerService.TenantId));
                employee = employee.Where(s => s.TenantId.Equals(_callerService.TenantId));
                classData = classData.Where(s => s.TenantId.Equals(_callerService.TenantId));
                assessments = assessments.Where(s => s.TenantId.Equals(_callerService.TenantId));
            }
            if (nameof(Roles.Teacher) == _callerService.Role)
            {
                reportingCount = employee.Where(e => e.ReportingTo.Equals(user.InfoId)).Count();
            }
            SchoolDashboardCount schoolCount = new SchoolDashboardCount
            {
                Student = students.Count(),
                Employee = employee.Count(),
                Class = classData.Count(),
                Assessments = assessments.Count(),
                School = schools.Count(),
                ReportingCount = reportingCount
            };

            return new Response<SchoolDashboardCount>(Status.Succeeded, System.Net.HttpStatusCode.OK, schoolCount);
        }

        /// <summary>
        /// Get school dashboard count
        /// </summary>
        /// <param name="month"
        /// <returns>counts</returns>
        public async Task<Response> GetEmployeeAttendanceCounts(int month)
        {
            var currentYear = DateTime.Now.Year;
            var currentDate = DateTime.Now.Date;
            var daysInMonth = DateTime.DaysInMonth(currentYear, month);

            var attendancesList = (await _employeeAttendanceService.GetAllAsync())
                .Where(s => s.TenantId.Equals(_callerService.TenantId))
                .GroupBy(a => new { a.EmployeeId, Date = a.TimeStamp.Date })
                .Select(g => g.First())
                .ToList();
            var employees = (await _employeeService.GetAllAsync())
                .Where(s => s.TenantId.Equals(_callerService.TenantId))
                .ToList();
            var groupedResult = employees.Select(employee =>
            {
                var fullMonthDates = Enumerable.Range(1, daysInMonth)
                    .Select(day => new DateTime(currentYear, month, day));
                var employeeAttendances = attendancesList
                    .Where(a => a.EmployeeId == employee.Uid)
                    .GroupBy(a => a.TimeStamp.Date)
                    .ToDictionary(
                        g => g.Key,
                        g => 1
                    );
                var attendanceData = fullMonthDates.Select(date => new
                {
                    Date = date,
                    Status = employeeAttendances.ContainsKey(date)
                        ? 1
                        : date < currentDate
                            ? 0
                            : 2
                }).ToList();
                return new
                {
                    Name = employee.FirstName + " " + employee.LastName,
                    EmployeeId = employee.Uid,
                    Attendance = attendanceData
                };
            }).ToList();
            return new Response(Status.Succeeded, HttpStatusCode.OK, groupedResult);
        }

        /// <summary>
        /// Get Employee Attendance count
        /// <paramref name="month"/>
        /// </summary>
        /// <returns>counts</returns>
        public async Task<Response> GetEmployeeMonthlyAttendance(int month)
        {
            var currentYear = DateTime.Now.Year;
            var currentDate = DateTime.Now.Date;
            var daysInMonth = DateTime.DaysInMonth(currentYear, month);
            var employees = (await _userService.GetAllAsync())
                .Where(e => e.TenantId.Equals(_callerService.TenantId))
                .ToList();
            User? user = employees.FirstOrDefault(e => e.Uid.Equals(_callerService.UserUid));
            Guid employeeId = user != null ? (user.InfoId) : Guid.Empty;
            var employee = (await _employeeService.GetAllAsync()).FirstOrDefault(e => e.Uid.Equals(employeeId));

            if (employee == null)
            {
                return new Response(Status.Failed, HttpStatusCode.NotFound, Message.NotFound);
            }

            var attendancesList = await _employeeAttendanceService.GetAttendanceByEmployeeId(employee.Uid);

            var employeeAttendances = attendancesList
                .GroupBy(a => a.TimeStamp.Date)
                .ToDictionary(g => g.Key, g => 1);

            var attendanceData = Utility.GetFullMonthDate(month, currentYear).Select(date => new
            {
                Date = date,
                Status = employeeAttendances.ContainsKey(date)
                    ? 1
                    : date < currentDate
                        ? 0
                        : 2
            }).ToList();

            var result = new
            {
                Name = employee.FirstName + " " + employee.LastName,
                EmployeeId = employee.Uid,
                Attendance = attendanceData
            };

            return new Response(Status.Succeeded, HttpStatusCode.OK, result);
        }
        #endregion
    }

}
