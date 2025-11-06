// <copyright file="StudentReportService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-10-2024</date>
// <summary>Implementation of student reports operation</summary>

using Microsoft.EntityFrameworkCore.Metadata.Internal;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the student dashboard interface
    /// </summary>
    public class StudentReportService : IStudentReportService
    {
        #region 'Initialization'
        /// <summary>
        /// Tenant contaxt Instance 
        /// </summary>
        private readonly ISessionAttendanceService _sessionAttendanceService;
        private readonly IClassStudentLinkService _classStudentLinkService;
        private readonly IStudentService _studentService;
        private readonly IStudentFeeService _studentFeeService;
        private readonly IAssessmentService _assesmentService;
        private readonly IClassService _classService;
        private readonly IUserService _userService;
        private readonly IClassFeeService _classFeeService;
        private readonly IClassFeeStructureService _classFeeStructureService;
        private readonly IAssessmentResultLinkService _assesmentResultLinkService;
        private readonly IAssessmentSubjectLinkService _assesmentSubjectLinkService;
        private readonly IClassShiftLinkService _classShiftLinkService;
        private readonly IShiftService _shiftService;
        private readonly ISectionService _sectionService;
        private readonly IClassSessionService _classSessionService;
        private readonly IClassSessionDayLinkService _classSessionDayLinkService;
        private readonly ICallerService _callerService;
        private readonly IFeeModeService _feeModeService;
        private readonly IFeeTypeService _feeTypeService;
        private readonly ISubjectService _subjectService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the student dahsboard service 
        /// </summary>
        /// <param name="context"></param>
        public StudentReportService(
            ISessionAttendanceService sessionAttendanceService,
            IClassStudentLinkService classStudentLinkService,
            IStudentService studentService,
            IStudentFeeService studentFeeService,
            IClassFeeService classFeeService,
            IAssessmentService assesmentService,
            IClassFeeStructureService classFeeStructureService,
            IClassService classService,
            IUserService userService,
            ISectionService sectionService,
            IShiftService shiftService,
            IClassShiftLinkService classShiftLinkService,
            IAssessmentResultLinkService assesmentResultLinkService,
            IAssessmentSubjectLinkService assesmentSubjectLinkService,
            IClassSessionService classSessionService,
            IClassSessionDayLinkService classSessionDayLinkService,
            ICallerService callerService,
            IFeeModeService feeModeService,
            IFeeTypeService feeTypeService,
            ISubjectService subjectService
            )
        {
            _sessionAttendanceService = sessionAttendanceService;
            _classStudentLinkService = classStudentLinkService;
            _studentService = studentService;
            _studentFeeService = studentFeeService;
            _classFeeService = classFeeService;
            _assesmentService = assesmentService;
            _classFeeStructureService = classFeeStructureService;
            _classService = classService;
            _userService = userService;
            _callerService = callerService;
            _classShiftLinkService = classShiftLinkService;
            _sectionService = sectionService;
            _shiftService = shiftService;
            _assesmentSubjectLinkService = assesmentSubjectLinkService;
            _assesmentResultLinkService = assesmentResultLinkService;
            _classSessionService = classSessionService;
            _classSessionDayLinkService = classSessionDayLinkService;
            _feeModeService = feeModeService;
            _feeTypeService = feeTypeService;
            _subjectService = subjectService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get student attendance
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>List of country</returns>
        public async Task<Response<Result<ClassAttendanceReportResult>>> GetStudentAttendance(StudentReportFilter filter)
        {
    
            if (!filter.StudentId.HasValue)
            {
                throw new InvalidDataException(Message.FilterNotNull);
            }

            List<Class> classes = (await _classService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Student> students = (await _studentService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<ClassShiftLink> shiftLinks = (await _classShiftLinkService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Section> sections = (await _sectionService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<SessionAttendance> attendances = (await _sessionAttendanceService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<ClassSessionDayLink> week = (await _classSessionDayLinkService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<ClassSession> sessions = (await _classSessionService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();

            var report = from attendance in attendances
                         where !filter.StudentId.HasValue || attendance.StudentId == filter.StudentId.Value
                         from classItem in classes
                         where !filter.ClassId.HasValue || classItem.Uid == filter.ClassId.Value
                         where (!filter.FromDate.HasValue || attendance.DateTime.Date >= filter.FromDate.Value.Date) &&
                               (!filter.ToDate.HasValue || attendance.DateTime.Date <= filter.ToDate.Value.Date)
                         join dailysession in week on attendance.SessionId equals dailysession.Uid
                         join session in sessions on dailysession.ClassSessionId equals session.Uid
                         where session.ClassId == classItem.Uid
                         where !filter.EducationYearId.HasValue || session.EducationYearId == filter.EducationYearId.Value
                         where !filter.ClassId.HasValue || session.ClassId == filter.ClassId.Value
                         where !filter.ClassShiftLinkId.HasValue || session.ClassShiftLinkId == filter.ClassShiftLinkId.Value
                         join shiftLink in shiftLinks on session.ClassShiftLinkId equals shiftLink.Uid
                         join section in sections on shiftLink.SectionId equals section.Uid
                         join student in students on attendance.StudentId equals student.Uid
                         select new ClassAttendanceReportResult(attendance, (student.FirstName + " " + student.LastName), student.Email, student.Phone1, 
                         classItem.Name, null, section.Name, student.ProfileUrl, dailysession);
            
            var obj = await GetStudentClassDetail(filter ,0);
            var totalCount = report.Count();
            var data = new Result<ClassAttendanceReportResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: report.AsQueryable().Paging<ClassAttendanceReportResult>(filter)

            )
            { Object = obj };
            return new Response<Result<ClassAttendanceReportResult>>(Status.Succeeded, System.Net.HttpStatusCode.OK, data);
        }

        public async Task<Response<Result<ClassFeeReportReult>>> GetStudentFeeReport(StudentReportFilter filter)
        {

            if (!filter.StudentId.HasValue || !filter.EducationYearId.HasValue)
            {
                throw new InvalidDataException(Message.FilterNotNull);
            }

            Student student = (await _studentService.GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.Uid.Equals(filter.StudentId)).FirstOrDefault()!;
            ClassStudentLink classStudentLink = (await _classStudentLinkService.GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.EducationYearId.Equals(filter.EducationYearId) && c.StudentId.Equals(filter.StudentId)).FirstOrDefault()!;

            if (classStudentLink == null)
            {
                return GetEmptyResponse(student, filter);
            };

            Class studentClass = (await _classService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId) && c.Uid.Equals(classStudentLink.ClassId)).FirstOrDefault()!;
            
            ClassFee classFee = (await _classFeeService.GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.ClassShiftLinkId.Equals(classStudentLink.ClassShiftLinkId)).FirstOrDefault()!;

            if (classFee == null)
            {
                return GetEmptyResponse(student, filter);
            };
            
            ClassShiftLink shiftLink = (await _classShiftLinkService.GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) ).FirstOrDefault()!;
            
            List<StudentFee> studentFeesHistory = (await _studentFeeService.GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.StudentId.Equals(filter.StudentId) && c.EducationYearId.Equals(filter.EducationYearId)).ToList();
            List<ClassFeeStructure> feeStructure = (await _classFeeStructureService.GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.ClassFeeId.Equals(classFee.Uid)).ToList();

            Shift shift = (await _shiftService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId) && c.Uid.Equals(shiftLink.ShiftId)).FirstOrDefault()!;
            Section section = (await _sectionService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId) && c.Uid.Equals(shiftLink.SectionId)).FirstOrDefault()!;

            List<FeeMode> feeModes = (await _feeModeService.GetAllAsync()).ToList();
            List<FeeType> feeTypes = (await _feeTypeService.GetAllAsync()).ToList();

            decimal totalClassFee = feeStructure.Sum(fee => fee.Amount);
            decimal totalPaidFee = studentFeesHistory.Sum(fee => fee.Amount);

            IEnumerable<ClassFeeReportReult> query = from studentFee in studentFeesHistory
                                                      join mode in feeModes on studentFee.FeeModeCode equals mode.Code
                                                      join type in feeTypes on studentFee.FeeTypeCode equals type.Code
                                                      select new ClassFeeReportReult(studentFee, student, studentClass, mode, type, shift, section,
                                                         totalClassFee,
                                                         totalPaidFee
                                                         );

            object obj = new {
                Name = student.FirstName + " " + student.MiddleName + " " + student.LastName,
                Phone = student.Phone1,
                Email = student.Email,
                ProfileUrl = student.ProfileUrl,
                Uid = student.Uid,
                GenderId = student.GenderId,
                Class = studentClass != null ? studentClass.Name : string.Empty,
                Shift = shift != null ? shift.Name : string.Empty,
                Section = section != null ? section.Name : string.Empty,
                TotalFees = totalClassFee,
                TotalPaidFees = totalPaidFee,
                RemainingFees = totalClassFee - totalPaidFee
            };

            int totalCount = query.Count();
            var data = new Result<ClassFeeReportReult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.AsQueryable().Paging<ClassFeeReportReult>(filter)
            )
            { Object = obj };

            return new Response<Result<ClassFeeReportReult>>(Status.Succeeded, System.Net.HttpStatusCode.OK, data);
        }

        public async Task<Response<Result<StudentExamReportResult>>> GetStudentExamReport(StudentReportFilter filter)
        {
            if (!filter.StudentId.HasValue)
            {
                throw new InvalidDataException(Message.FilterNotNull);
            }

            List<Class> classes = (await _classService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Assessment> assesments = (await _assesmentService.GetAllAsync()).Where(a => a.TenantId.Equals(_callerService.TenantId)).ToList();
            List<AssessmentResultLink> assesmentResults = (await _assesmentResultLinkService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<AssessmentSubjectLink> assessmentSubjects = (await _assesmentSubjectLinkService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Student> students = (await _studentService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();
            List<ClassShiftLink> shiftLinks = (await _classShiftLinkService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Section> sections = (await _sectionService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Subject> subjects = (await _subjectService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();

            var query = from classItem in classes
                         where !filter.ClassId.HasValue || classItem.Uid == filter.ClassId.Value
                         join result in assesmentResults on classItem.Uid equals result.ClassId
                         where !filter.StudentId.HasValue || result.StudentId == filter.StudentId.Value
                         where !filter.SubjectId.HasValue || result.SubjectId == filter.SubjectId.Value
                         join subject in assessmentSubjects on result.AssessmentSubjectLinkId equals subject.Uid
                         join assesment in assesments on subject.AssessmentId equals assesment.Uid
                         where !filter.EducationYearId.HasValue || assesment.EducationYearId == filter.EducationYearId.Value
                         where !filter.ClassShiftLinkId.HasValue || assesment.ClassShiftLinkId == filter.ClassShiftLinkId.Value
                         where !filter.AssesmentId.HasValue || assesment.Uid == filter.AssesmentId.Value
                         join shiftLink in shiftLinks on assesment.ClassShiftLinkId equals shiftLink.Uid
                         join section in sections on shiftLink.SectionId equals section.Uid
                         join student in students on filter.StudentId.Value equals student.Uid
                         join sub in subjects on subject.SubjectId equals sub.Uid
                         select new StudentExamReportResult(assesment, result, classItem, subject, section, sub);

            var obj = await GetStudentClassDetail(filter,0);

            var totalCount = query.Count();
            var data = new Result<StudentExamReportResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.AsQueryable().Paging<StudentExamReportResult>(filter)
            )
            { Object = obj };
            return new Response<Result<StudentExamReportResult>>(Status.Succeeded, System.Net.HttpStatusCode.OK, data);
        }

        public async Task<Response> GetStudentTodaysSession(StudentReportFilter filter)
        {

            IQueryable<ClassSession> sessionLinks = await _classSessionService.Where(cs => cs.ClassId.Equals(filter.ClassId) && cs.EducationYearId.Equals(filter.EducationYearId));
            IQueryable<ClassSessionDayLink> dayWiseSessions = (await _classSessionDayLinkService.GetAllAsync()).AsQueryable();

            var report = from sessionLink in sessionLinks
                         join session in dayWiseSessions on sessionLink.Uid equals session.ClassSessionId
                         where session.Day == DateTime.Now.DayOfWeek.ToString()
                         select session;

            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, report);
        }

        #endregion

        #region 'Functions'
        /// <summary>
        /// Get date range from filter
        /// </summary>
        /// <returns>List of country</returns>
        public (DateTime startDate, DateTime endDate) GetDateRange(StudentReportFilter filter)
        {
            DateTime now = DateTime.Now;
            DateTime startDate, endDate;

            switch (filter.FilterType?.ToLower())
            {
                case "weekly":
                    int daysToSubtract = (int)now.DayOfWeek - (int)DayOfWeek.Monday;
                    startDate = now.AddDays(-daysToSubtract).Date;
                    endDate = now;
                    break;
                case "monthly":
                    startDate = new DateTime(now.Year, now.Month, 1);
                    endDate = now;
                    break;
                case "yearly":
                    startDate = new DateTime(now.Year, 1, 1);
                    endDate = now;
                    break;
                case "custom":
                    if (filter.FromDate.HasValue && filter.ToDate.HasValue)
                    {
                        startDate = filter.FromDate.Value;
                        endDate = filter.ToDate.Value;
                    }
                    else
                    {
                        throw new ValidationException(Message.DateNotValid);
                    }
                    break;
                default:
                    throw new ValidationException(Message.InvalidFilterType);
            }

            if (endDate > now)
            {
                endDate = now;
            }

            return (startDate, endDate);
        }

        /// <summary>
        /// This function is use to get last month attendance of session 
        /// </summary>
        /// <returns></returns>
        public async Task<List<SessionAttendance>> GetSessionAttendanceData(Guid studentId)
        {
            return (await _sessionAttendanceService.GetAllAsync()).Where(sa => sa.StudentId == studentId).ToList();

        }

        public async Task<object> GetStudentClassDetail(StudentReportFilter filter,decimal total)
        {
            IQueryable<Student> students = (await _studentService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).AsQueryable();
            Student? studentData = students.Where(s => s.Uid.Equals(filter.StudentId)).FirstOrDefault();
            ClassStudentLink? classStudentLink = (await _classStudentLinkService.GetAllAsync()).Where(cs => cs.TenantId.Equals(_callerService.TenantId)).FirstOrDefault();
            ClassShiftLink? classShiftLink = classStudentLink != null ? (await _classShiftLinkService.GetAllAsync()).Where(cs => cs.TenantId.Equals(_callerService.TenantId)).FirstOrDefault() : null;
            if(studentData == null)
            {
                return null;
            }
            Class? classData = (await _classService.GetByUidAsync(classStudentLink.ClassId)).Entity;
            Shift? shift = (await _shiftService.GetByUidAsync(classShiftLink.ShiftId ?? Guid.Empty)).Entity;
            Section? section = (await _sectionService.GetByUidAsync(classShiftLink.SectionId)).Entity;
            return new
            {
                Name = studentData.FirstName + " " + studentData.MiddleName + " " + studentData.LastName,
                Phone = studentData.Phone1,
                Email = studentData.Email,
                ProfileUrl = studentData.ProfileUrl,
                Uid = studentData.Uid,
                GenderId = studentData.GenderId,
                Class = classData != null ? classData.Name : string.Empty,
                Shift = shift != null ? shift.Name : string.Empty,
                Section = section != null ? section.Name : string.Empty,
                TotalFees = total
            };
        }

        /// <summary>
        /// Return empty report response
        /// </summary>
        /// <param name="student"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        public Response<Result<ClassFeeReportReult>> GetEmptyResponse(Student student, StudentReportFilter filter)
        {
            var studentInfo = new
            {
                Name = $"{student.FirstName} {student.MiddleName} {student.LastName}",
                Phone = student.Phone1,
                student.Email,
                student.ProfileUrl,
                student.Uid,
                student.GenderId
            };

            return new Response<Result<ClassFeeReportReult>>(Status.Yes, System.Net.HttpStatusCode.OK,
                new Result<ClassFeeReportReult>(0, filter.PageSize, filter.Page, [])
                {
                    Object = studentInfo
                });
        }
        #endregion
    }
}
