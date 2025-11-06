// <copyright file="ExamReportService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>1-12-2024</date>
// <summary>Implementation of exam reports operation</summary>

using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Filters;
using School.Data.Responses;
using School.JWT;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the exam dashboard interface
    /// </summary>
    public class ExamReportService : IExamReportService
    {
        #region 'Initialization'
        /// <summary>
        /// Tenant contaxt Instance 
        /// </summary>
        private readonly IAssessmentService _assesmentService;
        private readonly IAssessmentResultLinkService _assesmentResultLinkService;
        private readonly IAssessmentSubjectLinkService _assesmentSubjectLinkService;
        private readonly IStudentService _studentService;
        private readonly IClassService _classService;
        private readonly IUserService _userService;
        private readonly ICallerService _callerService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the exam report service 
        /// </summary>
        /// <param name="context"></param>
        public ExamReportService(
            ISessionAttendanceService sessionAttendanceService,
            IClassStudentLinkService classStudentLinkService,
            IClassStudentService classStudentService,
            IStudentService studentService,
            IClassFeeService classFeeService,
            IClassFeeStructureService classFeeStructureService,
            IAssessmentService assesmentService,
            IAssessmentResultLinkService assesmentResultLinkService,
            IAssessmentSubjectLinkService assesmentSubjectLinkService,
            IStudentFeeService studentFeeService,
            IClassService classService,
            IClassSessionService classSessionService,
            IClassSessionDayLinkService classSessionDayLinkService,
            IUserService userService,
            ICallerService callerService
            )
        {
            _studentService = studentService;
            _classService = classService;
            _assesmentService = assesmentService;
            _assesmentSubjectLinkService = assesmentSubjectLinkService;
            _assesmentResultLinkService = assesmentResultLinkService;
            _userService = userService;
            _callerService = callerService;
        }
        #endregion

        #region 'Get'
        public async Task<Response> GetExamReport(ExamReportFilter filter)
        {
            IQueryable<Class> classes = (await _classService.GetAllAsync()).AsQueryable();
            IQueryable<Student> students = (await _studentService.GetAllAsync()).AsQueryable();
            IQueryable<Assessment> assesments = (await _assesmentService.GetAllAsync()).AsQueryable();
            IQueryable<AssessmentSubjectLink> subjects = (await _assesmentSubjectLinkService.GetAllAsync()).AsQueryable();
            IQueryable<AssessmentResultLink> results = (await _assesmentResultLinkService.GetAllAsync()).AsQueryable();

            var report = from classItem in classes
                         where !filter.ClassId.HasValue || classItem.Uid == filter.ClassId.Value
                         // find exam
                         join assesment in assesments on classItem.Uid equals assesment.ClassId
                         where !filter.EducationYearId.HasValue || assesment.EducationYearId == filter.EducationYearId.Value
                         where !filter.ClassShiftLinkId.HasValue || assesment.ClassShiftLinkId == filter.ClassShiftLinkId.Value
                         where !filter.AssesmentId.HasValue || assesment.Uid == filter.AssesmentId.Value
                         // find result
                         join result in results on assesment.Uid equals result.AssessmentId
                         join subject in subjects on result.AssessmentSubjectLinkId equals subject.Uid
                         where !filter.SubjectId.HasValue || subject.SubjectId == filter.SubjectId.Value
                         join student in students on result.StudentId equals student.Uid
                         select new { Class = classItem, Exam = assesment, Subject = subject, Result = result, Student = student };

            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, report);
        }

        #endregion
    }
}
