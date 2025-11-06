// <copyright file="ClassSubjectTeacherLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class subject teacher link operation</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Class Subject Teacher Link Service
    /// </summary>
    public class ClassSubjectTeacherLinkService : VmService<ClassSubjectTeacherLink, ClassSubjectTeacherLink, Filter, Result<ClassSubjectTeacherLink>>, IClassSubjectTeacherLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassSubjectTeacherLinkService
        /// </summary>
        /// <param name="classSubjectTeacherLinkRepository"></param>
        /// <param name="callerService"></param>
        public ClassSubjectTeacherLinkService(IRepository<ClassSubjectTeacherLink, TenantContext> classSubjectTeacherLinkRepository, ICallerService callerService)
            : base(classSubjectTeacherLinkRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class Subject Teacher Link
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class subject teacher link matching filter</returns>
        public override async Task<Result<ClassSubjectTeacherLink>> GetListAsync(Filter filter)
        {
            IQueryable<ClassSubjectTeacherLink> query = (await GetAll())
                                                .Contains<ClassSubjectTeacherLink>(filter, WhereContains)
                                                .Sort<ClassSubjectTeacherLink>(filter);

            return new Result<ClassSubjectTeacherLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ClassSubjectTeacherLink>(filter));
        }

        /// <summary>
        /// Get Class Subject Teacher Link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassSubjectTeacherLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassSubjectTeacherLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Subject Teacher Link
        /// </summary>
        /// <param name="query">IQueryable<ClassSubjectTeacherLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassSubjectTeacherLink> WhereContains(IQueryable<ClassSubjectTeacherLink> query, string k)
        {
            return query.Where(x => (
                x.SubjectId!.ToString().Contains(k)
            ));
        }
        #endregion
    }
}
