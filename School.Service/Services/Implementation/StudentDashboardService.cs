// <copyright file="StudentDashboardService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>19-12-2024</date>
// <summary>Implementation of student dashboard operation</summary>

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Tenant.Service.Services.Interface;
using System.Net;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the student dashboard interface
    /// </summary>
    public class StudentDashboardService : IStudentDashboardService
    {
        #region 'Initialization'
        /// <summary>
        /// Tenant contaxt Instance 
        /// </summary>
        private readonly TenantContext _context;
        private readonly IUserService _userService;
        private readonly IClassStudentLinkService _classStudentLinkService;
        private readonly IAssessmentService _assesmentService;
        private readonly ICallerService _callerService;
        private readonly IClassSubjectService _classSubjectService;
        private readonly IClassSubjectTeacherLinkService _classSubjectTeacherLinkService;
        private readonly IStudentReportService _studentReportService;
        private readonly IEducationYearService _educationYearService;
        private readonly IClassService _classService;
        private readonly IStudentService _studentService;
        private readonly IAssessmentSubjectLinkService _assesmentSubjectLinkService;
        private readonly IAssessmentResultLinkService _assesmentResultLinkService;
        private readonly IClassSessionService _classSessionService;
        private readonly IShiftService _shiftService;
        private readonly ISectionService _sectionService;
        private readonly ISubjectService _subjectService;
        private readonly IClassShiftLinkService _classShiftLinkService;
        private readonly IClassSessionDayLinkService _classSessionDayLinkService;
        private readonly ISessionAttendanceService _sessionAttendanceService;
        private readonly IStudentAttendanceService _studentAttendanceService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student dahsboard service 
        /// </summary>
        /// <param name="context"></param>
        public StudentDashboardService(TenantContext context, ICallerService callerService, IShiftService shiftService,
            IClassShiftLinkService classShiftLinkService, IClassSessionDayLinkService classSessionDayLinkService,
            ISessionAttendanceService sessionAttendanceService, ISectionService sectionService,
            ISubjectService subjectService, IClassService classService, IStudentService studentService,
            IAssessmentSubjectLinkService assessmentSubjectLinkService,
            IAssessmentResultLinkService assessmentResultLinkService,
            IClassSessionService classSessionService, IAssessmentService assessmentService,
            IExamReportService examReportService, IUserService userService,
            IEducationYearService educationYearService, IStudentReportService studentReportService,
            IClassStudentLinkService classStudentLinkService, IAssessmentService assesmentService,
            IClassSubjectService classSubjectService, IClassSubjectTeacherLinkService classSubjectTeacherLinkService,
            IStudentAttendanceService studentAttendanceService)
        {
            _userService = userService;
            _classStudentLinkService = classStudentLinkService;
            _assesmentService = assesmentService;
            _callerService = callerService;
            _classSubjectService = classSubjectService;
            _classSubjectTeacherLinkService = classSubjectTeacherLinkService;
            _studentReportService = studentReportService;
            _educationYearService = educationYearService;
            _classSessionService = classSessionService;
            _classService = classService;
            _studentService = studentService;
            _assesmentSubjectLinkService = assessmentSubjectLinkService;
            _assesmentResultLinkService = assessmentResultLinkService;
            _classSessionService = classSessionService;
            _shiftService = shiftService;
            _sectionService = sectionService;
            _subjectService = subjectService;
            _classShiftLinkService = classShiftLinkService;
            _classSessionDayLinkService = classSessionDayLinkService;
            _sessionAttendanceService = sessionAttendanceService;
            _studentAttendanceService = studentAttendanceService;
            _context = context;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get student attendance detail 
        /// </summary>
        /// <returns>List of country</returns>
        public async Task<Response<StudentAttendanceResult>> GetStudentAttendanceCounts(Guid educationYearId, int month, Guid? studentId)
        {
            Guid userInfoId;
            if (studentId == null)
            {
                userInfoId = (await _userService.GetAllAsync())
                    .Where(u => u.Uid.Equals(_callerService.UserUid)).FirstOrDefault()!.InfoId!;
            }
            else
            {
                userInfoId = studentId.Value;
            }

            EducationYear educationYear = (await _educationYearService.GetByUidAsync(educationYearId))!.Entity!;
            var (startDate, endDate) = GetMonthStartEndDate(educationYear, month);
            endDate = endDate > DateTime.UtcNow.Date ? DateTime.UtcNow.Date : endDate;
            List<StudentAttendance> studentAttendance = (await _studentAttendanceService.GetAllAsync())
                .Where(s => s.InfoId.Equals(userInfoId) &&
                            s.TimeStamp.Date >= startDate &&
                            s.TimeStamp.Date <= endDate)
                .ToList();

            List<AttendanceDetail> attendanceSummary = SetMonthWiseAttendanceData(startDate, endDate, studentAttendance);
            var studentAttendanceResult = new StudentAttendanceResult
            {
                StudentId = userInfoId,
                AttendanceDetails = attendanceSummary.ToList(),
                PresentCount = attendanceSummary.Count(a => a.AttendanceStatus.Equals(AttendanceStatus.Present)),
                AbsentCount = attendanceSummary.Count(a => a.AttendanceStatus.Equals(AttendanceStatus.Absent)),
                LeaveCount = 0,
                Holidays = 0
            };
            return new Response<StudentAttendanceResult>(Status.Succeeded, System.Net.HttpStatusCode.OK, studentAttendanceResult);
        }

        public async Task<Response<StudentSubjectWiseResult>> GetStudentSubjectAttendanceCounts(Guid educationYearId, int monthId)
        {
            int year = DateTime.Now.Year;
            int month = monthId;
            EducationYear? educationYear = (await _educationYearService.GetByUidAsync(educationYearId)).Entity;
            if (educationYear != null && !educationYear.IsDefault)
            {
                year = educationYear.EndDate.Year;
                month = educationYear.StartDate.Month;
            }
            Guid studentId = (await _userService.GetAllAsync())
                .FirstOrDefault(u => u.Uid == _callerService.UserUid)!.InfoId;
            var dayLinks = (await _classSessionDayLinkService.GetAllAsync())
                .Where(s => s.TenantId == _callerService.TenantId).ToList();
            var subjects = (await _subjectService.GetAllAsync())
                .Where(s => s.TenantId == _callerService.TenantId).ToList();
            var classStudentLink = (await _classStudentLinkService.GetAllAsync())
                .FirstOrDefault(s => s.StudentId.Equals(studentId) && s.EducationYearId.Equals(educationYearId));
            var classSubject = (await _classSubjectService.GetAllAsync())
                .FirstOrDefault(s => s.TenantId == _callerService.TenantId && s.EducationYearId.Equals(educationYearId)
                    && s.ClassId.Equals(classStudentLink?.ClassId) && s.ClassShiftLinkId.Equals(classStudentLink.ClassShiftLinkId));
            var subjectLink = (await _classSubjectTeacherLinkService.GetAllAsync())
                .Where(s => s.TenantId == _callerService.TenantId && s.ClassSubjectId.Equals(classSubject?.Uid))
                .ToList();
            var filteredSubjects = subjects
                .Where(subject => subjectLink.Any(link => link.SubjectId == subject.Uid))
                .ToList();

            var attendances = (await _sessionAttendanceService.GetAllAsync())
                .Where(s => s.StudentId == studentId)
                .ToList();

            int daysInMonth = DateTime.DaysInMonth(year, month);
            var allDatesInMonth = Enumerable.Range(1, daysInMonth)
                .Select(day => new DateTime(year, month, day))
                .ToList();
            var groupedBySubject = filteredSubjects.Select(subject =>
            {
                var subjectAttendances = allDatesInMonth.Select(date =>
                {
                    var attendanceRecords = attendances
                        .Join(dayLinks, attendance => attendance.SessionId, day => day.Uid, (attendance, day) => new { attendance, day })
                        .Where(x => x.day.SubjectId == subject.Uid && x.attendance.DateTime.Date == date)
                        .ToList();
                    return new DateWiseAttendance
                    {
                        Date = date,
                        Status = attendanceRecords.Any(x => x.attendance.Attendance == AttendanceStatus.Present)
                            ? (int)AttendanceStatus.Present
                            : (attendanceRecords.Count > 0 ? (int)AttendanceStatus.Absent : (int)AttendanceStatus.Pending)
                    };
                })
                .OrderBy(d => d.Date)
                .ToList();
                return new StudentSubjectWiseAttendanceSummary
                {
                    SubjectName = subject.Name,
                    DateWiseAttendance = subjectAttendances
                };
            })
            .OrderBy(s => s.SubjectName)
            .ToList();
            return new Response<StudentSubjectWiseResult>(Status.Succeeded, HttpStatusCode.OK, new StudentSubjectWiseResult
            {
                StudentSubjectAttandence = groupedBySubject
            });
        }
        public async Task<Response<StudentCountResult>> GetCounts(Guid educationYearId)
        {

            Guid studentId = (await _userService.GetAllAsync()).FirstOrDefault((u) => u.Uid == _callerService.UserUid)!.InfoId;
            Guid? classShiftLinkId = (await _classStudentLinkService.GetAllAsync()).FirstOrDefault((u) => u.StudentId == studentId && u.EducationYearId.Equals(educationYearId))?.ClassShiftLinkId;
            Guid? classSubjectId = (await _classSubjectService.GetAllAsync()).FirstOrDefault((u) => u.ClassShiftLinkId == classShiftLinkId && u.EducationYearId.Equals(educationYearId))?.Uid;
            int examCount = (await _assesmentService.GetAllAsync()).Count((u) => u.ClassShiftLinkId == classShiftLinkId);
            int subjectCount = (await _classSubjectTeacherLinkService.GetAllAsync()).Count((u) => u.ClassSubjectId == classSubjectId);

            StudentCountResult studentCount = new StudentCountResult
            {
                Exam = examCount,
                Subject = subjectCount,
            };
            return new Response<StudentCountResult>(Status.Succeeded, System.Net.HttpStatusCode.OK, studentCount);
        }

        public async Task<Response<Result<ClassFeeReportReult>>> GetStudentFees(Guid educationYearId)

        {
            Guid? studentId = (await _userService.GetAllAsync()).FirstOrDefault((u) => u.Uid == _callerService.UserUid)?.InfoId;
            StudentReportFilter filter = new StudentReportFilter();
            filter.StudentId = studentId;
            filter.EducationYearId = educationYearId;
            filter.Page = 1;
            filter.PageSize = 200;
            return (await _studentReportService.GetStudentFeeReport(filter));
        }

        public async Task<Response<Result<AssessmentResult>>> GetStudentExam(Guid educationYearId)
        {
            Guid? studentId = (await _userService.GetAllAsync()).FirstOrDefault((u) => u.Uid == _callerService.UserUid)?.InfoId;
            ClassStudentLink? classStudentLink = (await _classStudentLinkService.GetAllAsync()).Where(s => s.EducationYearId.Equals(educationYearId) && s.StudentId.Equals(studentId)).FirstOrDefault();
            AssessmentFilter filter = new AssessmentFilter();
            filter.StudentId = studentId;
            filter.EducationYearId = educationYearId;
            filter.ClassShiftLinkId = classStudentLink?.Uid;
            filter.ClassId = classStudentLink?.ClassId;
            filter.Page = 1;
            filter.PageSize = 200;
            var assessments = await _assesmentService.GetListAsync(filter);
            return new Response<Result<AssessmentResult>>(true, System.Net.HttpStatusCode.OK, assessments);
        }

        public async Task<Result<ClassSessionResult>> GetStudentSession(Guid educationYearId)
        {
            Guid? studentId = (await _userService.GetAllAsync())
                .FirstOrDefault((u) => u.Uid == _callerService.UserUid)?.InfoId;
            ClassStudentLink? classStudentLink = (await _classStudentLinkService.GetAllAsync())
                .Where(s => s.EducationYearId.Equals(educationYearId) && s.StudentId.Equals(studentId))
                .FirstOrDefault();
            ClassFilter filter = new ClassFilter();
            filter.StudentId = studentId;
            filter.EducationYearId = educationYearId;
            filter.ClassShiftLinkId = classStudentLink?.ClassShiftLinkId;
            filter.ClassId = classStudentLink?.ClassId;
            filter.Page = 1;
            filter.PageSize = 200;
            filter.Date = DateTime.Now.Date;
            return await _classSessionService.GetListAsync(filter);
        }

        /// <summary>
        /// Get list of exams with result & exam status (completed, upcoming & continue)
        /// </summary>
        /// <param name="examFilter"<StudentExamReportFilter></param>
        /// <returns>List of exams</returns>
        public async Task<Response<Result<StudentExamReportResult>>> GetStudentExamReportWithStatus(StudentExamReportFilter examFilter)
        {
            Guid userInfoId = examFilter.StudentId ?? await _userService.GetInfoId();
            ClassStudentLink classStudentLink = await _classStudentLinkService.FindStudentById(userInfoId, examFilter.EducationYearId);
            StudentReportFilter filter = CreateStudentRepotFilter(classStudentLink);

            var fetchTasks = new Task[]
            {
                _assesmentResultLinkService.GetAllAsync(),
                _assesmentService.GetAllAsync(),
                _assesmentSubjectLinkService.GetAllAsync(),
                _studentService.GetAllAsync(),
                _classService.GetAllAsync(),
                _shiftService.GetAllAsync(),
                _sectionService.GetAllAsync(),
                _subjectService.GetAllAsync()
            };

            await Task.WhenAll(fetchTasks);

            List<AssessmentResultLink> assessmentResults = ((Task<IEnumerable<AssessmentResultLink>>)fetchTasks[0]).Result
                .Where(x => x.TenantId.Equals(_callerService.TenantId)).ToList();

            List<Assessment> assessments = ((Task<IEnumerable<Assessment>>)fetchTasks[1]).Result
                .Where(x => x.TenantId.Equals(_callerService.TenantId)).ToList();

            List<AssessmentSubjectLink> assessmentSubjects = ((Task<IEnumerable<AssessmentSubjectLink>>)fetchTasks[2]).Result
                .Where(x => x.TenantId.Equals(_callerService.TenantId)).ToList();

            List<Student> students = ((Task<IEnumerable<Student>>)fetchTasks[3]).Result
                .Where(x => x.TenantId.Equals(_callerService.TenantId)).ToList();

            List<Class> classes = ((Task<IEnumerable<Class>>)fetchTasks[4]).Result
                .Where(x => x.TenantId.Equals(_callerService.TenantId)).ToList();

            List<Section> sections = ((Task<IEnumerable<Section>>)fetchTasks[6]).Result
                .Where(x => x.TenantId.Equals(_callerService.TenantId)).ToList();

            List<Subject> subjects = ((Task<IEnumerable<Subject>>)fetchTasks[7]).Result
                .Where(x => x.TenantId.Equals(_callerService.TenantId)).ToList();

            List<ClassShiftLink> shiftLinks = _context.ClassShiftLink
                .Where(x => x.TenantId.Equals(_callerService.TenantId)).ToList();

            IEnumerable<StudentExamReportResult> query = 
            from classItem in classes
            where !filter.ClassId.HasValue || classItem.Uid == filter.ClassId.Value
            join assessment in assessments on classItem.Uid equals assessment.ClassId
            where !filter.EducationYearId.HasValue || assessment.EducationYearId == filter.EducationYearId.Value
            where !filter.ClassShiftLinkId.HasValue || assessment.ClassShiftLinkId == filter.ClassShiftLinkId.Value
            where !filter.AssesmentId.HasValue || assessment.Uid == filter.AssesmentId.Value
            where !examFilter.Month.HasValue || assessment.StartDate.Month == examFilter.Month.Value
            join subjectLink in assessmentSubjects on assessment.Uid equals subjectLink.AssessmentId
            join subject in subjects on subjectLink.SubjectId equals subject.Uid
            join result in assessmentResults.Where(r => !filter.StudentId.HasValue || r.StudentId == filter.StudentId.Value)
                on new { AssessmentId = assessment.Uid, SubjectId = subject.Uid }
                equals new { AssessmentId = result.AssessmentId, SubjectId = result.SubjectId } into resultGroup
            from result in resultGroup.DefaultIfEmpty()
            join shiftLink in shiftLinks on assessment.ClassShiftLinkId equals shiftLink.Uid
            join section in sections on shiftLink.SectionId equals section.Uid
            select new StudentExamReportResult(
                assessment,
                result ?? new AssessmentResultLink
                {
                    SubjectId = subject.Uid,
                    AssessmentId = assessment.Uid,
                    ObtainMarks = null
                },
                classItem,
                subjectLink,
                section,
                subject
            );

            var obj = await _studentReportService.GetStudentClassDetail(filter, 0);
            query = query.Any() ? FilterExamData(query, examFilter) : query;
            var totalCount = query.Count();
            var data = new Result<StudentExamReportResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.AsQueryable().Paging<StudentExamReportResult>(filter)
            )
            { Object = obj };
            return new Response<Result<StudentExamReportResult>>(Status.Succeeded, HttpStatusCode.OK, data);
        }
        
        /// <summary>
        /// Set monthly data from month start date to end date with attendance status
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="studentAttendance"></param>
        public List<AttendanceDetail> SetMonthWiseAttendanceData(DateTime startDate, DateTime endDate, List<StudentAttendance> studentAttendance)
        {
            List<AttendanceDetail> attendanceSummary = new List<AttendanceDetail>();
            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var record = studentAttendance.FirstOrDefault(s => s.TimeStamp.Date == date.Date);
                attendanceSummary.Add(new AttendanceDetail
                {
                    Date = date,
                    DayOfWeek = date.DayOfWeek.ToString(),
                    AttendanceStatus = record != null ? AttendanceStatus.Present : AttendanceStatus.Absent
                });
            }
            return attendanceSummary;
        }

        /// <summary>
        /// Get start date and end date based on education year and month
        /// </summary>
        /// <param name="educationYear"></param>
        /// <param name="month"></param>
        private (DateTime startDate, DateTime endDate) GetMonthStartEndDate(EducationYear educationYear, int month)
        {
            int startYear = educationYear.StartDate.Year;
            int endYear = educationYear.EndDate.Year;
            int targetYear = (month >= educationYear.StartDate.Month) ? startYear : endYear;
            DateTime monthStartDate = new DateTime(targetYear, month, 1);
            DateTime monthEndDate = monthStartDate.AddMonths(1).AddDays(-1);
            return (monthStartDate, monthEndDate);
        }
        #endregion

        #region 'Helper functions'
        /// <summary>
        /// Create student report filter to get student data
        /// </summary>
        /// <param name="classStudentLink"></param>
        /// <returns>student report filter</returns>
        public StudentReportFilter CreateStudentRepotFilter(ClassStudentLink classStudentLink)
        {
            return new StudentReportFilter
            {
                ClassId = classStudentLink.ClassId,
                StudentId = classStudentLink.StudentId,
                EducationYearId = classStudentLink.EducationYearId,
                ClassShiftLinkId = classStudentLink?.ClassShiftLinkId,
                Page = 1,
                PageSize = 200
            };
        }

        /// <summary>
        /// filter student report data 
        /// </summary>
        /// <param name="query"></param>
        /// <param name="filter"></param>
        /// <returns>return filterd data</returns>
        public IEnumerable<StudentExamReportResult> FilterExamData(IEnumerable<StudentExamReportResult> query, StudentExamReportFilter filter)
        {
            if (filter.ExamDate != null)
            {
                query = query.Where(s => s.ExamDate.Date.Equals(filter.ExamDate.Value.Date));
            }
            if (filter.ExamStatus != null && filter.ExamStatus != string.Empty)
            {
                query = query.Where(s => s.ExamStatus!.Equals(filter.ExamStatus));
            }
            if (filter.ResultStatus != null && filter.ResultStatus != string.Empty)
            {
                query = query.Where(s => s.ResultStatus!.Equals(filter.ResultStatus));
            }
            return query;
        }
        #endregion
    }
}
