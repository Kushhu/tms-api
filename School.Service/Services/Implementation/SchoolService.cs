// <copyright file="SchoolService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>24-05-2024</date>
// <summary>Base tenant action controller class</summary>

using Microsoft.EntityFrameworkCore;
using School.Core.Helper;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.DB.Seeds;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Implementation;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the School Service
    /// </summary>
    public class SchoolService : VmService<Data.Entities.School, SchoolVm, Filter, SchoolResult>, ISchoolService
    {
        #region 'Service Instances'
        /// <summary>
        /// Directory service Instance
        /// </summary>
        private readonly DirectoryService _directoryService = new DirectoryService();
        private readonly IUserService _userService;
        private readonly ILocationService _locationService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the SchoolService
        /// </summary>
        /// <param name="schoolRepository"></param>
        /// <param name="callerService"></param>
        public SchoolService(IRepository<Data.Entities.School, TenantContext> schoolRepository, ICallerService callerService, IUserService userService, ILocationService locationService)
            : base(schoolRepository, callerService)
        {
            _userService = userService;
            _locationService = locationService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the schools
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the schools matching filter</returns>
        public override async Task<SchoolResult> GetListAsync(Filter filter)
        {
            IQueryable<Data.Entities.School> query = (await GetAll())
                .Contains<Data.Entities.School>(filter, WhereContains)
                .Sort<Data.Entities.School>(filter)
                .OrderByDescending(school => school.CreatedOn);

                var totalCount = await query.CountAsync();
                query = query.Paging<Data.Entities.School>(filter);
                var result = await query
                .Select(school => new Data.Entities.School
                {
                    Uid = school.Uid,
                    Name = school.Name,
                    Address1 = school.Address1,
                    Phone1 = school.Phone1,
                    Email = school.Email,
                    LogoUrl=school.LogoUrl,
                    CreatedOn = school.CreatedOn,
                    Pin=school.Pin,
                    Country = _repository.DbContext.Country.Where(c => c.CountryCode == school.Country).Select(c => c.Name).FirstOrDefault() ?? "",
                    State = _repository.DbContext.State.Where(s => s.Code == school.State).Select(s => s.Name).FirstOrDefault() ?? "",
                    District = _repository.DbContext.District.Where(d => d.Code == school.District).Select(d => d.Name).FirstOrDefault() ?? "",
                    City = _repository.DbContext.City.Where(ci => ci.Code == school.City).Select(ci => ci.Name).FirstOrDefault() ?? ""
                })
                .ToListAsync();
            return new SchoolResult(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: result);
        }

        /// <summary>
        /// Get schools
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Data.Entities.School>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.School.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter schools
        /// </summary>
        /// <param name="query">IQueryable<School></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Data.Entities.School> WhereContains(IQueryable<Data.Entities.School> query, string k)
        {
            return query.Where(x => (x.Name!.Contains(k)
                                  || x.Email!.Contains(k)
                                  || x.Phone1!.Contains(k)
                                  || x.Phone2!.Contains(k)
                                  || x.RegistrationNo!.Contains(k)
                                  || x.TagLine!.Contains(k)
                                  || x.Address1!.Contains(k)
                                  || x.Address2!.Contains(k)
                                  || x.Pin!.Contains(k)
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(SchoolVm model)
        {
            base.ValidateAdd(model);

            if (model.Logo != null && !FileHelper.IsImage(model.Logo))
            {
                throw new ValidationException(Message.InvalidFileTypeError);
            }
            CheckForDuplicate(model!, null).Wait();
            CheckRegisterNumber(model!, model.Uid).Wait();
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreAddOperations(Data.Entities.School entity, SchoolVm model)
        {
            await base.PreAddOperations(entity, model);
            await Task.FromResult(entity.LogoUrl = string.Empty);
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(Data.Entities.School entity, SchoolVm model)
        {
            entity.TenantId = entity.Uid;
            _repository.DbContext.School.Update(entity);
            await _repository.SaveAsync();

            await UploadLogo(entity, model);
            InitSchoolPayConfig(entity);
            InitNotificationConfigs(entity);
            await InitDefaultEducationYear(entity);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(SchoolVm model)
        {
            base.ValidateUpdate(model);

            if (model.Logo != null && !FileHelper.IsImage(model.Logo))
            {
                throw new ValidationException(Message.InvalidFileTypeError);
            }
            CheckForDuplicate(model!, model.Uid).Wait();
            CheckRegisterNumber(model!, model.Uid).Wait();
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Data.Entities.School entity, SchoolVm model)
        {
            SetImageUrl(entity, model);
            await Task.CompletedTask;
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(Data.Entities.School entity, SchoolVm model)
        {
            await UploadLogo(entity, model);
            await UpdateSchoolAdmin(entity);
        }
        #endregion

        #region 'Delete'
        public override async Task<bool> DeleteAsync(Data.Entities.School entity, Guid id)
        {
            await _repository.DbContext.User.Where(u => u.TenantId == id).
                ExecuteUpdateAsync(setters => setters.SetProperty(u => u.IsDeleted, true).SetProperty(u => u.DeletedOn, Utility.GetCurrentDateTime()));

            return await base.DeleteAsync(entity, id);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Upload school logo
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDataException"></exception>
        private async Task UploadLogo(Data.Entities.School entity, SchoolVm model)
        {
            if (model.Logo == null)
            {
                await Task.CompletedTask;
                return;
            }

            entity.LogoUrl = await _directoryService.UploadFile(model.Logo, entity.Uid, Files.Profile, Files.SchoolPrefix);

            if (string.IsNullOrEmpty(entity.LogoUrl))
            {
                throw new InvalidDataException(Message.LogoUploadFailed);
            }

            await UpdateAsync(entity);
        }

        /// <summary>
        /// Set image old url if image is not edit or not upload by user
        /// </summary>
        /// <param name="entity"></param>
        ///  <param name="model"></param>
        /// <returns></returns>
        private void SetImageUrl(Data.Entities.School entity, SchoolVm model)
        {
            if (model.Logo == null)
            {
                model.LogoUrl = entity.LogoUrl;
            }
        }

        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="schoolvm"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private async Task CheckForDuplicate(SchoolVm schoolvm, Guid? uid)
        {
            Data.Entities.School? school = (await GetAllAsync()).Where(s => s.Name!.Equals(schoolvm.Name) && (!uid.HasValue || s.Uid != uid.Value)).FirstOrDefault();
            if (school != null)
            {
                throw new ValidationException(Message.DuplicateSchool);
            }
        }

        /// <summary>
        /// Validation for registration number
        /// </summary>
        /// <param name="schoolvm"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private async Task CheckRegisterNumber(SchoolVm schoolvm, Guid? uid)
        {
            Data.Entities.School? school = (await GetAllAsync()).Where(s => s.RegistrationNo != null && s.RegistrationNo!.Equals(schoolvm.RegistrationNo) && (!uid.HasValue || s.Uid != uid.Value)).FirstOrDefault();
            if (school != null)
            {
                throw new ValidationException(Message.DublicateRegisterNumber);
            }
        }

        /// <summary>
        /// Updates user info
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task UpdateSchoolAdmin(Data.Entities.School entity)
        {
            User? user = (await _userService.GetAllAsync()).FirstOrDefault(user => user.SchoolId.Equals(entity.Uid));
            if (user == null)
            {
                await Task.CompletedTask;
                return;
            }
            user.Email = entity.Email!;
            user.Phone = entity.Phone1;
            user.Name = entity.Name == null ? "" : entity.Name.Trim();
            user.UserName = user.Name;

            // using EF Update method, so does not override the tenant iteslf.
            _repository.DbContext.User.Update(user);
            await _repository.SaveAsync();
        }

        /// <summary>
        /// Every school onboards derives it's own payconfig.
        /// Initiating default settings from seed.
        /// </summary>
        /// <param name="entity"></param>
        public void InitSchoolPayConfig(Data.Entities.School entity)
        {
            PayConfigSeed configSeed = new PayConfigSeed(_repository.DbContext);
            configSeed.SetTenant(entity.TenantId);
            configSeed.Init();
        }

        /// <summary>
        /// Initialize notification topics when school is created
        /// </summary>
        /// <param name="entity"></param>
        public void InitNotificationConfigs(Data.Entities.School entity)
        {
            NotificationTopicSeed notificationTopicSeed = new NotificationTopicSeed(_repository.DbContext);
            notificationTopicSeed.SetTenant(entity.TenantId);
            notificationTopicSeed.Init();
        }

        /// <summary>
        /// If school created successfuly then add user in user table
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task CreateSchoolUserAsync(Data.Entities.School entity)
        {
            User user = new User()
            {
                TenantId = entity.TenantId,
                InfoId = entity.Uid,
                Email = entity.Email!,
                Phone = entity.Phone1,
                Name = entity.Name == null ? "" : entity.Name.Trim(),
                InfoCode = RoleCode.Admin,
                Role = nameof(Roles.Admin)
            };
            await _userService.CreateDefaultUser(user);
        }

        /// <summary>
        /// Initialize default education years when a school is created
        /// </summary>
        /// <param name="school"></param>
        /// <returns></returns>
        private async Task InitDefaultEducationYear(Data.Entities.School school)
        {
            int currentYear = DateTime.Now.Year;
            int startYear = currentYear - 1;
            int endYear = currentYear;
            string educationYearName = $"{startYear}-{endYear}";
            DateTime startDate = new DateTime(startYear, 4, 1);
            DateTime endDate = new DateTime(endYear, 3, 30);
            bool exists = await _repository.DbContext.EducationYear
                .AnyAsync(ey => ey.TenantId == school.Uid && ey.Name == educationYearName);
            if (exists) return;
            var educationYear = new EducationYear
            {
                TenantId = school.Uid,
                Name = educationYearName,
                StartDate = startDate,
                EndDate = endDate,
                CreatedOn = DateTime.Now,
                CreatedBy = _callerService.UserUid,
                IsDefault = true
            };
            _repository.DbContext.EducationYear.Add(educationYear);
            await _repository.SaveAsync();
        }
        #endregion
    }
}