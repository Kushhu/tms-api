// <copyright file="UserServise.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>30-06-2024</date>
// <summary>Implementation of user interface</summary>

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using School.Core.Extention;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Send.Helper;
using School.Send.Services.Interface;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Net;
using System.Net.Mail;

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the user interface
    /// </summary>
    public class UserService : VmService<User, User, UserFilter, Result<User>>, IUserService
    {
        #region 'Services'
        private readonly IUserDetailService _userDetailService;
        private readonly IMailConfigsService _mailConfigService;
        private readonly ISendService _sendService;
        public string password;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the UserServise
        /// </summary>
        /// <param name="userRepository"></param>
        /// <param name="callerService"></param>
        public UserService(
            IRepository<User, TenantContext> userRepository,
            ICallerService callerService,
            IUserDetailService userDetailService,
            IMailConfigsService mailConfigsService,
            ISendService sendService
            )
            : base(userRepository, callerService)
        {
            _userDetailService = userDetailService;
            _mailConfigService = mailConfigsService;
            _sendService = sendService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the user
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the user matching filter</returns>
        public override async Task<Result<User>> GetListAsync(UserFilter filter)
        {
            IQueryable<User> query = (await GetAll())
                                                .Filter<User, UserFilter>(filter, WhereFilter)
                                                .Contains<User>(filter, WhereContains)
                                                .Sort<User>(filter);

            return new Result<User>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<User>(filter));
        }

        /// <summary>
        /// Get Active user by UserName
        /// </summary>
        /// <param name="userName"></param>
        /// <returns>User Record</returns>
        public async Task<User> GetUserByUserName(string userName)
        {
            ArgumentNullException.ThrowIfNull(nameof(userName));

            return (await _repository.Where(u =>
                                                u.IsActive &&
                                                !u.IsDeleted &&
                                                (
                                                    u.Email!.ToLower().Trim().Equals(userName.ToLower().Trim()) ||
                                                    u.UserName!.ToLower().Trim().Equals(userName.ToLower().Trim()) ||
                                                    u.Phone!.ToLower().Trim().Equals(userName.ToLower().Trim())
                                                )
                                                )).FirstOrDefault()!;
        }

        /// <summary>
        /// Get Active user details by uid
        /// </summary>
        /// <param name="userUid"></param>
        /// <returns>User Record</returns>
        public async Task<UserDetail> GetUserDetailByUserUid(Guid userUid)
        {
            ArgumentNullException.ThrowIfNull(nameof(userUid));

            return (await _userDetailService.Where(u =>
                                                        u.IsActive &&
                                                        !u.IsDeleted &&
                                                        u.UserId.Equals(userUid)
                                                        )).FirstOrDefault()!;
        }

        /// <summary>
        /// Get User
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<User>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.User.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter user
        /// </summary>
        /// <param name="query">IQueryable<User></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<User> WhereContains(IQueryable<User> query, string k)
        {
            return query.Where(x => (
                x.UserName!.Contains(k) ||
                x.Name!.Contains(k) ||
                x.Phone!.Contains(k) ||
                x.Email!.Contains(k)
            ));
        }

        /// <summary>
        /// Filter Student
        /// </summary>
        /// <param name="query">IQueryable<ClassStudent></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<User> WhereFilter(IQueryable<User> query, UserFilter filter)
        {
            if (filter.Role != null)
            {
                query = query.Where(cs => cs.Role.Equals(filter.Role));
            }
            return query;
        }


        /// <summary>
        /// Add default user
        /// </summary>
        /// <param name="userData">IQueryable<User></param>
        /// <returns></returns>
        public async Task CreateDefaultUser(User userData)
        {
            User user = new User()
            {
                UserName = userData.Name!,
                SchoolId = userData.TenantId,
                Name = userData.Name!,
                Email = userData.Email!,
                Phone = userData.Phone,
                Password = Utility.GetHash("user@123"),
                Role = userData.Role,
                CreatedOn = Utility.GetCurrentDateTime(),
                IsDeleted = false,
                IsActive = true,
                InfoCode = userData.InfoCode,
                InfoId = userData.InfoId,
                IsForceResetPassword = true
            };
            await AddAsync(user);
        }

        public async override Task PreAddOperations(User entity, User model)
        {
            await base.PreAddOperations(entity, model);
            if (entity.InfoCode == RoleCode.Admin)
            {
                entity.TenantId = entity.SchoolId;
            }
            await Task.CompletedTask;
        }

        /// <summary>
        /// Get user data with profile url
        /// </summary>
        /// <returns></returns>
        public async Task<Response> GetUserDetail()
        {
            Guid userId = _callerService.UserUid;
            User? user = (await GetByUidAsync(userId)).Entity;
            if (user == null)
            {
                throw new ValidationException(Message.UserNotFound);
            }

            var profileUrl = "";
            if (user.InfoCode == RoleCode.Employee)
            {
                Employee? employee = await _repository.DbContext.Employee
                              .Where(e => e.Uid.Equals(user.InfoId) && !e.IsDeleted)
                              .FirstOrDefaultAsync();
                profileUrl = employee == null ? "" : employee.ProfileUrl;
            }
            else if (user.InfoCode == RoleCode.Admin)
            {
                Data.Entities.School? school = await _repository.DbContext.School
                              .Where(e => e.Uid.Equals(user.InfoId) && !e.IsDeleted)
                              .FirstOrDefaultAsync();
                profileUrl = school == null ? "" : school.LogoUrl;
            }
            else if (user.InfoCode == RoleCode.Student)
            {
                Student? student = await _repository.DbContext.Student
                              .Where(e => e.Uid.Equals(user.InfoId) && !e.IsDeleted)
                              .FirstOrDefaultAsync();

                profileUrl = student == null ? "" : student.ProfileUrl;
            }

            UserDetailResult result = new UserDetailResult()
            {
                UserName = user.UserName,
                Email = user.Email,
                ProfileUrl = profileUrl,
                InfoId = user.InfoId,
                Name = user.Name
            };

            return new Response(
                isSuccess: true,
                httpStatusCode: HttpStatusCode.OK,
                 model: result
            );
        }

        /// <summary>
        /// Get school employee & student wise users data 
        /// </summary>
        /// <returns></returns>
        public async Task<Response<Result<User>>> GetUserByType(UserFilter filter)
        {
            ValidateRequest(filter);

            IQueryable<User> userData = filter.SchoolId != null
                ? await FilterUserByRole(filter, Roles.Kwiq.ToString(), (u) => u.TenantId.Equals(filter.SchoolId) && u.SchoolId.Equals(filter.SchoolId))
                : await FilterUserByRole(filter, Roles.Admin.ToString(), (u) => u.TenantId.Equals(_callerService.TenantId) && u.InfoId.Equals(filter.InfoId));

            if (filter.Role != null)
            {
                userData = userData.Where(u => u.Role.Equals(filter.Role));
            }

            int totalCount = userData.Count();

            return new Response<Result<User>>(true, System.Net.HttpStatusCode.OK, new Result<User>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: userData));
        }

        /// <summary>
        /// Validate user
        /// </summary>
        /// <returns></returns>
        private void ValidateRequest(UserFilter filter)
        {
            if (filter.InfoId == null && filter.SchoolId == null)
            {
                throw new ValidationException(Message.SomethingWentWrong);
            }
        }

        /// <summary>
        /// This function is use to filter data
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="role"></param>
        /// <param name="predicate"></param>
        private async Task<IQueryable<User>> FilterUserByRole(UserFilter filter, string role, Func<User, bool> predicate)
        {
            if (!_callerService.Role.Equals(role))
            {
                return Enumerable.Empty<User>().AsQueryable();
            }

            IQueryable<User> userData = (await GetAllAsync())
                .Where(predicate)
                .AsQueryable()
                .Contains<User>(filter, WhereContains)
                .Sort<User>(filter);

            return userData;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(User model)
        {
            base.ValidateAdd(model);
            this.password = model.Password!;
            model.Password = Utility.GetHash(model.Password ?? "");
            ValidateUser(model);
            CheckDuplicateInSameTenant(model, null).Wait();
            if (model.InfoCode == RoleCode.Admin)
            {
                CheckDuplicateInDiffTenant(model, null).Wait();
            }

        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(User entity, User model)
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), AppPath.Template, UserConstant.UserCreatedPath);
            UserEmail userEmail = await SetUserEmail(path, UserConstant.UserCreatedSubject);
            await SendEmailRequest(entity, userEmail);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(User model)
        {
            base.ValidateUpdate(model);
            ValidateUser(model);
        }
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(User entity, User model)
        {
            entity.UpdatedBy = _callerService.UserUid;
            await CheckDuplicateInSameTenant(model, entity.Uid);
            if (model.InfoCode == RoleCode.Admin)
            {
                CheckDuplicateInDiffTenant(model, entity.Uid).Wait();
            }
            if (!entity!.Password!.Equals(model.Password))
            {
                this.password = model.Password!;
                model.Password = Utility.GetHash(model.Password ?? "");
            }
            if (!_callerService.Role.Equals(Roles.Kwiq.ToString()))
            {
                await base.PreUpdateOperations(entity, model);
            }
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(User entity, User model)
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), AppPath.Template, UserConstant.UserUpdatedPath);
            UserEmail userEmail = await SetUserEmail(path, UserConstant.UserUpdatedSubject);
            await SendEmailRequest(entity, userEmail);
        }
        #endregion

        #region 'Password'
        /// <summary>
        /// Reset password of the user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public async Task<User> ResetPassword(User user, string newPassword)
        {
            user.Password = Utility.GetHash(newPassword);
            user.IsForceResetPassword = false;
            user.UpdatedBy = _callerService.UserUid;
            user.UpdatedOn = Utility.GetCurrentDateTime();
            return await UpdateAsync(user);
        }

        /// <summary>
        /// Generate temporary password for the user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<string> GenerateTemporaryPassword(User user)
        {
            string password = Utility.CreateRandomPassword(new PasswordOptions()
            {
                RequiredLength = 8,
                RequiredUniqueChars = 4,
                RequireDigit = true,
                RequireLowercase = true,
                RequireNonAlphanumeric = true,
                RequireUppercase = true
            });

            user.Password = Utility.GetHash(password);
            user.IsForceResetPassword = true;
            user.UpdatedBy = _callerService.UserUid;
            user.UpdatedOn = Utility.GetCurrentDateTime();
            await UpdateAsync(user);
            return password;
        }
        #endregion

        #region 'Helper Functions'
        /// <summary>
        /// Check user is valid or not
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void ValidateUser(User entity)
        {
            if (_callerService.Role == Roles.Student.ToString() || _callerService.Role == Roles.Teacher.ToString())
            {
                throw new ValidationException(Message.InvalidLogin);
            }

            if (_callerService.Role == Roles.Admin.ToString() && _callerService.TenantId != entity.SchoolId)
            {
                throw new ValidationException(Message.InvalidLogin);
            }
        }

        /// <summary>
        /// Check duplicate user in same school
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task CheckDuplicateInSameTenant(User entity, Guid? uid)
        {
            List<User> user = (await base.GetAllAsync()).Where(u => u.TenantId.Equals(_callerService.TenantId)
            && (u.Email.Equals(entity.Email) || u.Phone.Equals(entity.Phone) || u.UserName.Equals(entity.UserName)) 
            && (!uid.HasValue || u.Uid != uid.Value)).ToList();
            if (user.Count > 0)
            {
                throw new ValidationException(Message.DuplicateUser);
            }
        }

        /// <summary>
        /// Check duplicate user in different school
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task CheckDuplicateInDiffTenant(User entity, Guid? uid)
        {
            List<User> user = (await base.GetAllAsync()).Where(u => (u.Email.Equals(entity.Email) || u.Phone.Equals(entity.Phone) || u.UserName.Equals(entity.UserName))
            && (!uid.HasValue || u.Uid != uid.Value)
            ).ToList();
            if (user.Count > 0)
            {
                throw new ValidationException(Message.DuplicateUser);
            }
        }

        /// <summary>
        /// Set common field that use in create user email and edit user email
        /// </summary>
        /// <param name="path"></param>
        /// <param name="subjectCode"></param>
        /// <returns></returns>
        public async Task<UserEmail> SetUserEmail(string path, string subjectCode)
        {
            UserEmail userEmail = new UserEmail()
            {
                Path = path,
                Subject = await GetConfig(subjectCode),
                UserName = await GetConfig(Leave.User)
            };
            return userEmail;
        }

        /// <summary>
        /// Get logged in infoid using callerservice user id
        /// </summary>
        /// <returns></returns>
        public async Task<Guid> GetInfoId()
        {
            Guid? userInfoId = (await GetAllAsync())
                    .FirstOrDefault(u => u.Uid == _callerService.UserUid)?.InfoId;

            return userInfoId ?? Guid.Empty;
        }
        #endregion

        #region 'Email'
        /// <summary>
        /// This function use to get mail config
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<string> GetConfig(string code)
        {
            IQueryable<MailConfigs> configsData = (await _mailConfigService.GetAllAsync()).AsQueryable();
            MailConfigs? configs = configsData.Where(m => m.Code!.Equals(code)).FirstOrDefault();
            return configs?.Value ?? null;
        }

        /// <summary>
        /// This function use to send user detail mail.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="created"></param>
        /// <returns></returns>
        public async Task SendEmailRequest(User created, UserEmail emailConfig)
        {
            List<string> toEmail = new[] { created == null ? string.Empty : created!.Email }.ToList();
            List<string> ccEmail = [];

            Smtp smtp = await _mailConfigService.GetSmtp();
            Data.Entities.School? school = await _repository.DbContext.School.Where(s => s.Uid.Equals(created.SchoolId)).FirstOrDefaultAsync();
            MailConfig config = new MailConfig()
            {
                HostName = smtp.HostName ?? string.Empty,
                Password = smtp.Password ?? string.Empty,
                User = smtp.User ?? string.Empty,
                Port = smtp.Port ?? string.Empty
            };

            _ = await _sendService.SendMail(SetMailMessage(created!, emailConfig, school!.Name!, toEmail, ccEmail), config);
        }

        /// <summary>
        /// This function use to create email message
        /// </summary>
        /// <param name="user"></param>
        /// <param name="emailConfig"></param>
        /// <param name="school"></param>
        /// <param name="toEmail"></param>
        /// <param name="ccEmail"></param>
        /// <returns></returns>
        public MailMessage SetMailMessage(
            User user, UserEmail emailConfig, string school, List<string>? toEmail = null,
            List<string>? ccEmail = null)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(emailConfig.Path!))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("##NAME", $"{school}")
                       .Replace("##SCHOOL", school)
                       .Replace("##EMAIL", user.Email)
                       .Replace("##PHONE", user.Phone)
                       .Replace("##USERNAME", user.UserName);

            if (!string.IsNullOrEmpty(this.password))
            {
                body = body.Replace("##PASSWORD", password);
            }
            else
            {
                body = body.Replace(UserConstant.PasswordTag, ""); 
            }
            MailMessage mailMessage = new MailMessage
            {
                From = new MailAddress(emailConfig.UserName!),
                Subject = emailConfig.Subject,
                Body = body,
                IsBodyHtml = true
            };

            if (toEmail != null)
            {
                foreach (var email in toEmail)
                {
                    mailMessage.To.Add(new MailAddress(email));
                }
            }

            return mailMessage;
        }

        /// <summary>
        /// Update user using kwiqwork login - only for kwiqwork
        /// </summary>
        /// <param name="model">Object</param>
        /// <returns>Return updated user</returns>
        public async Task<Result<User>> UpdateByKwAsync(User model, Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id));
            }

            ValidateUpdate(model);

            User entity = await _repository.GetAsync(id) ?? throw new ValidationException(Message.NotFound);
            await PreUpdateOperations(entity, model);
            model.UpdatedBy = _callerService.UserUid;

            entity = await _repository.UpdateAsync(model.ToEntity(entity), id);

            ArgumentNullException.ThrowIfNull(entity, nameof(User));

            await PostUpdateOperations(entity, model);

            return ToEntityResult(entity);
        }
        #endregion
    }
}
