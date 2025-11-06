// <copyright file="StudentAttendanceService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-02-2025</date>
// <summary>Implementation of student attendance interface</summary>

using KW.FaceAuth.Models;
using KW.FaceAuth.Services;
using Microsoft.Extensions.Configuration;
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
using School.Notification.Helper;
using School.Repository;
using School.Send.Services.Interface;
using School.Tenant.Service.Services.Interface;
using AttendanceNotification = School.Data.Constants.Notification;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the student attendance interface
    /// </summary>
    public class StudentAttendanceService : VmService<StudentAttendance, StudentAttendance, StudentAttendanceFilter, Result<StudentAttendance>>, IStudentAttendanceService
    {
        #region 'Initialization'
        private readonly IStudentService _studentService;
        private readonly IConfiguration _configuration;
        private readonly ISendService _sendService;
        private readonly IUserDeviceTokensService _userDeviceTokensService;
        private readonly INotificationConfigLinkService _notificationConfigLinkService;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly IUserService _userService;
        private readonly IEmployeeService _employeeService;
        private readonly ISchoolBiometricService _schoolBiometricService;
        private readonly ITenantSmsConfigService _tenantSmsConfigService;
        private readonly ISmsConfigTemplateLinkService _smsConfigTemplateLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the StudentAttendanceService
        /// </summary>
        /// <param name="studentAttendanceRepository"></param>
        /// <param name="callerService"></param>
        public StudentAttendanceService(IRepository<StudentAttendance, TenantContext> studentAttendanceRepository,
            ICallerService callerService, IStudentService studentService,
             IConfiguration configuration, IUserDeviceTokensService userDeviceTokensService,
            INotificationConfigLinkService notificationConfigLinkService, INotificationConfigService notificationConfigService,
            ISendService sendService, IUserService userService, IEmployeeService employeeService,
            ISchoolBiometricService schoolBiometricService, ITenantSmsConfigService tenantSmsConfigService,
            ISmsConfigTemplateLinkService smsConfigTemplateLinkService)
            : base(studentAttendanceRepository, callerService)
        {
            _studentService = studentService;
            _configuration = configuration;
            _sendService = sendService;
            _userDeviceTokensService = userDeviceTokensService;
            _notificationConfigLinkService = notificationConfigLinkService;
            _notificationConfigService = notificationConfigService;
            _userService = userService;
            _employeeService = employeeService;
            _schoolBiometricService = schoolBiometricService;
            _tenantSmsConfigService = tenantSmsConfigService;
            _smsConfigTemplateLinkService = smsConfigTemplateLinkService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the student attendance
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the student attendance matching filter</returns>
        public override async Task<Result<StudentAttendance>> GetListAsync(StudentAttendanceFilter filter)
        {
            IQueryable<StudentAttendance> query = (await GetAll())
                                                .Filter<StudentAttendance, StudentAttendanceFilter>(filter, WhereFilter)
                                                .Contains<StudentAttendance>(filter, WhereContains)
                                                .Sort<StudentAttendance>(filter);

            return new Result<StudentAttendance>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<StudentAttendance>(filter));
        }

        /// <summary>
        /// Get student Attendance
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<StudentAttendance>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.StudentAttendance.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Get student attendance filter data
        /// </summary>
        /// <returns></returns>
        public override IQueryable<StudentAttendance> WhereFilter(IQueryable<StudentAttendance> query, StudentAttendanceFilter filter)
        {
            if (filter.StudentId.HasValue)
            {
                query = query.Where(s => s.InfoId.Equals(filter.StudentId));
            }
            if (filter.StartDate.Date != DateTime.MinValue && filter.EndDate != DateTime.MinValue)
            {
                query = query.Where(s => s.TimeStamp.Date >= filter.StartDate.Date && s.TimeStamp.Date <= filter.EndDate.Date);
            }
            if (filter.Status == StudentAttendanceStatus.In)
            {
                query = query.Where(s => !s.Punch);
            }
            if (filter.Status == StudentAttendanceStatus.Out)
            {
                query = query.Where(s => s.Punch);
            }
            return query;
        }

        /// <summary>
        /// Filter student attendance
        /// </summary>
        /// <param name="query">IQueryable<StudentAttendance></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<StudentAttendance> WhereContains(IQueryable<StudentAttendance> query, string k)
        {
            return query.Where(x => (
                x.InfoId.ToString()!.Contains(k)
            ));
        }
        #endregion

        #region 'Function'
        /// <summary>
        /// Get image as base 64 bit, Recognize & add attendance 
        /// </summary>
        /// <param name="model">StudentAttendanceVm</param>
        /// <returns></returns>
        public async Task<Response<StudentFaceDetactionResult>> StudentRecognition(FaceRecognitionRequest model)
        {
            try
            {
                IFaceRecognitionService faceRecognitionService = await GetFaceAuthConfig();

                KW.FaceAuth.Models.RecognitionResult response = await faceRecognitionService.Recognize(model);
                KW.FaceAuth.Models.SubjectData? subject = response.Result[0].Subjects?.FirstOrDefault();

                Guid infoId = Guid.Parse(subject!.Subject);
                Student? student = (await _studentService.GetAllAsync()).Where(s => s.Uid.Equals(infoId)).FirstOrDefault();
                Employee? employee = (await _employeeService.GetAllAsync()).Where(s => s.Uid.Equals(infoId)).FirstOrDefault();
                string infoCode = student != null ? RoleCode.Student : (employee != null ? RoleCode.Employee : string.Empty);

                StudentAttendance studentAttendance = await AddStudentAttendance(infoId, infoCode);
                if (infoCode.Equals(RoleCode.Student))
                {
                    await NotifyStudentAttendance(studentAttendance);
                }

                StudentFaceDetactionResult studentDetail = await SetAttendanceResult(studentAttendance);

                return new Response<StudentFaceDetactionResult>(Status.Succeeded, System.Net.HttpStatusCode.OK, studentDetail);
            }
            catch (Exception ex)
            {
                return new Response<StudentFaceDetactionResult>(Status.Failed, System.Net.HttpStatusCode.OK, ex.Message);
            }
        }

        /// <summary>
        /// Add student attendance
        /// </summary>
        /// <param name="studentId"></param>
        /// <returns></returns>
        public async Task<StudentAttendance> AddStudentAttendance(Guid infoId, string infoCode)
        {
            StudentAttendance? lastRecord = await GetLetestStudentAttendance(infoId);

            return (await AddAsync(new StudentAttendance()
            {
                InfoId = infoId,
                InfoCode = infoCode,
                TimeStamp = DateTime.Now,
                Punch = lastRecord == null ? true : !lastRecord.Punch,
                TenantId = _callerService.TenantId,
            })).Entity!;
        }

        /// <summary>
        /// Get face auth configuration
        /// </summary>
        /// <returns></returns>
        public async Task<IFaceRecognitionService> GetFaceAuthConfig()
        {
            SchoolBiometric? schoolBiometric = (await _schoolBiometricService.GetBiometricDetailById(_callerService.TenantId)).Model;
            if(schoolBiometric == null)
            {
                throw new HttpRequestException(Message.BioMetricConfigNotFound);
            }
            IFaceRecognitionService faceRecognitionService = new FaceRecognitionService(new KWFaceAuthConfiguration()
            {
                DetProbThreshold = Convert.ToDecimal(schoolBiometric.DetProbThreshold),
                Limit = Convert.ToInt16(schoolBiometric.Limit),
                ApiKey = schoolBiometric.ApiKey,
                KeyName = schoolBiometric.KeyName,
                FaceRecognitionApiUrl = schoolBiometric.FaceRecognitionApiUrl,
                SimilarityThreshold = Convert.ToDouble(schoolBiometric.SimilarityThreshold)
            });
            return faceRecognitionService;
        }

        /// <summary>
        /// Get student letest attendance
        /// </summary>
        /// <param name="studentId"></param>
        /// <returns></returns>
        public async Task<StudentAttendance?> GetLetestStudentAttendance(Guid studentId)
        {
            return  (await Where(s => s.InfoId.Equals(studentId) && !s.IsDeleted && s.TimeStamp.Date == DateTime.Today)).OrderByDescending(x => x.TimeStamp).FirstOrDefault();
        }

        /// <summary>
        /// Create student attendance result 
        /// </summary>
        /// <param name="attendance"></param>
        /// <returns></returns>
        public async Task<StudentFaceDetactionResult> SetAttendanceResult(StudentAttendance attendance)
        {
            Guid infoID = attendance.InfoId;
            UserBasicData studentBasicData = new UserBasicData();
            string name = string.Empty;
            if (attendance.InfoCode == null)
            {
                return new StudentFaceDetactionResult();
            }

            if (attendance.InfoCode.Equals(RoleCode.Student))
            {
                StudentDetailResult? studentDetail = (StudentDetailResult?)(await _studentService.GetStudentDetail(infoID)).Model;
                name = studentDetail != null ? Utility.FormateFullName(studentDetail.FirstName ?? string.Empty, studentDetail.MiddleName ?? string.Empty, studentDetail.LastName ?? string.Empty) : string.Empty;
                studentBasicData = studentDetail != null ? new UserBasicData(studentDetail.Phone1 ?? string.Empty, studentDetail.ClassName ?? string.Empty) : new UserBasicData();
            }

            if (attendance.InfoCode.Equals(RoleCode.Employee))
            {
                Employee? employee = (await _employeeService.GetByUidAsync(infoID)).Entity;
                if (employee != null)
                {
                    name = Utility.FormateFullName(employee.FirstName ?? string.Empty, employee.MiddleName ?? string.Empty, employee.LastName ?? string.Empty);
                    studentBasicData = employee != null ? new UserBasicData(employee.Phone1 ?? string.Empty, string.Empty) : new UserBasicData();
                }
            }
            return new StudentFaceDetactionResult(attendance, studentBasicData, name);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Notifies student attendance via push notification and SMS.
        /// </summary>
        /// <param name="studentAttendance">The student attendance data.</param>
        private async Task NotifyStudentAttendance(StudentAttendance studentAttendance)
        {
            Student student = (await _studentService.GetAllAsync()).FirstOrDefault(s => s.Uid.Equals(studentAttendance.InfoId))!;

            string name = string.Join(" ", new[] { student.FirstName, student.MiddleName, student.LastName }
                            .Where(part => !string.IsNullOrWhiteSpace(part)));


            await SendSmsMessage(studentAttendance, student, name);
            await SendPushNotification(studentAttendance, student, name);
        }

        /// <summary>
        /// Sends an SMS notification about student attendance.
        /// </summary>
        /// <param name="studentAttendance">The student attendance data.</param>
        /// <param name="student">The student details.</param>
        /// <param name="name">The student's full name.</param>
        private async Task SendSmsMessage(StudentAttendance studentAttendance, Student student, string name)
        {
            TenantSmsConfig? tenantSmsConfig = (await _tenantSmsConfigService.GetAllAsync()).Where(t => t.IsActive && !t.IsDeleted && t.TenantId.Equals(_callerService.TenantId)).FirstOrDefault();
            if(tenantSmsConfig == null)
            {
                return;
            }
            List<SmsConfigTemplateLink> smsConfigTemplateLink = (await _smsConfigTemplateLinkService.GetAllAsync()).Where(t => t.IsActive && !t.IsDeleted && t.TenantSmsConfigId.Equals(tenantSmsConfig.Uid)).ToList();
            if (smsConfigTemplateLink == null || !smsConfigTemplateLink.Any())
            {
                return;
            }
            SmsConfigTemplateLink? punchinConfig = smsConfigTemplateLink.Where(s => s.Code.Equals(Biometric.PunchIn)).FirstOrDefault();
            if (studentAttendance.Punch && punchinConfig == null)
            {
                return;
            }
            SmsConfigTemplateLink? punchOutConfig = smsConfigTemplateLink.Where(s => s.Code.Equals(Biometric.PunchOut)).FirstOrDefault();
            if (!studentAttendance.Punch && punchOutConfig == null)
            {
                return;
            }
            List<SmsRecipient> smsRecipients =
                [
                    new()
                    {
                        Address = $"{Biometric.IndiaCountryCode}{student.Phone1}",
                        Text = GetMessage(studentAttendance, name)
                    }
                ];

            await _sendService.SendSms(new SmsRequestModel
            {
                Message = new SmsMessageDetails
                {
                    AuthKey = tenantSmsConfig.AuthKey,
                    Sender = studentAttendance.Punch ? punchinConfig.SenderId : punchOutConfig.SenderId,
                    TemplateId = studentAttendance.Punch ? punchinConfig.TemplateId : punchOutConfig.TemplateId,
                    Route = AttendanceNotification.SmsRoute,
                    Sms = smsRecipients
                }
            }, tenantSmsConfig.ApiUrl!);

            string GetMessage(StudentAttendance studentAttendance, string name)
            {
                return studentAttendance.Punch
                    ? string.Format(punchinConfig.TemplateFormat ?? string.Empty, name, studentAttendance.TimeStamp)
                    : string.Format(punchOutConfig.TemplateFormat ?? string.Empty, name, studentAttendance.TimeStamp);
            }
        }

        /// <summary>
        /// Sends a push notification about student attendance.
        /// </summary>
        /// <param name="studentAttendance">The student attendance data.</param>
        /// <param name="student">The student details.</param>
        /// <param name="name">The student's full name.</param>
        private async Task SendPushNotification(StudentAttendance studentAttendance, Student student, string name)
        {
            Guid userId = (await _userService.GetAllAsync()).FirstOrDefault(u => !u.IsDeleted && u.TenantId.Equals(_callerService.TenantId) && u.InfoId.Equals(studentAttendance.InfoId))!.Uid;
            
            NotificationConfig notificationConfig = (await _notificationConfigService.GetConfigByCode("ATD"));
            NotificationConfigLink? notificationConfigLink = (await _notificationConfigLinkService.GetAllAsync()).Where(nc => !nc.IsDeleted && notificationConfig != null && nc.NotificationId.Equals(notificationConfig.Uid) && nc.UserId.Equals(userId)).FirstOrDefault();

            if(notificationConfigLink == null || !notificationConfigLink.IsNotificationAllow)
            {
                return;
            }

            List<string?> deviceTokens = (await _userDeviceTokensService.GetAllAsync()).Where(ut => !ut.IsDeleted && ut.TenantId.Equals(_callerService.TenantId) && ut.UserId.Equals(userId)).Select(ut => ut.DeviceToken).ToList();

            string punch = studentAttendance.Punch ? AttendanceNotification.PunchIn : AttendanceNotification.PunchOut;

            PushNotificationMessage pushNotificationMessage = new()
            {
                DeviceToken = deviceTokens!,
                Title = AttendanceNotification.AttendanceTitle,
                Body = $"{name} has {punch} on {studentAttendance.TimeStamp}"
            };

            await _sendService.SendPushNotificationAsync(pushNotificationMessage);
        }
        #endregion
    }
}
