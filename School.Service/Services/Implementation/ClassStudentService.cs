// <copyright file="ClassStudentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-07-2024</date>
// <summary>Implementation of class student operation</summary>

using Microsoft.EntityFrameworkCore;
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
using System.Net;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Class Student Service
    /// </summary>
    public class ClassStudentService : VmService<ClassStudent, ClassStudentVm, ClassFilter, Result<ClassStudentResult>>, IClassStudentService
    {
        #region 'Declaration'
        private readonly IClassStudentLinkService _classStudentLinkService;
        private readonly IStudentService _studentService;
        private readonly IClassService _classService;
        private readonly IEducationYearService _educationYearService;
        private readonly IShiftService _shiftService;
        private readonly ISectionService _sectionService;
        private readonly IUserService _userService;
        private readonly IClassShiftLinkService _classShiftLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassStudentService
        /// </summary>
        /// <param name="classStudentRepository"></param>
        /// <param name="callerService"></param>
        public ClassStudentService(
            IRepository<ClassStudent, TenantContext> classStudentRepository,
            IClassService classService,
            ICallerService callerService,
            IClassStudentLinkService classStudentLinkService,
            IStudentService studentService,
            IEducationYearService educationYearService,
            IShiftService shiftService,
            ISectionService sectionService,
            IUserService userService,
            IClassShiftLinkService classShiftLinkService
        ) : base(classStudentRepository, callerService)
        {
            _classStudentLinkService = classStudentLinkService;
            _studentService = studentService;
            _classService = classService;
            _educationYearService = educationYearService;
            _sectionService = sectionService;
            _shiftService = shiftService;
            _userService = userService;
            _classShiftLinkService = classShiftLinkService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class student
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class student matching filter</returns>
        public override async Task<Result<ClassStudentResult>> GetListAsync(ClassFilter filter)
        {

            IQueryable<ClassStudent> query = (await GetAll())
                                                .Filter<ClassStudent, ClassFilter>(filter, WhereFilter)
                                                .Sort<ClassStudent>(filter);

            List<Guid> classStudentIds = query.Select(q => q.Uid).ToList();

            IQueryable<Student> students = (await _studentService.GetAllAsync()).AsQueryable().Where(s => !s.IsDeleted && s.TenantId.Equals(_callerService.TenantId));
            IQueryable<ClassStudentLink> classStudentLinks = (await _classStudentLinkService.GetAllAsync()).AsQueryable().Where((cs) => !cs.IsDeleted && classStudentIds.Contains(cs.ClassStudentId));

            if (filter.Query != null)
            {
                students = students.Where(s => s.FirstName!.Contains(filter.Query) ||
                                                       s.MiddleName!.Contains(filter.Query) ||
                                                       s.LastName!.Contains(filter.Query) ||
                                                       (s.Email !=null && s.Email.Contains(filter.Query)) ||
                                                       (s.Phone1 != null && s.Phone1.Contains(filter.Query)));

                List<Guid> studentIds = students.Select(s => s.Uid).ToList();
                classStudentLinks = classStudentLinks.Where(cs => studentIds.Contains(cs.StudentId));
            }

            int totalCount = classStudentLinks.Count();

            classStudentLinks = classStudentLinks.Paging<ClassStudentLink>(filter);

            IQueryable<ClassShiftLink> classShiftLinks = (await _classShiftLinkService.GetAllAsync()).AsQueryable().Where(cs => !cs.IsDeleted && cs.TenantId.Equals(_callerService.TenantId));

            IQueryable<ClassStudentLinkResult> classStudentLinksWithName = from link in classStudentLinks
                                                                           join student in students on link.StudentId equals student.Uid
                                                                           join classShift in classShiftLinks on link.ClassShiftLinkId equals classShift.Uid
                                                                           select new ClassStudentLinkResult(link, student, classShift.ShiftId, classShift.SectionId);

            var classStudentLinksWithNameList = classStudentLinksWithName.ToList();
            IQueryable<ClassStudentResult> studentResult = query.AsEnumerable().Select(item => new ClassStudentResult(item)
            {
                Students = classStudentLinksWithNameList.Where(cs => cs.ClassStudentId == item.Uid).ToList()
            }).AsQueryable();

            return new Result<ClassStudentResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: studentResult);
        }

        /// <summary>
        /// Get Class Student
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassStudent>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassStudent.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Student
        /// </summary>
        /// <param name="query">IQueryable<ClassStudent></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassStudent> WhereContains(IQueryable<ClassStudent> query, string k)
        {
            return query.Where(x => (
                x.ClassId.ToString()!.Contains(k)
            ));
        }

        /// <summary>
        /// Filter Class Student
        /// </summary>
        /// <param name="query">IQueryable<ClassStudent></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<ClassStudent> WhereFilter(IQueryable<ClassStudent> query, ClassFilter filter)
        {
            if (filter.EducationYearId.HasValue)
            {
                query = query.Where(cs => cs.EducationYearId.Equals(filter.EducationYearId));
            }

            if (filter.ClassId.HasValue)
            {
                query = query.Where(cs => cs.ClassId.Equals(filter.ClassId));
            }

            if (filter.ClassShiftLinkId.HasValue)
            {
                query = query.Where(cs => cs.ClassShiftLinkId.Equals(filter.ClassShiftLinkId));
            }

            return query;
        }


        /// <summary>
        /// gets specific user and returns all possible class detail linking user
        /// implemenation for student user
        /// </summary>
        /// <returns>Returns all associated classes to specified user </returns>
        public async Task<Response<IQueryable<ClassDetailResult>>> GetAssociatedClassDetails()
        {
            IQueryable<User> users = (await _userService.GetAllAsync()).AsQueryable();
            IQueryable<Student> students = (await _studentService.GetAllAsync()).AsQueryable();
            IQueryable<Class> classes = (await _classService.GetAllAsync()).AsQueryable();
            IQueryable<EducationYear> educationYears = (await _educationYearService.GetAllAsync()).AsQueryable();
            IQueryable<ClassShiftLink> classShiftLinks = (await _classShiftLinkService.GetAllAsync()).AsQueryable();
            IQueryable<Shift> shifts = (await _shiftService.GetAllAsync()).AsQueryable();
            IQueryable<Section> sections = (await _sectionService.GetAllAsync()).AsQueryable();
            IQueryable<ClassStudentLink> classStudentLinks = (await _classStudentLinkService.GetAllAsync()).AsQueryable();

            var result = from user in users
                         where user.Uid == _callerService.UserUid && user.InfoCode == RoleCode.Student
                         join student in students on user.InfoId equals student.Uid
                         from classItem in classes
                         from year in educationYears
                         from shiftLink in classShiftLinks
                         join classLink in await GetAll() on classItem.Uid equals classLink.ClassId
                         where classLink.EducationYearId == year.Uid
                         where classLink.ClassShiftLinkId == shiftLink.Uid
                         join studentLink in classStudentLinks on classLink.Uid equals studentLink.ClassStudentId
                         where studentLink.StudentId == user.InfoId
                         join shift in shifts on shiftLink.ShiftId equals shift.Uid
                         join section in sections on shiftLink.SectionId equals section.Uid
                         select new ClassDetailResult()
                         {
                             Class = classItem,
                             EducationYear = year,
                             Shift = shift,
                             Section = section,
                             ClassShiftLink = shiftLink,
                             Student = student
                         };

            return new Response<IQueryable<ClassDetailResult>>(true, HttpStatusCode.OK, result);
        }

        #endregion

        #region 'Add'
        /// <summary>
        /// Create new entity record
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<ClassStudentResult>> AddAsync(ClassStudentVm model)
        {
            base.ValidateAdd(model);
            ClassStudent classStudent = CheckForDuplicateClassStudentAsync(model).GetAwaiter().GetResult();
            if (classStudent == null)
            {
                ClassStudent entity = ToEntity(model);
                entity.TenantId = _callerService.TenantId;
                classStudent = await _repository.AddAsync(entity);
            }
            await UpsertClassStudentServices(classStudent, model);
            return ToEntityResult(classStudent);
        }

        #endregion

        #region 'Update'
        /// <summary>
        /// Post Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(ClassStudent entity, ClassStudentVm model)
        {
            await UpsertClassStudentServices(entity, model);
        }

        /// <summary>
        /// Pre Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(ClassStudent entity, ClassStudentVm model)
        {
            await CheckClassStudentAvailableAsync(model);
            await Task.CompletedTask;
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add class student services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UpsertClassStudentServices(ClassStudent entity, ClassStudentVm model)
        {
            if (model.Students == null || !model.Students.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await ClassStudentServiceToBeAdded(entity, model);
            await ClassStudentServiceToBeUpdated(entity, model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add class subject teacher services that are added during modify class subject
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ClassStudentServiceToBeAdded(ClassStudent entity, ClassStudentVm model)
        {
            var newServicesToBeAdded = model.Students!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.ClassStudentLink.AddRange(newServicesToBeAdded!.Select(x => ToClassStudentLinkServiceLink(entity, x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing class subject service that are modified during class subject update
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ClassStudentServiceToBeUpdated(ClassStudent entity, ClassStudentVm model)
        {
            var existingServicesToBeUpdated = model.Students!.Where(x => !Guid.Empty.Equals(x.Uid));
            ClassStudentLink classStudentLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                classStudentLink = (await _repository.DbContext.ClassStudentLink.FindAsync(item.Uid))!;
                if (classStudentLink != null)
                {
                    var classStudentLinkHistry = classStudentLink.Clone();
                    var (updatedEntity, isChanged) = item.CheckChanges(classStudentLink);

                    if (item.IsDeleted)
                    {
                        classStudentLink.IsDeleted = true;
                        classStudentLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        await AddInHistory(classStudentLinkHistry);
                        classStudentLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.ClassStudentLink.Update(updatedEntity);
                    }

                }
            }
        }

        /// <summary>
        /// Get ClassSubjectTeacherLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private ClassStudentLink ToClassStudentLinkServiceLink(ClassStudent entity, ClassStudentLink x)
        {
            return new ClassStudentLink()
            {
                StudentId = x.StudentId,
                ClassId = entity.ClassId,
                ClassFee = x.ClassFee,
                FeeDiscount = x.FeeDiscount,
                FeeDuration = x.FeeDuration,
                EducationYearId = entity.EducationYearId,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true,
                ClassStudentId = entity.Uid,
                ClassShiftLinkId = entity.ClassShiftLinkId,
            };
        }

        private async Task AddInHistory(ClassStudentLink classStudentLink)
        {
            await _repository.DbContext.ClassStudentLinkHistory.AddAsync(new()
            {
                TenantId = _callerService.TenantId,
                Uid = Guid.NewGuid(),
                CreatedBy = classStudentLink.CreatedBy,
                UpdatedBy = classStudentLink.UpdatedBy,
                IsActive = classStudentLink.IsActive,
                IsDeleted = classStudentLink.IsDeleted,
                UpdatedOn = classStudentLink.UpdatedOn,
                CreatedOn = classStudentLink.CreatedOn,
                StudentId = classStudentLink.StudentId,
                ClassId = classStudentLink.ClassId,
                ClassFee = classStudentLink.ClassFee,
                FeeDiscount = classStudentLink.FeeDiscount,
                EducationYearId = classStudentLink.EducationYearId,
                ClassStudentLinkId = classStudentLink.Uid,
                ClassShiftLinkId = classStudentLink.ClassShiftLinkId,
            });
        }

        /// <summary>
        /// Return Class subject to class subject result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<ClassStudentResult> ToEntityResult(ClassStudent entity)
        {
            List<ClassStudentLinkResult> classStudentLinksWithName = GetStudentData(entity).GetAwaiter().GetResult();
            ClassStudentResult classStudentResult = new(entity)
            {
                Students = classStudentLinksWithName.ToList()
            };

            return new Result<ClassStudentResult>(classStudentResult);
        }

        /// <summary>
        /// Get list of class student link data with student detail eg. student name, student phone, student unique name
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<List<ClassStudentLinkResult>> GetStudentData(ClassStudent entity)
        {
            Guid classStudentUid = Guid.Empty;
            ClassStudent? clasStudent = await _repository.DbContext.ClassStudent
                .Where(s => s.ClassId.Equals(entity.ClassId) && s.EducationYearId.Equals(entity.EducationYearId))
                .FirstOrDefaultAsync();

            if (clasStudent == null)
            {
                throw new ValidationException(Message.NoClassStudentAvl);
            }

            classStudentUid = clasStudent.Uid;
            var classStudentLinks = await _classStudentLinkService.GetAllAsync();
            IQueryable<ClassStudentLink> queryClassStudentLink = classStudentLinks.AsQueryable()
                .Where(cst => cst.ClassStudentId.Equals(classStudentUid));

            IQueryable<ClassShiftLink> classShiftLinks = (await _classShiftLinkService.GetAllAsync()).AsQueryable().Where(cs => cs.TeacherId.Equals(_callerService.TenantId));

            var studentNames = await _studentService.GetAllAsync();
            var classStudentLinksWithName = from link in queryClassStudentLink
                                            join student in studentNames on link.StudentId equals student.Uid
                                            join classShift in classShiftLinks on link.ClassShiftLinkId equals classShift.Uid
                                            select new ClassStudentLinkResult(link, student, classShift.ShiftId, classShift.SectionId);


            return classStudentLinksWithName.ToList();
        }

        /// <summary>
        /// Validation for duplicate class student
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<ClassStudent> CheckForDuplicateClassStudentAsync(ClassStudentVm model)
        {
            ClassStudent? classStudent =  (await GetAllAsync()).Where(x => !x.IsDeleted && x.ClassShiftLinkId.Equals(model.ClassShiftLinkId) && x.ClassId.Equals(model.ClassId) && x.EducationYearId.Equals(model.EducationYearId) && x.TenantId.Equals(_callerService.TenantId)).FirstOrDefault();
            return classStudent;
        }

        /// <summary>
        /// Validation for duplicate class student
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task CheckClassStudentAvailableAsync(ClassStudentVm model)
        {
            ClassStudent? classStudent = await _repository.DbContext.ClassStudent.FirstOrDefaultAsync(x => !x.IsDeleted && x.ClassId.Equals(model.ClassId) && x.EducationYearId.Equals(model.EducationYearId) && x.ClassShiftLinkId.Equals(model.ClassShiftLinkId) && x.TenantId.Equals(_callerService.TenantId));
            if (classStudent == null)
            {
                throw new ValidationException(Message.NoClassStudentAvl);
            }
        }
        #endregion
    }
}
