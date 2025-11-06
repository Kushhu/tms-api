// <copyright file="SchoolService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>24-05-2024</date>
// <summary>Base tenant action controller class</summary>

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
using School.Tenant.Service.Services.Implementation;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the Employee Service
    /// </summary>
    public class EmployeeService : VmService<Employee, Employee, Filter, Result<Employee>>, IEmployeeService
    {
        #region 'Service Initialization'
        /// <summary>
        /// Directory service Instance
        /// </summary>
        private readonly DirectoryService _directoryService = new DirectoryService();
        private readonly IUserService _userService;
        private readonly IServiceProvider _serviceProvider;
        private readonly IGenderService _genderService;
        private readonly ILocationService _locationService;
        private readonly ISchoolBiometricService _schoolBiometricService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the SchoolService
        /// </summary>
        /// <param name="employeeRepository"></param>
        /// <param name="callerService"></param>
        public EmployeeService(IRepository<Employee, TenantContext> employeeRepository, ICallerService callerService, IUserService userService,
            IServiceProvider serviceProvider, IGenderService genderService, ILocationService locationService,
            ISchoolBiometricService schoolBiometricService
            )
            : base(employeeRepository, callerService)
        {
            _userService = userService;
            _serviceProvider = serviceProvider;
            _genderService = genderService;
            _locationService = locationService;
            _schoolBiometricService = schoolBiometricService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the Employees
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the employees matching filter</returns>
        public override async Task<Result<Employee>> GetListAsync(Filter filter)
        {
            IQueryable<Employee> query = (await GetAll())
                .Contains<Employee>(filter, WhereContains)
                .Sort<Employee>(filter);

            var totalCount = await query.CountAsync();
            query = query.Paging<Employee>(filter);
            var result = await query
           .Select(e => new Employee
           {
               Uid = e.Uid,
               FirstName = e.FirstName,
               MiddleName = e.MiddleName,
               LastName = e.LastName,
               Phone1 = e.Phone1,
               WorkEmail = e.WorkEmail,
               ProfileUrl = e.ProfileUrl,
               CurrentPin = e.CurrentPin,
               CurrentAddressLine1 = e.CurrentAddressLine1,
               CurrentCountry = _repository.DbContext.Country.Where(c => c.CountryCode == e.CurrentCountry).Select(c => c.Name).FirstOrDefault() ?? "",
               CurrentState = _repository.DbContext.State.Where(s => s.Code == e.CurrentState).Select(s => s.Name).FirstOrDefault() ?? "",
               CurrentDistrict = _repository.DbContext.District.Where(d => d.Code == e.CurrentDistrict).Select(d => d.Name).FirstOrDefault() ?? "",
               CurrentCity = _repository.DbContext.City.Where(ci => ci.Code == e.CurrentCity).Select(ci => ci.Name).FirstOrDefault() ?? "",
               GenderId = e.GenderId,
               DateOfJoining = e.DateOfJoining,
               DateOfBirth = e.DateOfBirth,
               BloodGroup = e.BloodGroup,
               Designation = e.Designation,
               TypeId = e.TypeId

           })
           .ToListAsync();
            return new Result<Employee>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: result);
        }

        /// <summary>
        /// Get Employee
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Employee>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Employee.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Employee
        /// </summary>
        /// <param name="query">IQueryable<Employee></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Employee> WhereContains(IQueryable<Employee> query, string k)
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
        public async Task<Response> GetEmployeeIdCardDetails(Guid employeeId)
        {
            var employee = (await GetByUidAsync(employeeId)).Entity!;

            var employeeIdCard = new
            {
                employee,
                Gender = employee.GenderId != Guid.Empty ? (await _genderService.GetAllAsync()).FirstOrDefault(g => g.Uid.Equals(employee.GenderId))!.Name : null
            };
            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, employeeIdCard);
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(Employee model)
        {
            base.ValidateAdd(model);
            CheckForDuplicate(model!, null).Wait();
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreAddOperations(Employee entity, Employee model)
        {
            await base.PreAddOperations(entity, model);
            await Task.FromResult(entity.ProfileUrl = string.Empty);
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(Employee entity, Employee model)
        {
            await UploadProfilePicture(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(Employee model)
        {
            base.ValidateUpdate(model);

            if (model.Profile != null && !FileHelper.IsImage(model.Profile))
            {
                throw new ValidationException(Message.InvalidFileTypeError);
            }
            CheckForDuplicate(model!, model.Uid).Wait();
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Employee entity, Employee model)
        {
            entity.UpdatedBy = _callerService.UserUid;
            await base.PreUpdateOperations(entity, model);
            SetImageUrl(entity, model);
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(Employee entity, Employee model)
        {
            await UploadProfilePicture(entity, model);
        }
        #endregion

        #region Private Functions
        /// <summary>
        /// Upload employee profile picture
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDataException"></exception>
        private async Task UploadProfilePicture(Employee entity, Employee model)
        {
            if (model.Profile == null)
            {
                await Task.CompletedTask;
                return;
            }

            entity.ProfileUrl = await _directoryService.UploadFile(model.Profile, entity.Uid, Files.Profile, Files.EmloyeeProfilePrefix);

            if (string.IsNullOrEmpty(entity.ProfileUrl))
            {
                throw new InvalidDataException(Message.LogoUploadFailed);
            }

            await UpdateAsync(entity);
            string base64 = await _directoryService.ConvertIFormFileToBase64(model.Profile);
            await SubjectAddForRecognition(base64, entity.Uid);
        }

        /// <summary>
        /// Set image old url if image is not edit or not upload by user
        /// </summary>
        /// <param name="entity"></param>
        ///  <param name="model"></param>
        /// <returns></returns>
        private void SetImageUrl(Employee entity, Employee model)
        {
            if (model.Profile == null)
            {
                model.ProfileUrl = entity.ProfileUrl;
            }
        }

        /// <summary>
        /// If employee created successfuly then add user in user table
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task CreateEmployeeUserAsync(Employee entity)
        {
            User user = new User()
            {
                InfoId = entity.Uid,
                Email = entity.WorkEmail ?? entity.PersonalEmail ?? "",
                Phone = entity.Phone1,
                Name = $"{entity.FirstName} {(string.IsNullOrWhiteSpace(entity.MiddleName) ? "" : entity.MiddleName + " ")}{entity.LastName}".Trim(),
                InfoCode = RoleCode.Employee,
                Role = nameof(Roles.Teacher),
            };

            await _userService.CreateDefaultUser(user);
        }

        /// <summary>
        /// Get list of the employee by school id for kwiqwork
        /// </summary>
        /// <param name="filter">Object of the filter</param>
        /// <returns>List of the employee matching filter</returns>
        public async Task<Response<Result<Employee>>> GetBySchoolId(UserFilter filter)
        {
            if (filter.SchoolId == null)
            {
                throw new ValidationException(Message.SchoolIdNotNull);
            }
            IQueryable<Employee> query = (await GetAllAsync()).Where(s => s.TenantId.Equals(filter.SchoolId)).AsQueryable();

            int totalCount = query.Count();
            query = query.Paging<Employee>(filter);

            var result = new Result<Employee>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.ToList());

            return new Response<Result<Employee>>(Status.Succeeded, System.Net.HttpStatusCode.OK, result);
        }

        #region 'Upload Employee Excel'

        /// <summary>
        /// Processes an uploaded Excel file and adds employee records.
        /// </summary>
        /// <param name="file">Excel file</param>
        /// <returns>Response message</returns>
        public async Task<Response<List<Employee>>> ProcessExcelFileAsync(List<EmployeeExcelInputVm> data)
        {
            int invalidCount = 0;
            var employees = new List<Employee>();

            if (data.Count == 0)
            {
                return new Response<List<Employee>> { IsSuccess = false, Message = Message.EmptyFile, Model = null };
            }

            var existingEmployees = await GetAll().ConfigureAwait(false);
            bool isExistingDataEmpty = !existingEmployees.Any();

            foreach (var employee in data)
            {
                if (string.IsNullOrWhiteSpace(employee.FirstName) ||
                    string.IsNullOrWhiteSpace(employee.LastName) ||
                    string.IsNullOrWhiteSpace(employee.Phone1))
                {
                    invalidCount++;
                    continue;
                }

                Employee? isExisting = existingEmployees
                    .Where(e => e.TenantId.Equals(_callerService.TenantId))
                    .FirstOrDefault(v => v.FirstName == employee.FirstName &&
                                         v.LastName == employee.LastName &&
                                         v.Phone1 == employee.Phone1);

                if (isExistingDataEmpty || isExisting == null)
                {
                    employees.Add(new Employee
                    {
                        FirstName = employee.FirstName,
                        MiddleName = employee.MiddleName,
                        LastName = employee.LastName,
                        WorkEmail = employee.WorkEmail,
                        Phone1 = employee.Phone1,
                        GenderId = employee.GenderId,
                        CreatedBy = _callerService.UserUid,
                        UpdatedBy = _callerService.UserUid,
                        TenantId = _callerService.TenantId
                    });
                }
            }
            if (employees.Count > 0)
            {
                await AddEmployeesAsync(employees);
            }
            string message = invalidCount > 0 ? string.Format(Message.InvalidDataMessage, invalidCount) : Message.AddSuccess;
            var updatedList = await GetAll().ConfigureAwait(false);
            return new Response<List<Employee>>
            {
                IsSuccess = true,
                Message = message,
                Model = updatedList.ToList()
            };
        }

        #endregion

        #region 'Add Employees'

        /// <summary>
        /// Adds multiple employee records to the database.
        /// </summary>
        /// <param name="employees">List of employees</param>
        public async Task AddEmployeesAsync(List<Employee> employees)
        {
            if (employees == null || !employees.Any())
                throw new ArgumentException(Message.FileUploadFailed);
            foreach (var employee in employees)
            {
                await _repository.AddAsync(employee);
            }
            await _repository.SaveAsync();
        }
        #endregion

        #endregion
        private async Task CheckForDuplicate(Employee employees, Guid? uid)
        {
            IQueryable<Employee>? allEmployees = (await GetAllAsync()).Where(s => s.TenantId.Equals(_callerService.TenantId)).AsQueryable();

            Employee? duplicateWorkEmail = allEmployees.Where(s => s.WorkEmail != null && s.WorkEmail.Equals(employees.WorkEmail) && s.TenantId.Equals(_callerService.TenantId) && (uid == null || s.Uid != uid)).FirstOrDefault();
            if (duplicateWorkEmail != null)
            {
                throw new ValidationException(Message.DuplicateWorkEmail);
            }

            Employee? duplicatePersonalEmail = allEmployees.Where(s => s.PersonalEmail != null && s.PersonalEmail.Equals(employees.PersonalEmail) && s.TenantId.Equals(_callerService.TenantId) && (uid == null || s.Uid != uid)).FirstOrDefault();
            if (duplicatePersonalEmail != null)
            {
                throw new ValidationException(Message.DuplicatePersonalEmail);
            }

            Employee? duplicateAlternatePhone = allEmployees.Where(s => s.Phone2 != null && s.Phone2.Equals(employees.Phone2) && s.TenantId.Equals(_callerService.TenantId) && (uid == null || s.Uid != uid)).FirstOrDefault();
            if (duplicateAlternatePhone != null)
            {
                throw new ValidationException(Message.DuplicateAlternatePhone);
            }

            Employee? duplicatePhoneNumber = allEmployees.Where(s => s.Phone1 != null && s.Phone1.Equals(employees.Phone1) && s.TenantId.Equals(_callerService.TenantId) && (uid == null || s.Uid != uid)).FirstOrDefault();
            if (duplicatePhoneNumber != null)
            {
                throw new ValidationException(Message.DuplicatePhone);
            }
        }

        #region 'Face Detection Subject'
        /// <summary>
        /// Upload employee image for face recognition 
        /// </summary>
        /// <param name="image"></param>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public async Task SubjectAddForRecognition(string image, Guid employeeId)
        {
            SubjectAddRequest subject = new SubjectAddRequest()
            {
                file = image
            };

            IFaceSubjectService faceSubjectService = await _schoolBiometricService.GetBiometricConfigWithSubject(employeeId.ToString());
            if (faceSubjectService == null)
            {
                return;
            }
            KW.FaceAuth.Models.Results.SubjectAddResult response = await faceSubjectService.AddSubject(subject);
        }
        #endregion

        #region 'Delete'
        public override async Task<bool> DeleteAsync(Data.Entities.Employee entity, Guid id)
        {
            await _repository.DbContext.User.Where(u => u.InfoId.Equals(id)).
                ExecuteUpdateAsync(setters => setters.SetProperty(u => u.IsDeleted, true).SetProperty(u => u.DeletedOn, Utility.GetCurrentDateTime()));

            return await base.DeleteAsync(entity, id);
        }
        #endregion
    }
}