// <copyright file="StudentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Implementation of student operation</summary>

using KW.FaceAuth.Models.Requests;
using KW.FaceAuth.Services.Interface;
using Microsoft.EntityFrameworkCore;
using School.Core.Helper;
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
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{

    /// <summary>
    /// Implementation of the Student Service
    /// </summary>
    public class StudentService : VmService<Student, Student, StudentFilter, Result<Student>>, IStudentService
    {
        #region 'Declaration'
        private readonly DirectoryService _directoryService = new DirectoryService();
        private readonly IUserService _userService;
        private readonly IStudentFamilyInfoService _studentFamilyService;
        private readonly IClassService _classService;
        private readonly IRelationService _relationService;
        private readonly IClassStudentLinkService _classStudentLinkService;
        private readonly IFeeModeService _feeModeService;
        private readonly IFeeTypeService _feeTypeService;
        private readonly IEducationYearService _educationYearService;
        private readonly IClassShiftLinkService _classShiftLinkService;
        private readonly IGenderService _genderService;
        private readonly ISectionService _sectionService;
        private readonly IShiftService _shiftService;
        private readonly IEmployeeService _employeeService;
        private readonly ILocationService _locationService;
        private readonly IVisitorBookService _visitorService;
        private readonly ISchoolBiometricService _schoolBiometricService;
        private readonly ISubjectService _subjectService;
        private readonly IClassSubjectService _classSubjectService;
        private readonly IClassSubjectTeacherLinkService _classSubjectTeacherLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the SchoolService
        /// </summary>
        /// <param name="studentRepository"></param>
        /// <param name="callerService"></param>
        public StudentService(IRepository<Student, TenantContext> studentRepository, ICallerService callerService,
            IUserService userService, IStudentFamilyInfoService studentFamilyService,
            IClassService classService, IRelationService relationService, IClassStudentLinkService classStudentLinkService,
            IFeeModeService feeModeService, IFeeTypeService feeTypeService, IEducationYearService educationYearService,
            IClassShiftLinkService classShiftLinkService, IGenderService genderService, ISectionService sectionService,
            IShiftService shiftService, IEmployeeService employeeService, ILocationService locationService,
            IVisitorBookService visitorService,
            ISchoolBiometricService schoolBiometricService, ISubjectService subjectService,
             IClassSubjectTeacherLinkService classSubjectTeacherLinkService, IClassSubjectService classSubjectService
            )
            : base(studentRepository, callerService)
        {
            _userService = userService;
            _educationYearService = educationYearService;
            _classShiftLinkService = classShiftLinkService;
            _studentFamilyService = studentFamilyService;
            _classService = classService;
            _relationService = relationService;
            _classStudentLinkService = classStudentLinkService;
            _feeModeService = feeModeService;
            _feeTypeService = feeTypeService;
            _genderService = genderService;
            _sectionService = sectionService;
            _shiftService = shiftService;
            _employeeService = employeeService;
            _locationService = locationService;
            _visitorService = visitorService;
            _schoolBiometricService = schoolBiometricService;
            _subjectService = subjectService;
            _classSubjectService = classSubjectService;
            _classSubjectTeacherLinkService = classSubjectTeacherLinkService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the student
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the student matching filter</returns>
        public override async Task<Result<Student>> GetListAsync(StudentFilter filter)
        {
            IQueryable<Student> query = (await GetAll())
                .Filter<Student, StudentFilter>(filter, WhereFilter)
                .Contains<Student>(filter, WhereContains)
                .Sort<Student>(filter);

            var totalCount = await query.CountAsync();
            query = query.Paging<Student>(filter);
            var result = await query
           .Select(student => new Student
           {
               DateOfBirth = student.DateOfBirth,
               Uid = student.Uid,
               FirstName = student.FirstName,
               AdmissionDate = student.AdmissionDate,
               MiddleName = student.MiddleName,
               LastName = student.LastName,
               Phone1 = student.Phone1,
               Email = student.Email,
               ProfileUrl = student.ProfileUrl,
               CurrentAddressLine1 = student.CurrentAddressLine1,
               CurrentPin = student.CurrentPin,
               CurrentCountry = _repository.DbContext.Country.Where(c => c.CountryCode == student.CurrentCountry).Select(c => c.Name).FirstOrDefault() ?? "",
               CurrentState = _repository.DbContext.State.Where(s => s.Code == student.CurrentState).Select(s => s.Name).FirstOrDefault() ?? "",
               CurrentDistrict = _repository.DbContext.District.Where(d => d.Code == student.CurrentDistrict).Select(d => d.Name).FirstOrDefault() ?? "",
               CurrentCity = _repository.DbContext.City.Where(ci => ci.Code == student.CurrentCity).Select(ci => ci.Name).FirstOrDefault() ?? ""
           })
           .ToListAsync();

            return new Result<Student>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: result);
        }


        //This function is use to get all that not linked with class
        public async Task<Response<Result<Student>>> getUnlinkedStudentsWithClass(ClassFilter filter)
        {
            if (filter.EducationYearId == null || !filter.ClassId.HasValue)
            {
                throw new ValidationException(Message.FilterNotNull);
            }

            List<Guid> classes = (await _classService.GetAllAsync()).Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId))!.Select(c => c.Uid)!.ToList();

            List<ClassStudentLink> classStudentLink = (await _classStudentLinkService.GetAllAsync()).Where(sl => !sl.IsDeleted && sl.TenantId.Equals(_callerService.TenantId)
                        && sl.EducationYearId.Equals(filter.EducationYearId) && classes.Contains(sl.ClassId)).ToList();

            List<Guid> classLinkedStudentIds = classStudentLink.Select(cl => cl.StudentId).ToList();

            IQueryable<Student> students = (await GetAllAsync()).AsQueryable().Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId) && !classLinkedStudentIds.Contains(s.Uid)).Contains<Student>(filter, WhereContains);

            var studentResult = new Result<Student>(
               totalCount: students.Count(),
               pageSize: filter.PageSize,
               pageNum: filter.Page,
               results: students.Paging<Student>(filter));

            return new Response<Result<Student>>(Status.Succeeded, System.Net.HttpStatusCode.OK, studentResult);
        }

        /// <summary>
        /// Get all linked students
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task<Response<Result<Student>>> getAllLinkedStudents(ClassFilter filter)
        {
            if (!filter.EducationYearId.HasValue)
            {
                throw new ValidationException(Message.FilterNotNull);
            }

            List<ClassStudentLink> classLinkedStudent = (await _classStudentLinkService.GetAllAsync()).Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId) && s.EducationYearId.Equals(filter.EducationYearId)).ToList();

            if (filter.ClassId.HasValue)
            {
                classLinkedStudent = classLinkedStudent.Where(s => s.ClassId.Equals(filter.ClassId)).ToList();
            }

            if (filter.ClassShiftLinkId.HasValue)
            {
                classLinkedStudent = classLinkedStudent.Where(s => s.ClassShiftLinkId.Equals(filter.ClassShiftLinkId)).ToList();
            }

            List<Guid> classLinkedStudentIds = classLinkedStudent.Select(s => s.StudentId).ToList();
            IQueryable<Student> students = (await GetAllAsync()).AsQueryable().Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId) && classLinkedStudentIds.Contains(s.Uid));

            var studentResult = new Result<Student>(
               totalCount: students.Count(),
               pageSize: filter.PageSize,
               pageNum: filter.Page,
               results: students.Paging<Student>(filter));

            return new Response<Result<Student>>(Status.Succeeded, System.Net.HttpStatusCode.OK, studentResult);
        }

        /// <summary>
        /// Get list of the Idcards based on type
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns> Particular Id card filter</returns>
        public async Task<Response> GetIdCardDetails(Guid id, string type)
        {
            if (string.IsNullOrEmpty(type))
            {
                return new Response(Status.Failed, System.Net.HttpStatusCode.BadRequest, "Type is required.");
            }

            // Handle Employee
            if (type.Equals("employee", StringComparison.OrdinalIgnoreCase))
            {
                return await GetEmployeeIdCardDetails(id);
            }

            // Handle Student
            if (type.Equals("student", StringComparison.OrdinalIgnoreCase))
            {
                return await getStudentIdCardDetails(id);
            }

            // Handle Visitor
            if (type.Equals("visitor", StringComparison.OrdinalIgnoreCase))
            {
                return await GetVisitorIdCardDetails(id);
            }

            return new Response(Status.Failed, System.Net.HttpStatusCode.BadRequest);
        }

        /// <summary>
        /// Get Idcard of the students 
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        public async Task<Response> getStudentIdCardDetails(Guid studentId)
        {
            Student student = (await GetByUidAsync(studentId)).Entity!;
            Country? country = (await _locationService.GetCountries())?.Model?.AsQueryable()?.FirstOrDefault((c) => c.CountryCode.Equals(student.CurrentCountry));
            State? state = (country?.CountryCode != null) ? (await _locationService.GetStatesByCode(country.CountryCode))?.Model?.AsQueryable()?.FirstOrDefault((c) => c.Code.Equals(student.CurrentState)) : null;
            District? district = (country?.CountryCode != null && state?.Code != null) ? (await _locationService.GetDistricts(country.CountryCode, state.Code))?.Model?.AsQueryable()?.FirstOrDefault(c => c.Code.Equals(student.CurrentDistrict)) : null;
            City? city = (country?.CountryCode != null && state?.Code != null && district?.Code != null) ? (await _locationService.GetCities(country.CountryCode, state.Code, district.Code))?.Model?.AsQueryable()?.FirstOrDefault(c => c.Code.Equals(student.CurrentCity)) : null;

            EducationYear? educationYear = (await _educationYearService.GetAllAsync())
                .FirstOrDefault(e => e.IsDefault && e.TenantId.Equals(student.TenantId));

            ClassStudentLink? classStudentLink = (await _classStudentLinkService.GetAllAsync())
                .FirstOrDefault(cs => cs.StudentId.Equals(studentId) && cs.EducationYearId.Equals(educationYear?.Uid));

            Guid? shiftId = classStudentLink?.ClassShiftLinkId != null
                    ? (await _classShiftLinkService.GetAllAsync())
                        .FirstOrDefault(cs => cs.Uid.Equals(classStudentLink.ClassShiftLinkId))?.ShiftId
                    : null;

            Guid? sectionId = classStudentLink?.ClassShiftLinkId != null
                    ? (await _classShiftLinkService.GetAllAsync())
                        .FirstOrDefault(cs => cs.Uid.Equals(classStudentLink.ClassShiftLinkId))?.SectionId
                    : null;

            student.CurrentCountry = country?.Name ?? string.Empty;
            student.CurrentState = state?.Name ?? string.Empty;
            student.CurrentDistrict = district?.Name ?? string.Empty;
            student.CurrentCity = city?.Name ?? string.Empty;

            var studentIdCardDetail = new
            {
                Student = student,
                Class = (classStudentLink != null)
                    ? (await _classService.GetAllAsync())
                        .FirstOrDefault(sc => sc.Uid.Equals(classStudentLink.ClassId))
                    : null,
                Shift = shiftId != null
                    ? (await _shiftService.GetAllAsync())
                        .FirstOrDefault(cs => cs.Uid.Equals(shiftId))?.Name
                    : null,
                Section = sectionId != null
                    ? (await _sectionService.GetAllAsync())
                        .FirstOrDefault(cs => cs.Uid.Equals(sectionId))?.Name
                    : null,
                Gender = student.GenderId != null ? (await _genderService.GetAllAsync()).FirstOrDefault(g => g.Uid.Equals(student.GenderId))!.Name : null

            };
            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, studentIdCardDetail);
        }

        /// <summary>
        /// Get Idcard of the Employee 
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        public async Task<Response> GetEmployeeIdCardDetails(Guid employeeId)
        {
            var employee = (await _employeeService.GetByUidAsync(employeeId)).Entity!;
            Country? country = (await _locationService.GetCountries())?.Model?.AsQueryable()?.FirstOrDefault((c) => c.CountryCode.Equals(employee.CurrentCountry));
            State? state = (country?.CountryCode != null) ? (await _locationService.GetStatesByCode(country.CountryCode))?.Model?.AsQueryable()?.FirstOrDefault((c) => c.Code.Equals(employee.CurrentState)) : null;
            District? district = (country?.CountryCode != null && state?.Code != null) ? (await _locationService.GetDistricts(country.CountryCode, state.Code))?.Model?.AsQueryable()?.FirstOrDefault(c => c.Code.Equals(employee.CurrentDistrict)) : null;
            City? city = (country?.CountryCode != null && state?.Code != null && district?.Code != null) ? (await _locationService.GetCities(country.CountryCode, state.Code, district.Code))?.Model?.AsQueryable()?.FirstOrDefault(c => c.Code.Equals(employee.CurrentCity)) : null;

            employee.CurrentCountry = country?.Name ?? string.Empty;
            employee.CurrentState = state?.Name ?? string.Empty;
            employee.CurrentDistrict = district?.Name ?? string.Empty;
            employee.CurrentCity = city?.Name ?? string.Empty;

            var employeeIdCard = new
            {
                Employee = employee,
                Name = employee.FirstName + "" + employee.MiddleName + "" + employee.LastName,
                Email = employee.WorkEmail,
                BirthDate = employee.DateOfBirth,
                Phone = employee.Phone1,
                Gender = employee.GenderId != Guid.Empty || employee.GenderId != null
                    ? (await _genderService.GetAllAsync()).FirstOrDefault(g => g.Uid.Equals(employee.GenderId))!.Name
                    : null,
                Address = employee.CurrentAddressLine1,
                Country = employee.CurrentCountry,
                State = employee.CurrentState,
                District = employee.CurrentDistrict,
                City = employee.CurrentCity,
            };

            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, employeeIdCard);
        }

        /// <summary>
        /// Get Idcard of the Visitors 
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        public async Task<Response> GetVisitorIdCardDetails(Guid visitorId)
        {
            var visitor = (await _visitorService.GetByUidAsync(visitorId)).Entity!;
            var visitorIdCard = new
            {
                Visitor = visitor,
                Name = visitor.FirstName + visitor.MiddleName + visitor.LastName,
                VisitDate = visitor.Date,
                Phone = visitor.ContactNumber,
                ToMeet = visitor.ToMeet
            };
            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, visitorIdCard);
        }


        /// <summary>
        /// Get All Idcard of the students 
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        public async Task<Response> getAllStudentIdCardDetails(Filter filter)
        {
            EducationYear? educationYear = (await _educationYearService.GetAllAsync())
                 .FirstOrDefault(e => e.IsDefault && e.TenantId.Equals(_callerService.TenantId));

            List<ClassStudentLink> allClassStudentLinks = (await _classStudentLinkService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Class> allClasses = (await _classService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();
            List<ClassShiftLink> allClassShiftLinks = (await _classShiftLinkService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Gender> allGenders = (await _genderService.GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).ToList();
            IQueryable<Student> allStudents = (await GetAllAsync()).AsQueryable().Where(s => s.TenantId.Equals(_callerService.TenantId));
            int totalCount = allStudents.Count();
            List<Student> students = allStudents.Contains<Student>(filter, WhereContains).ToList();

            var studentIdCardDetails = students.Select(student =>
            {
                ClassStudentLink? classStudentLink = allClassStudentLinks
                      .FirstOrDefault(cs => cs.StudentId.Equals(student.Uid) && cs.EducationYearId.Equals(educationYear?.Uid));

                return new
                {
                    Student = student,
                    Class = classStudentLink != null
                        ? allClasses.FirstOrDefault(sc => sc.Uid.Equals(classStudentLink.ClassId))
                        : null,
                    ShiftId = classStudentLink?.ClassShiftLinkId != null
                        ? allClassShiftLinks.FirstOrDefault(cs => cs.Uid.Equals(classStudentLink.ClassShiftLinkId))?.ShiftId
                        : null,
                    SectionId = classStudentLink?.ClassShiftLinkId != null
                        ? allClassShiftLinks.FirstOrDefault(cs => cs.Uid.Equals(classStudentLink.ClassShiftLinkId))?.SectionId
                        : null,
                    Gender = student.GenderId != null
                        ? allGenders.FirstOrDefault(g => g.Uid.Equals(student.GenderId))?.Name
                        : null
                };
            }).AsQueryable();

            var result = new Result<object>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: studentIdCardDetails.Paging<object>(filter));

            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Get all Idcard of the Employees 
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        public async Task<Response> getAllEmployeeIdCardDetails(Filter filter)
        {
            EducationYear? educationYear = (await _educationYearService.GetAllAsync()).FirstOrDefault(e => e.IsDefault && e.TenantId.Equals(_callerService.TenantId));
            List<Gender> allGenders = (await _genderService.GetAllAsync()).Where(g => g.TenantId.Equals(_callerService.TenantId)).ToList();
            IQueryable<Employee> allEmployees = (await _employeeService.GetAllAsync()).AsQueryable().Where(e => e.TenantId.Equals(_callerService.TenantId));
            int totalCount = allEmployees.Count();
            List<Employee> employees = allEmployees.Contains<Employee>(filter, WhereContainsEmployee).ToList();
            var employeeIdCardDetails = employees.Select(employee =>
            {
                return new
                {
                    Employee = employee,
                    Name = employee.FirstName + "" + employee.MiddleName + "" + employee.LastName,
                    Gender = employee.GenderId != null
                        ? allGenders.FirstOrDefault(g => g.Uid.Equals(employee.GenderId))?.Name
                        : null
                };
            }).AsQueryable();
            var result = new Result<object>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: employeeIdCardDetails.Paging<object>(filter));

            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Get All Idcard of the Visitors 
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        public async Task<Response> getAllVisitorIdCardDetails(Filter filter)
        {
            IQueryable<VisitorBook> allVisitors = (await _visitorService.GetAllAsync())
                .AsQueryable()
                .Where(v => v.TenantId.Equals(_callerService.TenantId));

            int totalCount = allVisitors.Count();
            List<VisitorBook> visitors = allVisitors.Contains<VisitorBook>(filter, WhereContainsVisitors).ToList();
            var visitorIdCardDetails = visitors.Select(visitor =>
            {
                return new
                {
                    Visitor = visitor,
                    Name = visitor.FirstName + " " + visitor.MiddleName + " " + visitor.LastName,
                    VisitDate = visitor.Date,
                    Phone = visitor.ContactNumber,
                    ToMeet = visitor.ToMeet
                };
            }).AsQueryable();
            var result = new Result<object>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: visitorIdCardDetails.Paging<object>(filter));
            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, result);
        }


        /// <summary>
        /// Get Student
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Student>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Student.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Student
        /// </summary>
        /// <param name="query">IQueryable<Student></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Student> WhereContains(IQueryable<Student> query, string k)
        {
            return query.Where(x => (
                x.FirstName!.Contains(k) ||
                x.MiddleName!.Contains(k) ||
                x.LastName!.Contains(k) ||
                x.Email!.Contains(k) ||
                x.Phone1!.Contains(k) ||
                x.Phone2!.Contains(k) ||
                x.Phone1!.Contains(k) ||
                x.CurrentAddressLine1!.Contains(k) ||
                x.CurrentAddressLine2!.Contains(k)
            ));
        }

        /// <summary>
        /// Filter Employee
        /// </summary>
        /// <param name="query">IQueryable<Employee></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public IQueryable<Employee> WhereContainsEmployee(IQueryable<Employee> query, string k)
        {
            return query.Where(x => (
                x.FirstName!.Contains(k) ||
                x.MiddleName!.Contains(k) ||
                x.LastName!.Contains(k) ||
                x.WorkEmail!.Contains(k) ||
                x.PersonalEmail!.Contains(k) ||
                x.Phone2!.Contains(k) ||
                x.Phone1!.Contains(k) ||
                x.CurrentAddressLine1!.Contains(k) ||
                x.CurrentAddressLine2!.Contains(k) ||
                x.PermanentAddressLine1!.Contains(k) ||
                x.PermanentAddressLine2!.Contains(k)
            ));
        }

        public IQueryable<VisitorBook> WhereContainsVisitors(IQueryable<VisitorBook> query, string k)
        {
            return query.Where(x => (
                x.FirstName!.Contains(k) || x.LastName!.Contains(k) || x.MiddleName!.Contains(k) || x.Email!.Contains(k) || x.ContactNumber!.Contains(k) || x.Purpose!.Contains(k) || x.ToMeet!.Contains(k)
            ));
        }

        /// <summary>
        /// Filter Student
        /// </summary>
        /// <param name="query">IQueryable<ClassStudent></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<Student> WhereFilter(IQueryable<Student> query, StudentFilter filter)
        {
            if (filter.ClassIds != null && filter.ClassIds.Any())
            {
                var classes = _repository.DbContext.Class.Where(c => filter.ClassIds.Contains(c.Uid) && !c.IsDeleted);

                if (filter.SectionIds != null && filter.SectionIds.Any())
                {
                    classes = classes.Where(c => filter.SectionIds.Contains(c.SectionId));
                }
                if (filter.MediumIds != null && filter.MediumIds.Any())
                {
                    classes = classes.Where(c => filter.MediumIds.Contains(c.MediumId));
                }
                if (filter.DivisionIds != null && filter.DivisionIds.Any())
                {
                    classes = classes.Where(c => filter.DivisionIds.Contains(c.DivisionId));
                }
                if (filter.BoardIds != null && filter.BoardIds.Any())
                {
                    classes = classes.Where(c => filter.BoardIds.Contains(c.BoardId));
                }
                var classIds = classes.Select(c => c.Uid).ToList();
                query = query.Where(s => s.ClassId != null && classIds.Contains(s.ClassId.Value));
            }

            return query;
        }

        /// <summary>
        /// Get student fee detail
        /// </summary>
        /// <param name="filter">IQueryable<ClassStudent></param>
        /// <returns></returns>
        public async Task<Response<Result<StudentFeeResult>>> GetStudentFeeDetail(StudentFeeFilter filter)
        {
            IQueryable<StudentFee> studentFee = _repository.DbContext.StudentFee.Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId)
            && s.StudentId.Equals(filter.StudentId)
            && s.EducationYearId.Equals(filter.EducationYearId));

            int totalCount = studentFee.Count();


            Student student = (await GetByUidAsync(filter.StudentId)).Entity ?? new Student();
            Class classData = (await _classService.GetByUidAsync(filter.ClassId)).Entity ?? new Class();

            IQueryable<FeeMode> queryFeeMode = (await _feeModeService.GetAllAsync()).AsQueryable();
            IQueryable<FeeType> queryFeeType = (await _feeTypeService.GetAllAsync()).AsQueryable();

            var result = (from item in studentFee
                          join m in queryFeeMode on item.FeeModeCode equals m.Code
                          join t in queryFeeType on item.FeeTypeCode equals t.Code
                          select new StudentFeeResult(item, student, classData, m, t));

            return new Response<Result<StudentFeeResult>>(true, System.Net.HttpStatusCode.OK, new Result<StudentFeeResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: result));
        }

        /// <summary>
        /// Retrieves class and section details for a specific student based on their ID.
        /// </summary>
        /// <param name="studentId">The unique identifier of the student.</param>
        /// <returns>containing the class and section details</returns>
        public async Task<Response<Result<StudentClassDetailResult>>> GetStudentClassDetail(Guid studentId)
        {
            var classAsync = _classService.GetAllAsync();
            var classShfitlinkAsync = _classShiftLinkService.GetAllAsync();
            var classStudentLinkAsync = _classStudentLinkService.GetAllAsync();
            var educationYearAsync = _educationYearService.GetAllAsync();
            var sectionAsync = _sectionService.GetAllAsync();

            await Task.WhenAll(classAsync, classShfitlinkAsync, classStudentLinkAsync, educationYearAsync, sectionAsync);

            EducationYear? educationYear = educationYearAsync.Result.FirstOrDefault(e => !e.IsDeleted && e.TenantId.Equals(_callerService.TenantId) && e.IsDefault);

            if(educationYear == null)
            {
               return new Response<Result<StudentClassDetailResult>>(true, System.Net.HttpStatusCode.OK, new Result<StudentClassDetailResult>(new StudentClassDetailResult()));
            }

            ClassStudentLink? classStudentLink = classStudentLinkAsync.Result.FirstOrDefault(c => !c.IsDeleted && c.StudentId.Equals(studentId) && c.EducationYearId.Equals(educationYear!.Uid));

            if(classStudentLink == null)
            {
                return new Response<Result<StudentClassDetailResult>>(true, System.Net.HttpStatusCode.OK, new Result<StudentClassDetailResult>(new StudentClassDetailResult()));
            }

            ClassShiftLink classShiftLink = classShfitlinkAsync.Result.FirstOrDefault(c => !c.IsDeleted && c.Uid.Equals(classStudentLink.ClassShiftLinkId))!;
            
            return new Response<Result<StudentClassDetailResult>>(true, System.Net.HttpStatusCode.OK, new Result<StudentClassDetailResult>(new StudentClassDetailResult()
            {
                Class = classAsync.Result.FirstOrDefault(c => !c.IsDeleted && c.Uid.Equals(classStudentLink.ClassId)) ?? null!,
                Section = sectionAsync.Result.FirstOrDefault(s => !s.IsDeleted && s.Uid.Equals(classShiftLink.SectionId)) ?? null!
            }
            ));
        }

        /// <summary>
        /// Get Students associated subjects list
        /// </summary>
        /// <param name="filter">Filter that contains studentId and educationYearId</param>
        /// <returns>List of Subjects that are linked to student</returns>
        /// <exception cref="InvalidDataException"></exception>
        public async Task<Response<Result<StudentSubjectResult>>> GetStudentSubjects(ClassFilter filter)
        {
            if(!filter.StudentId.HasValue || !filter.EducationYearId.HasValue)
            {
                throw new InvalidDataException(Message.FilterNotNull);
            }

            ClassStudentLink? classStudentLink = (await _classStudentLinkService.GetAllAsync()).Where(c => !c.IsDeleted && c.StudentId.Equals(filter.StudentId!) && c.EducationYearId.Equals(filter.EducationYearId!)).FirstOrDefault();

            if(classStudentLink == null)
            {
                return new Response<Result<StudentSubjectResult>>(true, System.Net.HttpStatusCode.OK, new Result<StudentSubjectResult>(new StudentSubjectResult()));
            }

            ClassSubject? classSubject = (await _classSubjectService.GetAllAsync()).Where(c => !c.IsDeleted && c.ClassShiftLinkId.Equals(classStudentLink.ClassShiftLinkId)).FirstOrDefault();

            if (classSubject == null)
            {
                return new Response<Result<StudentSubjectResult>>(true, System.Net.HttpStatusCode.OK, new Result<StudentSubjectResult>(new StudentSubjectResult()));
            }

            HashSet<Guid> subjectIds = (await _classSubjectTeacherLinkService.GetAllAsync()).Where(c => !c.IsDeleted && c.ClassSubjectId.Equals(classSubject.Uid)).Select(c => c.SubjectId).ToHashSet();

            return new Response<Result<StudentSubjectResult>>(true, System.Net.HttpStatusCode.OK, new Result<StudentSubjectResult>(new StudentSubjectResult()
            {
                Subjects = (await _subjectService.GetAllAsync()).Where(s => !s.IsDeleted && subjectIds.Contains(s.Uid))
            }));
        }

        /// <summary>
        /// Get all students by tenantId
        /// </summary>
        /// <param name="tenantId"></param>
        /// <returns>Return all students by tenanatId</returns>
        public async Task<List<Student>> GetAllStudentsByTenantId(Guid tenantId)
        {
            List<Student> students = (await GetAll()).Where(s => !s.IsDeleted && s.TenantId.Equals(tenantId)).ToList();

            return students;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(Student model)
        {
            base.ValidateAdd(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreAddOperations(Student entity, Student model)
        {
            await base.PreAddOperations(entity, model);
            entity.ProfileUrl = string.Empty;
            if (entity.IsCurrentIsPermanent)
            {
                entity = await SetCurrentAddressAsPermanent(entity);
            }
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(Student entity, Student model)
        {
            await UploadStudentPhoto(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(Student model)
        {
            base.ValidateUpdate(model);

            if (model.Profile != null && !FileHelper.IsImage(model.Profile))
            {
                throw new ValidationException(Message.InvalidFileTypeError);
            }
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Student entity, Student model)
        {
            await base.PreUpdateOperations(entity, model);
            SetProfileUrl(entity, model);
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(Student entity, Student model)
        {
            await UploadStudentPhoto(entity, model);
        }
        #endregion

        #region Private Functions
        /// <summary>
        /// Set current address as permanent address.
        /// When is curent address is permanent address bit is true then set address.
        /// </summary>
        /// <param name="student"><Student></param>
        /// <returns></returns>
        private Task<Student> SetCurrentAddressAsPermanent(Student student)
        {
            student.PermanentAddressLine1 = student.CurrentAddressLine1;
            student.PermanentAddressLine2 = student.CurrentAddressLine2;
            student.PermanentCountry = student.CurrentCountry;
            student.PermanentState = student.CurrentState;
            student.PermanentDistrict = student.CurrentDistrict;
            student.PermanentCity = student.CurrentCity;
            student.PermanentVillage = student.CurrentVillage;
            student.PermanentPin = student.CurrentPin;
            return Task.FromResult(student);
        }

        /// <summary>
        /// Upload student picture
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDataException"></exception>
        private async Task UploadStudentPhoto(Student entity, Student model)
        {
            if (model.Profile == null)
            {
                await Task.CompletedTask;
                return;
            }

            entity.ProfileUrl = await _directoryService.UploadFile(model.Profile, entity.Uid, Files.Profile, Files.StudentProfilePrefix);

            if (string.IsNullOrEmpty(entity.ProfileUrl))
            {
                throw new InvalidDataException(Message.PhotoUploadFailed);
            }

            await UpdateAsync(entity);
            string base64 = await _directoryService.ConvertIFormFileToBase64(model.Profile);
            await SubjectAddForRecognition(base64, entity.Uid);
        }

        /// <summary>
        /// Set profile url when user not upload profile at edit profile 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDataException"></exception>
        private void SetProfileUrl(Student entity, Student model)
        {
            if (model.Profile == null)
            {
                model.ProfileUrl = entity.ProfileUrl;
            }
        }

        /// <summary>
        /// If student created successfuly then add user in user table
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task CreateStudentUserAsync(Student entity)
        {
            User user = new User()
            {
                InfoId = entity.Uid,
                Email = entity.Email!,
                Phone = entity.Phone1,
                Name = $"{entity.FirstName} {(string.IsNullOrWhiteSpace(entity.MiddleName) ? "" : entity.MiddleName + " ")}{entity.LastName}".Trim(),
                InfoCode = RoleCode.Student,
                Role = nameof(Roles.Student)
            };
            await _userService.CreateDefaultUser(user);
        }

        /// Get student detail
        /// </summary>
        /// <param name="studentId"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDataException"></exception>
        public async Task<Response> GetStudentDetail(Guid studentId)
        {
            Student? student = (await GetByUidAsync(studentId)).Entity;
            if (student == null)
            {
                throw new InvalidDataException(Message.SomethingWentWrong);
            }

            EducationYear? educationYear = (await _educationYearService.GetAllAsync())
                .FirstOrDefault(e => e.IsDefault && e.TenantId.Equals(_callerService.TenantId));

            ClassStudentLink? classStudentLink = (await _classStudentLinkService.GetAllAsync())
                .FirstOrDefault(cs => cs.StudentId.Equals(studentId) && cs.EducationYearId.Equals(educationYear?.Uid));
            ClassShiftLink? classShiftLink = classStudentLink != null ? (await _classShiftLinkService.GetByUidAsync(classStudentLink.ClassShiftLinkId)).Entity : null;

            Guid classId = classStudentLink != null ? classStudentLink.ClassId : Guid.Empty;
            Guid sectionId = classShiftLink != null ? classShiftLink.SectionId : Guid.Empty;
            Guid shiftId = classShiftLink != null ? classShiftLink.ShiftId ?? Guid.Empty : Guid.Empty;
            Guid teacherId = classShiftLink != null ? classShiftLink.TeacherId : Guid.Empty;

            Class? classData = (await _classService.GetByUidAsync(classId)).Entity;
            Section? section = (await _sectionService.GetByUidAsync(sectionId)).Entity;
            Shift? shift = (await _shiftService.GetByUidAsync(shiftId)).Entity;
            Employee? employee = (await _employeeService.GetByUidAsync(teacherId)).Entity;

            StudentFamilyInfo familyInfo = (await _studentFamilyService.GetAllAsync()).Where(sf => sf.StudentId.Equals(studentId) && sf.TenantId.Equals(_callerService.TenantId)).ToList().FirstOrDefault()!;
            Relation? relation = familyInfo != null ? (await _relationService.GetByUidAsync(familyInfo.RelationId)).Entity : null;
            StudentDetailResult result = new StudentDetailResult()
            {
                FirstName = student.FirstName,
                LastName = student.LastName,
                MiddleName = student.MiddleName,
                ProfileUrl = student.ProfileUrl,
                UniqueNo = student.UniqueNo,
                DateOfBirth = student.DateOfBirth,
                CurrentAddressLine1 = student.CurrentAddressLine1,
                CurrentAddressLine2 = student.CurrentAddressLine2,
                CurrentCity = student.CurrentCity,
                CurrentCountry = student.CurrentCountry,
                CurrentDistrict = student.CurrentDistrict,
                CurrentState = student.CurrentState,
                CurrentPin = student.CurrentPin,
                Phone1 = student.Phone1,
                ClassName = classData == null ? null : classData.Name,
                GuardianFullName = familyInfo == null ? null : familyInfo.Name,
                Relation = relation == null ? null : relation.Name,
                GuardianContact = familyInfo == null ? null : familyInfo.ContactNumber,
                Section = section != null ? section.Name : null,
                Shift = shift != null ? shift.Name : null,
                Teacher = employee != null ? (string.Join(" ", new[] { employee.FirstName, employee.MiddleName, employee.LastName }
                            .Where(part => !string.IsNullOrWhiteSpace(part)))) : null,
            };

            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Get list of the student by school id - kwiqwork 
        /// </summary>
        /// <param name="filter">Object of the filter</param>
        /// <returns>List of the student matching filter</returns>
        public async Task<Response<Result<Student>>> GetBySchoolId(UserFilter filter)
        {
            if (filter.SchoolId == null)
            {
                throw new ValidationException(Message.SchoolIdNotNull);
            }
            IQueryable<Student> query = (await GetAllAsync()).Where(s => s.TenantId.Equals(filter.SchoolId)).AsQueryable();

            int totalCount = query.Count();
            query = query.Paging<Student>(filter);

            var result = new Result<Student>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.ToList());

            return new Response<Result<Student>>(Status.Succeeded, System.Net.HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Processes an uploaded Excel file and adds student records.
        /// </summary>
        /// <param name="file">Excel file</param>
        /// <returns>Response message</returns>
        public async Task<Response<List<Student>>> ProcessStudentExcelFileAsync(List<StudentExcelInputVm> data)
        {
            int invalidCount = 0;
            var students = new List<Student>();

            if (data.Count() == 0)
            {
                return new Response<List<Student>> { IsSuccess = false, Message = Message.EmptyFile, Model = null };
            }

            var existingStudents = await GetAll().ConfigureAwait(false);
            bool isExistingDataEmpty = !existingStudents.Any();

            foreach (var student in data)
            {
                if (string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName) ||
                    string.IsNullOrWhiteSpace(student.Phone1))
                {
                    invalidCount = invalidCount + 1;
                    continue;
                }

                Student? isExisting = existingStudents.Where(e => e.TenantId.Equals(_callerService.TenantId)).FirstOrDefault(v =>
               v.FirstName == student.FirstName &&
               v.LastName == student.LastName &&
               v.Phone1 == student.Phone1
           );

                if (isExistingDataEmpty || isExisting == null)
                {
                    students.Add(new Student
                    {
                        FirstName = student.FirstName,
                        MiddleName = student.MiddleName,
                        LastName = student.LastName,
                        AdmissionDate = student.AdmissionDate,
                        UniqueNo = Utility.GenerateUniqueIdentifier(16),
                        DateOfBirth = student.DateOfBirth,
                        Email = student.Email,
                        Phone1 = student.Phone1,
                        CreatedBy = _callerService.UserUid,
                        UpdatedBy = _callerService.UserUid,
                        TenantId = _callerService.TenantId
                    });
                }
            }

            if (students.Count > 0)
            {
                await AddStudentsAsync(students);
            }

            string message = invalidCount > 0 ? string.Format(Message.InvalidDataMessage, invalidCount) : Message.AddSuccess;
            var updatedList = await GetAll().ConfigureAwait(false);
            return new Response<List<Student>>
            {
                IsSuccess = true,
                Message = message,
                Model = updatedList.ToList()
            };
        }

        #region 'Add Students'

        /// <summary>
        /// Adds multiple student records to the database.
        /// </summary>
        /// <param name="students">List of students</param>
        public async Task AddStudentsAsync(List<Student> students)
        {
            if (students == null || !students.Any())
                throw new ArgumentException(Message.FileUploadFailed);

            foreach (var student in students)
            {
                await _repository.AddAsync(student);
            }
        }
        #endregion

        #endregion

        #region 'Face Detection Subject'

        /// <summary>
        /// Upload student image for face recognition 
        /// </summary>
        /// <param name="image"></param>
        /// <param name="studentId"></param>
        /// <returns></returns>
        public async Task SubjectAddForRecognition(string image, Guid studentId)
        {
            SubjectAddRequest subject = new SubjectAddRequest()
            {
                file = image
            };

            IFaceSubjectService faceSubjectService = await _schoolBiometricService.GetBiometricConfigWithSubject(studentId.ToString());
            if (faceSubjectService == null)
            {
                return;
            }
            KW.FaceAuth.Models.Results.SubjectAddResult response = await faceSubjectService.AddSubject(subject);
        }
        #endregion


        #region 'Delete'

        /// <summary>
        /// Remove Student login if Student is deleted.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public override async Task<bool> DeleteAsync(Data.Entities.Student entity, Guid id)
        {
            await _repository.DbContext.User.Where(u => u.InfoId.Equals(id)).
                ExecuteUpdateAsync(setters => setters.SetProperty(u => u.IsDeleted, true).SetProperty(u => u.DeletedOn, Utility.GetCurrentDateTime()));

            return await base.DeleteAsync(entity, id);
        }

        #endregion

    }
}