// <copyright file="ProxyClassTeacherService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-04-2025</date>
// <summary>Implementation of proxy class teacher interface</summary>

using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{

    /// <summary>
    /// Implementation of the proxy class teacher interface
    /// </summary>
    public class ProxyClassTeacherService : VmService<ProxyClassTeacher, ProxyClassTeacher, Filter, Result<ProxyClassTeacher>>, IProxyClassTeacherService
    {
        #region 'Declaration'
        readonly IClassSessionDayLinkService _classSessionDayLinkService;
        readonly IClassSessionService _classSessionService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the ProxyClassTeacherService
        /// </summary>
        /// <param name="proxyClassTeacherRepository"></param>
        /// <param name="callerService"></param>
        public ProxyClassTeacherService(IRepository<ProxyClassTeacher, TenantContext> proxyClassTeacherRepository, ICallerService callerService,
                IClassSessionDayLinkService sessionDayLinkService, IClassSessionService classSessionService
            )
        : base(proxyClassTeacherRepository, callerService)
        {
            _classSessionDayLinkService = sessionDayLinkService;
            _classSessionService = classSessionService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the proxy class teacher
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the proxy class teacher matching filter</returns>
        public override async Task<Result<ProxyClassTeacher>> GetListAsync(Filter filter)
        {
            IQueryable<ProxyClassTeacher> query = (await GetAll())
                                                .Contains<ProxyClassTeacher>(filter, WhereContains)
                                                .Sort<ProxyClassTeacher>(filter);

            return new Result<ProxyClassTeacher>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ProxyClassTeacher>(filter));
        }

        /// <summary>
        /// Get Proxy Class Teacher
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ProxyClassTeacher>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ProxyClassTeacher.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter proxy class teacher
        /// </summary>
        /// <param name="query">IQueryable<City></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ProxyClassTeacher> WhereContains(IQueryable<ProxyClassTeacher> query, string k)
        {
            return query.Where(x => (
                x.TeacherId!.ToString().Contains(k)
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        /// <param name="entity"></param>
        public override async Task PreAddOperations(ProxyClassTeacher entity, ProxyClassTeacher model)
        {
            await ValidateSession(model);
            await base.PreAddOperations(entity, model);
            return;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        /// <param name="entity"></param>
        public override async Task PreUpdateOperations(ProxyClassTeacher entity, ProxyClassTeacher model)
        {
            await ValidateSession(model);
            await base.PreUpdateOperations(entity, model);
            return;
        }
        #endregion

        #region 'Helper Function'
        /// <summary>
        /// Validae proxy techer has any session with same time?
        /// </summary>
        /// <param name="model"></param>
        public async Task ValidateSession(ProxyClassTeacher model)
        {
            ClassSessionDayLink classSessionDayLink = ((await _classSessionDayLinkService.GetAllAsync()).Where(cs => cs.Uid.Equals(model.ClassSessionDaylinkId)).FirstOrDefault()) ?? new ClassSessionDayLink();
            ClassSession classSession = ((await _classSessionService.GetAllAsync()).Where(c => c.Uid.Equals(classSessionDayLink.ClassSessionId)).FirstOrDefault()) ?? new ClassSession();

            List<Guid> classSessionIds = (await _classSessionService.GetAllAsync()).Where(c => !c.IsDeleted && c.EducationYearId.Equals(classSession.EducationYearId) && c.TenantId.Equals(_callerService.TenantId)).Select(m => m.Uid).ToList();
            List<ClassSessionDayLink> classSessionDayLinkData = (await _classSessionDayLinkService.GetAllAsync()).Where(c => !c.IsDeleted && classSessionIds.Contains(c.ClassSessionId)).ToList();

            Utility.TryConvertIntoTime(classSessionDayLink.StartTime, out DateTime sessionStartTime);
            Utility.TryConvertIntoTime(classSessionDayLink.EndTime, out DateTime sessionEndTime);

            ClassSessionDayLink? conflictingSession = classSessionDayLinkData.FirstOrDefault(existingSession =>
                                                            Utility.TryConvertIntoTime(existingSession.StartTime, out DateTime existingStartTime) &&
                                                            Utility.TryConvertIntoTime(existingSession.EndTime, out DateTime existingEndTime)
                                                            && existingSession.TeacherId == model.TeacherId && existingSession!.Day!.Equals(classSessionDayLink.Day) &&
                                                            sessionStartTime < existingEndTime && sessionEndTime > existingStartTime);

            if (conflictingSession != null)
            {
                string conflictMessage = string.Format(Message.SessionConflict, classSessionDayLink.StartTime, classSessionDayLink.EndTime);
                throw new ValidationException(conflictMessage);
            }
        }
        #endregion
    }
}
