// <copyright file="ClassReportService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>28-11-2024</date>
// <summary>Implementation of student reports operation</summary>

using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the student dashboard interface
    /// </summary>
    public class ClassReportService : IClassReportService
    {
        #region 'Initialization'
        /// <summary>
        /// Tenant contaxt Instance 
        /// </summary>
        private readonly ISessionAttendanceService _sessionAttendanceService;
        private readonly IClassStudentLinkService _classStudentLinkService;
        private readonly IClassStudentService _classStudentService;
        private readonly IClassSessionDayLinkService _classSessionDayLinkService;
        private readonly IClassSessionService _classSessionService;
        private readonly IClassFeeService _classFeeService;
        private readonly IClassFeeStructureService _classFeeStructureService;
        private readonly IStudentFeeService _studentFeeService;
        private readonly IStudentService _studentService;
        private readonly IClassService _classService;
        private readonly IClassShiftLinkService _classShiftLinkService;
        private readonly IShiftService _shiftService;
        private readonly ISectionService _sectionService;
        private readonly IUserService _userService;
        private readonly ICallerService _callerService;
        private readonly IFeeModeService _feeModeService;
        private readonly IFeeTypeService _feeTypeService;
        private readonly IGenderService _genderService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Class report service 
        /// </summary>
        /// <param name="context"></param>
        public ClassReportService(
            ISessionAttendanceService sessionAttendanceService,
            IClassStudentLinkService classStudentLinkService,
            IClassStudentService classStudentService,
            IStudentService studentService,
            IClassFeeService classFeeService,
            IClassFeeStructureService classFeeStructureService,
            IStudentFeeService studentFeeService,
            IClassService classService,
            IClassSessionService classSessionService,
            IClassSessionDayLinkService classSessionDayLinkService,
            ISectionService sectionService,
            IShiftService shiftService,
            IClassShiftLinkService classShiftLinkService,
            IUserService userService,
            ICallerService callerService,
            IFeeModeService feeModeService,
            IFeeTypeService feeTypeService,
            IGenderService genderService
            )
        {
            _sessionAttendanceService = sessionAttendanceService;
            _classStudentLinkService = classStudentLinkService;
            _classStudentService = classStudentService;
            _studentService = studentService;
            _classService = classService;
            _classFeeService = classFeeService;
            _classFeeStructureService = classFeeStructureService;
            _studentFeeService = studentFeeService;
            _classSessionService = classSessionService;
            _classSessionDayLinkService = classSessionDayLinkService;
            _classShiftLinkService = classShiftLinkService;
            _sectionService = sectionService;
            _shiftService = shiftService;
            _userService = userService;
            _callerService = callerService;
            _feeModeService = feeModeService;
            _feeTypeService = feeTypeService;
            _genderService = genderService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get student attendance
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>List of country</returns>
        public async Task<Response<Result<ClassAttendanceReportResult>>> GetClassAttendance(ClassFilter filter)
        {
            if (!filter.Date.HasValue)
            {
                throw new InvalidDataException(Message.FilterNotNull);
            }

            List<Class> classes = (await GetClass()).ToList();
            List<Student> students = (await GetStudents()).ToList();
            List<ClassShiftLink> shiftLinks = (await GetClassShiftLinks()).ToList();
            List<Shift> shifts = (await GetShift()).ToList();
            List<Section> sections = (await GetSections()).ToList();
            List<SessionAttendance> attendances = (await GetSessionAttendance()).ToList();
            List<ClassSessionDayLink> week = (await GetClassSessionDayLinks()).ToList();
            List<ClassSession> sessions = (await GetClassSessions()).ToList();

            IEnumerable<ClassAttendanceReportResult> result = from classItem in classes
                         where !filter.ClassId.HasValue || classItem.Uid == filter.ClassId.Value
                         join attendance in attendances on filter.Date!.Value.Date equals attendance.DateTime.Date
                         join dailysession in week on attendance.SessionId equals dailysession.Uid
                         join session in sessions on dailysession.ClassSessionId equals session.Uid
                         where !filter.StudentId.HasValue || attendance.StudentId == filter.StudentId.Value
                         where session.ClassId == classItem.Uid
                         where !filter.EducationYearId.HasValue || session.EducationYearId == filter.EducationYearId.Value
                         where !filter.ClassShiftLinkId.HasValue || session.ClassShiftLinkId == filter.ClassShiftLinkId.Value
                         join shiftLink in shiftLinks on session.ClassShiftLinkId equals shiftLink.Uid
                         join section in sections on shiftLink.SectionId equals section.Uid
                         join student in students on attendance.StudentId equals student.Uid
                         select new ClassAttendanceReportResult(attendance, (student.FirstName + " "+ student.LastName), student.Email, student.Phone1, 
                         classItem.Name, null, section.Name, student!.ProfileUrl, null);

            var groupedResult = (await GroupByStudentAttendance(result)).AsQueryable();

            var totalCount = groupedResult.Count();
            var data = new Result<ClassAttendanceReportResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                groupedResult.AsQueryable().Paging<ClassAttendanceReportResult>(filter)
            );
            
            return new Response<Result<ClassAttendanceReportResult>>(Status.Succeeded, System.Net.HttpStatusCode.OK, data);
        }

        public async Task<Response<Result<ClassFeeReportReult>>> GetClassFee(ClassFilter filter)
        {
            DateTime? startDate = CheckDefaultDate(filter.StartDate) ? null : filter.StartDate;
            DateTime? endDate = CheckDefaultDate(filter.EndDate) ? null : filter.EndDate;

            List<StudentFee> studentFee = (await _studentFeeService.GetAllAsync()).Where(f => f.TenantId == _callerService.TenantId && f.EducationYearId.Equals(filter.EducationYearId)).ToList();
            List<ClassFee> classFees = (await _classFeeService.GetAllAsync()).Where(cf => cf.TenantId == _callerService.TenantId && cf.EducationYearId.Equals(filter.EducationYearId)).ToList();
            List<ClassFeeStructure> feeStructures = (await _classFeeStructureService.GetAllAsync()).Where(fs => fs.TenantId == _callerService.TenantId && fs.IsActive).ToList();
            List<ClassStudentLink> classStudentLinks = (await _classStudentLinkService.GetAllAsync()).Where(fs => fs.TenantId == _callerService.TenantId).ToList();
            decimal classTotalFee = 0;
            
            if (filter.ClassId.HasValue)
            {
                studentFee = studentFee.Where(s => s.ClassId.Equals(filter.ClassId)).ToList();
                classFees = classFees.Where(f => f.ClassId.Equals(filter.ClassId)).ToList();
                classStudentLinks = classStudentLinks.Where(s => s.ClassId.Equals(filter.ClassId)).ToList();
            }
            if (filter.ClassShiftLinkId.HasValue)
            {
                studentFee = studentFee.Where(s => s.ClassShiftLinkId.Equals(filter.ClassShiftLinkId)).ToList();
                classFees = classFees.Where(f => f.ClassShiftLinkId.Equals(filter.ClassShiftLinkId)).ToList();
                classStudentLinks = classStudentLinks.Where(s => s.ClassShiftLinkId.Equals(filter.ClassShiftLinkId)).ToList();
            }
           
            List<Guid> shitWiseGroup = classStudentLinks.GroupBy(s => s.ClassShiftLinkId).Select(sl => sl.Key).ToList();
            foreach (var item in shitWiseGroup)
            {
                List<ClassStudentLink> shiftWiseStudentList = classStudentLinks.Where(s => s.ClassShiftLinkId.Equals(item)).ToList();
                List<ClassFee> classFeesShiftWise = classFees.Where(f => f.ClassShiftLinkId.Equals(item)).ToList();
                List<Guid> feeIds = classFeesShiftWise.Select(s => s.Uid).ToList();
                if (feeIds.Any())
                {
                    List<ClassFeeStructure> feeStructurData = feeStructures.Where(s => feeIds.Contains(s.ClassFeeId)).ToList();
                    classTotalFee = classTotalFee + (shiftWiseStudentList.Count() * feeStructurData.Sum(s => s.Amount));
                } 
            }
            if (filter.StudentId.HasValue)
            {
                studentFee = studentFee.Where(s => s.StudentId.Equals(filter.StudentId)).ToList();
            }
            if (startDate != null && endDate != null)
            {
                studentFee = studentFee.Where(s => startDate <= s.FeeDate.Date && endDate >= s.FeeDate.Date).ToList();
            }
            List<Class> classes = (await _classService.GetAllAsync()).Where(c => c.TenantId == _callerService.TenantId).ToList();
            List<Student> students = (await _studentService.GetAllAsync()).Where(s => s.TenantId == _callerService.TenantId).ToList();
            List<ClassShiftLink> shiftLinks = (await _classShiftLinkService.GetAllAsync()).Where(sl => sl.TenantId == _callerService.TenantId).ToList();
            List<Section> sections = (await _sectionService.GetAllAsync()).Where(sec => sec.TenantId == _callerService.TenantId).ToList();
            List<FeeMode> feeModes = (await _feeModeService.GetAllAsync()).ToList();
            List<FeeType> feeTypes = (await _feeTypeService.GetAllAsync()).ToList();

            var query = from fee in studentFee
                        join s in students on fee.StudentId equals s.Uid
                        join classItem in classes on fee.ClassId equals classItem.Uid
                        join mode in feeModes on fee.FeeModeCode equals mode.Code
                        join type in feeTypes on fee.FeeTypeCode equals type.Code
                        join link in shiftLinks on fee.ClassShiftLinkId equals link.Uid
                        join section in sections on link.SectionId equals section.Uid
                        select new ClassFeeReportReult(fee, s, classItem, mode, type, null, section, classTotalFee, 0);
                         
            var totalCount = query.Count();
            var data = new Result<ClassFeeReportReult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.AsQueryable().Paging<ClassFeeReportReult>(filter)
            )
            { Object = new
            {
                ClassTotalFee = classTotalFee,
                ClassPaidFee = studentFee.Sum(s => s.Amount)
        } };

            return new Response<Result<ClassFeeReportReult>>(Status.Succeeded, System.Net.HttpStatusCode.OK, data);
        }

        public async Task<Response<Result<ClassStudentReportResult>>> GetClassStudent(ClassFilter filter)
        {
            DateTime? StartDate = CheckDefaultDate(filter.StartDate) ? null : filter.StartDate;
            DateTime? EndDate = CheckDefaultDate(filter.EndDate) ? null : filter.EndDate;

            List<Class> classes = (await GetClass()).ToList();
            List<Student> allStudents = (await GetStudents()).ToList();
            List<ClassStudent> classStudents = (await GetClassStudents()).ToList();
            List<ClassStudentLink> classStudentsLink = (await GetClassStudentLinks()).ToList();
            List<Student> students = (await GetStudents()).ToList();
            List<ClassShiftLink> shiftLinks = (await GetClassShiftLinks()).ToList();
            List<Section> sections = (await GetSections()).ToList();
            List<Gender> genders = (await _genderService.GetAllAsync()).ToList();

            var result = from classItem in classes
                         where !filter.ClassId.HasValue || classItem.Uid == filter.ClassId.Value
                         join student in classStudents on classItem.Uid equals student.ClassId
                         where !filter.EducationYearId.HasValue || student.EducationYearId == filter.EducationYearId.Value
                         where !filter.ClassShiftLinkId.HasValue || student.ClassShiftLinkId == filter.ClassShiftLinkId.Value
                         join linkedStudent in classStudentsLink on student.Uid equals linkedStudent.ClassStudentId
                         where !filter.StudentId.HasValue || linkedStudent.StudentId == filter.StudentId.Value
                         join studentDetail in allStudents on linkedStudent.StudentId equals studentDetail.Uid
                         where (!StartDate.HasValue || StartDate <= studentDetail.AdmissionDate.Date) && (!EndDate.HasValue || EndDate >= studentDetail.AdmissionDate.Date)
                         join shiftLink in shiftLinks on student.ClassShiftLinkId equals shiftLink.Uid
                         join section in sections on shiftLink.SectionId equals section.Uid
                         select new ClassStudentReportResult(linkedStudent, studentDetail, classItem, null, section);

            var totalCount = result.Count();
            var data = new Result<ClassStudentReportResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: result.AsQueryable().Paging<ClassStudentReportResult>(filter)
            );
            return new Response<Result<ClassStudentReportResult>>(Status.Succeeded, System.Net.HttpStatusCode.OK, data);
        }

        public bool CheckDefaultDate(DateTime date)
        {
            if (date == DateTime.MinValue)
            {
                return true;
            }
            return false;
        }

        public async Task<List<Class>> GetClass()
        {
            return (await _classService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
        }

        public async Task<List<Student>> GetStudents()
        {
            return (await _studentService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
        }

        public async Task<List<ClassShiftLink>> GetClassShiftLinks()
        {
            return (await _classShiftLinkService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
        }

        public async Task<List<Shift>> GetShift()
        {
            return (await _shiftService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
        }

        public async Task<List<Section>> GetSections()
        {
            return (await _sectionService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
        }

        public async Task<List<SessionAttendance>> GetSessionAttendance()
        {
            return (await _sessionAttendanceService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
        }

        public async Task<List<ClassSessionDayLink>> GetClassSessionDayLinks()
        {
            return (await _classSessionDayLinkService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
        }

        public async Task<List<ClassSession>> GetClassSessions()
        {
            return (await _classSessionService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
        }


        public async Task<List<ClassAttendanceReportResult>> GroupByStudentAttendance(IEnumerable<ClassAttendanceReportResult> result)
        {
            var groupedResult = result.GroupBy(r => r.StudentId)
            .Select(g =>
            {
                var attended = g.Any(r => r.Attendance == AttendanceStatus.Present);

                var firstRecord = g.First();

                return new ClassAttendanceReportResult(
                    new SessionAttendance
                    {
                        DateTime = firstRecord.DateTime,
                        SessionId = firstRecord.SessionId,
                        TeacherId = firstRecord.TeacherId,
                        StudentId = firstRecord.StudentId,
                        Attendance = attended ? AttendanceStatus.Present : AttendanceStatus.Absent,
                        Uid = firstRecord.Uid,
                        TenantId = firstRecord.TenantId,
                        CreatedBy = firstRecord.CreatedBy,
                        CreatedOn = firstRecord.CreatedOn,
                        UpdatedBy = firstRecord.UpdatedBy,
                        UpdatedOn = firstRecord.UpdatedOn,
                        IsActive = firstRecord.IsActive
                    },
                    firstRecord.Student,
                    firstRecord.Email,
                    firstRecord.Phone,
                    firstRecord.Class,
                    firstRecord.Shift,
                    firstRecord.Section,
                    firstRecord.ProfileUrl,
                    null
                );
            })
            .ToList();

            return groupedResult;
        }

        public async Task<List<ClassStudent>> GetClassStudents()
        {
            return (await _classStudentService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
        }
        public async Task<List<ClassStudentLink>> GetClassStudentLinks()
        {
            return (await _classStudentLinkService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
        }
        #endregion

    }
}
